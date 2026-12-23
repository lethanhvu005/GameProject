using System.Collections.Generic;
using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Điều phối 6 room theo thứ tự: 3 combat, Shop, combat cuối và Boss.
    /// Quản lý layout, cửa, spawn, clear room, shrine, chest và chuyển room.
    /// </summary>
    public sealed class RoomManager : MonoBehaviour
    {
        public static readonly string[] Titles = { "CỔNG LÃNG QUÊN", "ĐÔI CÁNH BÓNG ĐÊM", "SẮT ĐÁ & XƯƠNG TÀN", "TRẠM THƯƠNG NHÂN", "PHÒNG TUẦN TRA CUỐI", "HỘ VỆ HẦM NGỤC" };
        public static readonly string[] Subtitles =
        {
            "Phá vỡ phong ấn cổ xưa và tiêu diệt đội quân tiên phong",
            "Cẩn thận trong bóng tối — Thợ săn Tinh Anh đang rình rập",
            "Những chiến binh hạng nặng canh giữ thánh điện bên trong",
            "Nghỉ chân bên lửa thiêng và trao đổi chiến lợi phẩm",
            "Vượt qua thử thách cuối cùng trước ngai vàng",
            "Đánh bại Hộ Vệ Bất Tử để giành lại tự do"
        };
        public int Index { get; private set; }
        public Transform Root { get; private set; }
        public GridNavigation Navigation { get; private set; } = new GridNavigation();
        public EnemySpawner Spawner { get; private set; }
        public bool Cleared { get; private set; }
        public bool IsShop => Index == 3;
        public int EnemiesRemaining => enemies.Count;
        public EnemyHealth Boss { get; private set; }
        public bool ShrineAvailable => shrineVisual != null && !shrineUsed;
        public Vector2 ShrinePosition => new Vector2(0, 5.5f);
        readonly HashSet<EnemyHealth> enemies = new HashSet<EnemyHealth>();
        GameObject door; SpriteRenderer doorVisual, gateGlow, shrineVisual, shrineGlow, exitArrow;
        SpriteRenderer merchant;
        FacingSprites merchantViews;
        bool transitioning, shrineUsed, roomDamaged;
        float roomStartTime;
        void Awake() { Spawner = GetComponent<EnemySpawner>(); }
        public void CreateBackdrop() { BuildRoom(0); }
        public void NotifyPlayerDamaged() { roomDamaged = true; }
        public void EnterRoom(int index)
        {
            // Tạo layout phòng mới, reset enemy list, đóng cửa và spawn đội hình tương ứng.
            transitioning = true; Bullet.ClearAll();
            if (Root) { Root.gameObject.SetActive(false); Destroy(Root.gameObject); }
            merchant = null; merchantViews = null; exitArrow = null;
            enemies.Clear(); Boss = null; Index = index; Cleared = false;
            // Mốc thời gian dùng để tính speed bonus khi phòng được clear.
            roomStartTime = Time.time;
            shrineVisual = null; shrineGlow = null; shrineUsed = false; roomDamaged = false;
            BuildRoom(index);
            var player = GameManager.Instance.Player;
            player.transform.position = new Vector3(-11, 0, 0);
            player.GetComponent<Rigidbody2D>().position = new Vector2(-11, 0);
            player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            Navigation.Rebuild(); Spawner.SpawnRoom(index);
            if (IsShop) { Cleared = true; OpenDoor(); }
            SaveManager.SaveProgress(GameManager.Instance.Score.Points, index + 1);
            AudioManager.Instance.SetBoss(index == 5);
            UIManager.Instance.Notify("PHÒNG " + (index + 1) + ": " + Titles[index] + "\n" + Subtitles[index]); transitioning = false;
            Camera.main.GetComponent<CameraFollow>().Snap();
        }
        public void Register(EnemyHealth enemy) { enemies.Add(enemy); if (enemy.Kind == EnemyKind.Guardian) Boss = enemy; }
        public void EnemyDied(EnemyHealth enemy)
        {
            enemies.Remove(enemy);
            if (enemy.Kind == EnemyKind.Guardian)
            {
                Cleared = true;
                int guardianBonus = GameManager.Instance.Score.ClearRoom(Time.time - roomStartTime, roomDamaged);
                UIManager.Instance.Notify("HẠ VỆ BỊ ĐÁNH BẠI  +" + guardianBonus + " ĐIỂM PHÒNG");
                GameManager.Instance.Finish(true); return;
            }
            if (enemies.Count == 0 && !Cleared)
            {
                Cleared = true;
                // ScoreManager cộng base + time bonus + no-damage bonus vào tổng điểm run.
                int roomBonus = GameManager.Instance.Score.ClearRoom(Time.time - roomStartTime, !roomDamaged);
                OpenDoor();
                Pickup.Create(PickupType.Ammo, new Vector2(10, -1));
                if (!roomDamaged)
                {
                    Pickup.Create(PickupType.Coin, new Vector2(10, 1), 5);
                    UIManager.Instance.Notify("HOÀN HẢO KHÔNG MẤT MÁU  +" + roomBonus + " ĐIỂM\nThưởng +5 Vàng  •  Cổng Đông đã mở →");
                }
                else
                {
                    UIManager.Instance.Notify("ĐÃ DỌN SẠCH PHÒNG  +" + roomBonus + " ĐIỂM\nĐi qua cổng phía Đông để tiếp tục →");
                }
            }
        }
        void Update()
        {
            if (transitioning || !GameManager.Instance.IsPlaying || !GameManager.Instance.Player) return;
            Vector2 p = GameManager.Instance.Player.transform.position;
            if (Cleared && p.x > 13 && Mathf.Abs(p.y) < 1.25f && Index < 5)
            {
                // Chỉ chuyển phòng khi đã clear toàn bộ quái và Player chạm cổng phía Đông.
                EnterRoom(Index + 1);
                return;
            }
            if (merchant)
            {
                Vector2 delta = p - (Vector2)merchant.transform.position;
                if (delta.sqrMagnitude > .12f) merchantViews.Apply(merchant, delta.sqrMagnitude < 36 ? delta : Vector2.down);
            }

            if (exitArrow && Cleared)
            {
                float offset = UIManager.Instance.ReducedMotion ? 0 : .15f * Mathf.Sin(Time.time * 4);
                exitArrow.transform.localPosition = new Vector3(12.6f + offset, 0, 0);
            }
            if (ShrineAvailable && shrineGlow && !UIManager.Instance.ReducedMotion)
            {
                shrineGlow.transform.Rotate(0, 0, 22f * Time.deltaTime);
                float s = 3.1f + Mathf.Sin(Time.time * 3.5f) * .2f;
                shrineGlow.transform.localScale = new Vector3(s, s, 1);
            }
            if (ShrineAvailable && Vector2.Distance(p, ShrinePosition) < 2.1f)
            {
                UIManager.Instance.SetPrompt("[E] NHẬN CHÚC PHÚC TẠI ĐÀI TẾ");
                if (Input.GetKeyDown(KeyCode.E)) ActivateShrine();
            }
        }
        void ActivateShrine()
        {
            if (!ShrineAvailable) return;
            shrineUsed = true;
            shrineVisual.color = new Color(.45f, .54f, .65f);
            var p = GameManager.Instance.Player;
            var w = p.GetComponent<WeaponManager>();
            int roll = (Index + GameManager.Instance.Score.Kills) % 3;
            string blessing;
            if (roll == 0) { w.DamageMultiplier *= 1.12f; blessing = "CHÚC PHÚC CUỒNG NỘ: +12% Sát thương súng"; }
            else if (roll == 1) { p.UpgradeHealth(15); p.Heal(20); blessing = "CHÚC PHÚC SINH LỰC: +15 Máu tối đa & Hồi máu"; }
            else { w.FireRateMultiplier *= 1.12f; w.AddAmmo(45); blessing = "CHÚC PHÚC THẦN TỐC: +12% Tốc bắn & +45 Đạn"; }
            if (shrineGlow) shrineGlow.color = new Color(.3f, .9f, .8f, .12f);
            EffectPool.Shockwave(ShrinePosition, new Color(.3f, 1f, .92f, .9f), 4.2f, .38f);
            EffectPool.Burst(ShrinePosition, new Color(.3f, 1f, .9f), 26);
            AudioManager.Instance.Play("chest");
            UIManager.Instance.Notify(blessing);
        }
        void OpenDoor()
        {
            exitArrow = RoomArt.Ornament(this, "Open passage", 12.6f, 0, 1.6f, 1.6f, 7, 7, new Color(.4f, 1, .82f));
            door.GetComponent<Collider2D>().enabled = false;
            doorVisual.sprite = DungeonAtlas.Get("portal", "door");
            doorVisual.color = Color.white;
            if (gateGlow) gateGlow.color = new Color(.2f, 1f, .8f, .45f);
            EffectPool.Shockwave(door.transform.position, new Color(.3f, 1f, .85f, .9f), 3.8f, .35f);
            EffectPool.Burst(door.transform.position, new Color(.3f, 1f, .85f), 20);
            AudioManager.Instance.Play("door"); Navigation.Rebuild();
        }
        public Vector2 SafeSpawnNear(Vector2 center, int ordinal)
        {
            for (int i = 0; i < 20; i++)
            {
                float angle = ordinal * 1.25f + i * .65f;
                Vector2 p = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (2 + i * .15f);
                p.x = Mathf.Clamp(p.x, -12, 12); p.y = Mathf.Clamp(p.y, -6, 6);
                if (!Physics2D.OverlapCircle(p, .6f, LayerMask.GetMask("Wall", "Destructible", "Enemy"))) return p;
            }
            return new Vector2(8, 5);
        }
        public GameObject SpriteObject(string name, string sprite, Vector2 position, Vector2 scale, int order = 0, string layer = null)
        {
            var go = new GameObject(name); go.transform.SetParent(Root);
            go.transform.position = position; go.transform.localScale = new Vector3(scale.x, scale.y, 1);
            var sr = go.AddComponent<SpriteRenderer>(); sr.sortingOrder = order;
            if (sprite == "floor")
            {
                int hash = Mathf.Abs((int)position.x * 71 + (int)position.y * 37 + Index * 13) % 17;
                sr.sprite = RoomArt.Tile(hash < 3 ? hash + 1 : 0);
            }
            else if (sprite == "wall")
            {
                sr.sprite = RoomArt.Tile(4);
                sr.color = Color.Lerp(Color.white, RoomArt.Accent(Index), .22f);
            }
            else sr.sprite = DungeonAtlas.Get(name == "Ancient Shrine" ? "shrine" : sprite, sprite);
            if (layer != null)
            {
                go.layer = LayerMask.NameToLayer(layer);
                var collider = go.AddComponent<BoxCollider2D>();
                collider.size = Vector2.one; collider.offset = Vector2.zero;
            }
            return go;
        }
        void BuildRoom(int index)
        {
            // Sinh sàn, tường, cột, đuốc, vật cản và các đạo cụ dungeon bằng sprite runtime.
            Root = new GameObject("Room " + (index + 1)).transform;
            Color[] primaryPalette =
            {
                new Color(.94f, .96f, 1f),
                new Color(.88f, .84f, .98f),
                new Color(.96f, .88f, .84f),
                new Color(.84f, .96f, .95f),
                new Color(.86f, .90f, .98f),
                new Color(.96f, .82f, .92f)
            };
            Color[] altPalette =
            {
                new Color(.82f, .86f, .94f),
                new Color(.76f, .72f, .90f),
                new Color(.85f, .76f, .73f),
                new Color(.74f, .88f, .88f),
                new Color(.75f, .80f, .90f),
                new Color(.84f, .68f, .80f)
            };
            Color cA = primaryPalette[Mathf.Clamp(index, 0, 5)];
            Color cB = altPalette[Mathf.Clamp(index, 0, 5)];
            for (int x = -14; x <= 14; x++) for (int y = -8; y <= 8; y++)
            {
                var tile = SpriteObject("Stone floor", "floor", new Vector2(x, y), Vector2.one, -30);
                bool border = Mathf.Abs(x) == 14 || Mathf.Abs(y) == 8;
                bool hallway = Mathf.Abs(y) <= 1;
                Color baseCol = ((x + y) & 1) == 0 ? cA : cB;
                if (border) baseCol *= .84f;
                else if (hallway) baseCol = Color.Lerp(baseCol, Color.white, .08f);
                baseCol.a = 1f;
                tile.GetComponent<SpriteRenderer>().color = baseCol;
            }

            RoomArt.Decorate(this);

            for (int x = -15; x <= 15; x++)
            {
                SpriteObject("North wall", "wall", new Vector2(x, 9), Vector2.one, 4, "Wall");
                SpriteObject("South wall", "wall", new Vector2(x, -9), Vector2.one, 4, "Wall");
            }
            for (int y = -8; y <= 8; y++)
            {
                SpriteObject("West wall", "wall", new Vector2(-15, y), Vector2.one, 4, "Wall");
                if (Mathf.Abs(y) > 1) SpriteObject("East wall", "wall", new Vector2(15, y), Vector2.one, 4, "Wall");
            }
            // Keep the wall collider and the room transition independent of the wider arch artwork.
            door = new GameObject("Exit barrier");
            door.transform.SetParent(Root, false);
            door.transform.localPosition = new Vector3(14.5f, 0, 0);
            door.layer = LayerMask.NameToLayer("Wall");
            door.AddComponent<BoxCollider2D>().size = new Vector2(1, 3);
            doorVisual = SpriteObject("Exit gate", "door", new Vector2(14.65f, 0), new Vector2(2.55f, 3), 5).GetComponent<SpriteRenderer>();
            gateGlow = SpriteObject("Exit gate glow", "glow", new Vector2(14.1f, 0), new Vector2(3.5f, 4.5f), -4).GetComponent<SpriteRenderer>();
            gateGlow.color = new Color(1f, .3f, .35f, .25f);

            var entrance = SpriteObject("Entrance", "door", new Vector2(-14.65f, 0), new Vector2(2.55f, 3), 5);
            entrance.GetComponent<SpriteRenderer>().color = new Color(.65f, .7f, .8f, .7f);

            for (int i = 0; i < 6; i++)
            {
                float tx = -11 + i * 4.5f;
                var northTorch = SpriteObject("Torch", "torch", new Vector2(tx, 7.8f), Vector2.one, 8);
                northTorch.AddComponent<TorchFlame>();
                if (i % 2 == 1)
                {
                    var southTorch = SpriteObject("South Torch", "torch", new Vector2(tx, -7.8f), Vector2.one, 8);
                    southTorch.AddComponent<TorchFlame>();
                }
            }
            for (int i = 0; i < 10; i++)
            {
                string art = new[] { "bones", "chain", "blood", "sword" }[i % 4];
                SpriteObject(art, art, new Vector2(-12.5f + i * 2.8f, i % 2 == 0 ? -7.2f : 6.7f), Vector2.one, -10);
            }
            if (index != 3 && index != 5)
            {
                foreach (Vector2 p in new[] { new Vector2(-4, 3), new Vector2(-4, -3), new Vector2(5, 1.8f), new Vector2(5, -1.8f) })
                    SpriteObject("Pillar", "pillar", p, new Vector2(1.3f, 1.6f), 6, "Wall");
            }
            if (index == 1 || index == 2 || index == 4)
            {
                shrineGlow = SpriteObject("Shrine sigil", "rune", ShrinePosition, new Vector2(3.2f, 3.2f), -14).GetComponent<SpriteRenderer>();
                shrineGlow.color = new Color(.25f, .95f, .9f, .45f);
                shrineVisual = SpriteObject("Ancient Shrine", "statue", ShrinePosition, new Vector2(1.35f, 1.35f), 6).GetComponent<SpriteRenderer>();
                shrineVisual.color = new Color(.75f, 1f, .98f);
            }
            if (index == 5)
            {
                var rune = SpriteObject("Guardian sigil", "rune", new Vector2(6, 0), new Vector2(7.5f, 7.5f), -15);
                rune.GetComponent<SpriteRenderer>().color = new Color(.75f, .25f, .88f, .55f);
                var innerRune = SpriteObject("Inner sigil", "glow", new Vector2(6, 0), new Vector2(9f, 9f), -16);
                innerRune.GetComponent<SpriteRenderer>().color = new Color(.9f, .2f, .6f, .22f);
            }
            for (int i = 0; i < 4; i++)
            {
                var box = SpriteObject(i % 2 == 0 ? "Crate" : "Barrel", i % 2 == 0 ? "crate" : "barrel", new Vector2(-8 + i * 5, -6), Vector2.one, 5, "Destructible");
                box.AddComponent<Breakable>();
            }
            var chest = SpriteObject("Treasure chest", "chest", new Vector2(-10, 5), new Vector2(1.3f, 1.3f), 5);
            chest.layer = LayerMask.NameToLayer("Interactable"); var treasure = chest.AddComponent<Chest>();
            var chestGlow = SpriteObject("Chest aura", "glow", new Vector2(-10, 5), new Vector2(2.6f, 2.6f), -6);
            treasure.Aura = chestGlow;
            chestGlow.GetComponent<SpriteRenderer>().color = new Color(1f, .82f, .3f, .22f);

            SpriteObject("Ancient statue", "statue", new Vector2(11, 6.5f), new Vector2(1.5f, 1.5f), 5);
            SpriteObject("South statue", "statue", new Vector2(11, -6.5f), new Vector2(1.5f, 1.5f), 5);
            if (index == 3)
            {
                merchant = SpriteObject("Merchant", "merchant", new Vector2(0, 2), new Vector2(2, 2), 8).GetComponent<SpriteRenderer>();
                merchantViews = new FacingSprites("merchant");
                SpriteObject("Merchant carpet", "rune", Vector2.zero, new Vector2(7.5f, 5.5f), -12).GetComponent<SpriteRenderer>().color = new Color(.25f, .78f, .82f, .65f);
                var campGlow = SpriteObject("Sanctuary light", "glow", new Vector2(0, 1.5f), new Vector2(8f, 8f), -13);
                campGlow.GetComponent<SpriteRenderer>().color = new Color(.25f, .85f, .9f, .22f);
                Pickup.Create(PickupType.Health, new Vector2(-8, 0)); Pickup.Create(PickupType.Ammo, new Vector2(-7, 0));
            }
        }
    }
}
