using System.Collections.Generic;
using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Vẽ toàn bộ UI bằng IMGUI: Main Menu, Guide, Settings, HUD, Shop, Pause,
    /// Game Over/Victory và Ranking. GUI được scale theo viewport 1280x720.
    /// </summary>
    public sealed class UIManager : MonoBehaviour
    {
        struct FloatingText
        {
            public Vector2 World;
            public string Text;
            public Color Color;
            public float Born, Duration;
            public int Size;
        }
        public static UIManager Instance { get; private set; }
        readonly Color ink = new Color(.035f, .048f, .075f, .98f),
            panelInner = new Color(.065f, .085f, .135f, .82f),
            gold = new Color(.95f, .76f, .38f),
            brightGold = new Color(1f, .88f, .55f),
            muted = new Color(.65f, .72f, .82f),
            teal = new Color(.28f, .92f, .86f),
            crimson = new Color(.92f, .28f, .42f);
        GUIStyle small, normal, title, heading, button, centered, smallCentered, popupStyle, right;
        string toast = "", prompt = ""; float toastUntil, promptUntil, flashUntil;
        bool howTo, settings, ranking; ShopManager shop;
        readonly List<FloatingText> popups = new List<FloatingText>();
        static readonly string[] WeaponNamesVi = { "SÚNG LỤC", "TIỂU LIÊN", "HOA CẢI" };
        public bool BlocksShooting => settings || howTo || ranking || (shop && shop.IsOpen);
        public bool CloseOverlay()
        {
            if (settings) { settings = false; return true; }
            if (howTo) { howTo = false; return true; }
            if (ranking) { ranking = false; return true; }
            return false;
        }
        void Awake() { Instance = this; shop = GetComponent<ShopManager>(); }
        public void Notify(string text) { toast = text; toastUntil = Time.unscaledTime + 2.5f; }
        public void SetPrompt(string text) { prompt = text; promptUntil = Time.unscaledTime + .12f; }
        public void Flash() { flashUntil = Time.unscaledTime + .25f; }
        public void Popup(Vector2 world, string text, Color color, int size = 15)
        {
            if (popups.Count > 28) popups.RemoveAt(0);
            popups.Add(new FloatingText
            {
                World = world + new Vector2(Random.Range(-.2f, .2f), Random.Range(-.08f, .12f)),
                Text = text,
                Color = color,
                Born = Time.unscaledTime,
                Duration = .75f,
                Size = size
            });
        }
        void Styles()
        {
            if (normal != null) return;
            normal = new GUIStyle(GUI.skin.label) { fontSize = 17, fontStyle = FontStyle.Normal };
            small = new GUIStyle(normal) { fontSize = 13, fontStyle = FontStyle.Bold };
            heading = new GUIStyle(normal) { fontSize = 22, fontStyle = FontStyle.Bold };
            title = new GUIStyle(normal) { fontSize = 52, fontStyle = FontStyle.Bold };
            centered = new GUIStyle(normal) { fontSize = 16, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            smallCentered = new GUIStyle(small) { alignment = TextAnchor.MiddleCenter };
            popupStyle = new GUIStyle(normal) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            right = new GUIStyle(small) { alignment = TextAnchor.MiddleRight };
            button = new GUIStyle(centered);
            foreach (var style in new[] { normal, small, heading, title, centered, smallCentered, popupStyle, right, button })
            {
                style.normal.textColor = Color.white;
                style.wordWrap = false;
                style.clipping = TextClipping.Clip;
                style.padding = new RectOffset();
            }
        }
        void Fill(Rect r, Color c) { GUI.color = c; GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white; }
        void OutlineBox(Rect r, Color border, float thickness = 1)
        {
            Fill(new Rect(r.x, r.y, r.width, thickness), border);
            Fill(new Rect(r.x, r.yMax - thickness, r.width, thickness), border);
            Fill(new Rect(r.x, r.y, thickness, r.height), border);
            Fill(new Rect(r.xMax - thickness, r.y, thickness, r.height), border);
        }
        void Text(Rect r, string text, GUIStyle style, Color color)
        {
            GUI.color = new Color(0, 0, 0, color.a * .75f);
            GUI.Label(new Rect(r.x + 1.2f, r.y + 1.2f, r.width, r.height), text, style);
            GUI.color = color;
            GUI.Label(r, text, style);
            GUI.color = Color.white;
        }
        readonly Color slate = new Color(.105f, .135f, .23f);
        bool Button(float x, float y, float w, string label, Color? accent = null)
        {
            Rect r = new Rect(x, y, w, 42);
            bool hover = r.Contains(Event.current.mousePosition);
            Color edge = accent ?? (hover ? teal : muted);
            Color face = accent ?? slate;
            Fill(new Rect(x, y + 4, w, 42), Color.Lerp(face, Color.black, .6f));
            Fill(r, hover ? Color.Lerp(face, Color.white, .16f) : face);
            OutlineBox(r, hover ? Color.white : edge, hover ? 2 : 1);
            Fill(new Rect(x, y, 4, 42), edge);
            GUI.color = accent.HasValue ? new Color(.035f, .055f, .11f) : Color.white;
            GUI.Label(r, label, button);
            GUI.color = Color.white;
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }
        void Panel(Rect r, Color? accent = null)
        {
            Color frame = accent ?? gold;
            Fill(new Rect(r.x + 3, r.y + 4, r.width, r.height), new Color(0, 0, 0, .42f));
            Fill(r, ink);
            Fill(new Rect(r.x + 2, r.y + 2, r.width - 4, r.height - 4), panelInner);
            OutlineBox(r, new Color(frame.r, frame.g, frame.b, .42f), 1);
            Fill(new Rect(r.x, r.y, r.width, 2), frame);
        }
        Texture2D gate, logo;
        Rect viewport;
        bool reduceMotion;
        void Start()
        {
            reduceMotion = PlayerPrefs.GetInt("DungeonEscape.ReduceMotion", 0) != 0;
            if (GameManager.Instance.State != RunState.Menu) return;
            gate = Resources.Load<Texture2D>("DungeonGate");
            logo = GateLogo.Create();
        }
        void LateUpdate()
        {
            var g = GameManager.Instance;
            Cursor.visible = !(g && g.IsPlaying && g.Player && !BlocksShooting && Application.isFocused);
        }
        void OnDisable() { Cursor.visible = true; }
        void OnDestroy()
        {
            if (logo) Destroy(logo);
            if (Instance == this) Instance = null;
        }
        void OnGUI()
        {
            var g = GameManager.Instance;
            if (!g || Screen.width == 0 || Screen.height == 0) return;
            Styles();
            Matrix4x4 previous = GUI.matrix;
            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            float dx = (Screen.width / scale - 1280) / 2, dy = (Screen.height / scale - 720) / 2;
            viewport = new Rect(-dx, -dy, 1280 + 2 * dx, 720 + 2 * dy);
            Matrix4x4 layout = Matrix4x4.TRS(new Vector3(dx * scale, dy * scale, 0), Quaternion.identity, new Vector3(scale, scale, 1));
            GUI.matrix = layout;
            try
            {
                if (g.State == RunState.Menu) DrawMain();
                else if (g.Player)
                {
                    if (g.IsPlaying && !shop.IsOpen)
                    {
                        GUI.matrix = previous;
                        DrawPopups();
                        GUI.matrix = layout;
                        if (!reduceMotion)
                        {
                            DrawLowHealthPulse();
                            if (Time.unscaledTime < flashUntil)
                                Fill(viewport, new Color(1, .05f, .12f, (flashUntil - Time.unscaledTime) * .6f));
                        }
                        DrawHUD();
                        Vector3 mouse = Input.mousePosition;
                        DrawAim(new Vector2(mouse.x / scale - dx, (Screen.height - mouse.y) / scale - dy));
                    }
                    else if (g.IsPlaying) DrawShop();
                    else if (g.State == RunState.Paused)
                    {
                        if (ranking) DrawRanking();
                        else DrawPause();
                    }
                    else DrawEnd(g.State == RunState.Victory);
                }
                if (settings) DrawSettings();
                if (Time.unscaledTime < toastUntil) DrawToast(viewport.yMin + (g.IsPlaying && !shop.IsOpen ? 66 : 12));
            }
            finally { GUI.matrix = previous; }
        }
        void DrawToast(float y)
        {
            float alpha = Mathf.Clamp01((toastUntil - Time.unscaledTime) * 3);
            Fill(new Rect(375, y, 530, 46), new Color(.03f, .04f, .09f, alpha * .94f));
            Fill(new Rect(375, y, 3, 46), new Color(teal.r, teal.g, teal.b, alpha));
            Text(new Rect(385, y, 510, 46), toast, smallCentered, new Color(1, 1, 1, alpha));
        }
        void DrawAim(Vector2 mouse)
        {
            var p = GameManager.Instance.Player;
            var w = p.GetComponent<WeaponManager>();
            bool empowered = p.GetComponent<PlayerDash>().EmpoweredShot;
            Color c = w.Reloading ? gold : w.Ammo == 0 ? crimson : empowered ? brightGold : teal;
            float x = mouse.x, y = mouse.y;
            for (int i = -1; i <= 1; i += 2)
            {
                Fill(new Rect(x + i * 8 - 4, y - 2, 8, 4), Color.black);
                Fill(new Rect(x - 2, y + i * 8 - 4, 4, 8), Color.black);
                Fill(new Rect(x + i * 8 - 3, y - 1, 6, 2), c);
                Fill(new Rect(x - 1, y + i * 8 - 3, 2, 6), c);
            }
            Fill(new Rect(x - 1, y - 1, 2, 2), Color.white);
            if (w.Reloading) Meter(x - 17, y + 17, 34, 4, w.ReloadProgress, gold);
            else if (w.Ammo == 0)
            {
                Fill(new Rect(x - 39, y + 15, 78, 20), ink);
                Text(new Rect(x - 39, y + 15, 78, 20), w.Reserve > 0 ? "[R] NẠP" : "HẾT ĐẠN", smallCentered, brightGold);
            }
        }
        void Meter(float x, float y, float width, float height, float amount, Color color)
        {
            Fill(new Rect(x, y, width, height), slate);
            float filled = width * Mathf.Clamp01(amount);
            if (filled <= 0) return;
            Fill(new Rect(x, y, filled, height), color);
            Fill(new Rect(x, y, filled, 2), Color.Lerp(color, Color.white, .36f));
        }
        void DrawPopups()
        {
            if (popups.Count == 0 || !Camera.main) return;
            float now = Time.unscaledTime;
            for (int i = popups.Count - 1; i >= 0; i--)
            {
                var p = popups[i];
                float t = (now - p.Born) / p.Duration;
                if (t >= 1f) { popups.RemoveAt(i); continue; }
                Vector3 screen = Camera.main.WorldToScreenPoint(p.World + Vector2.up * (t * .85f));
                if (screen.z <= 0) continue;
                float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
                popupStyle.fontSize = Mathf.Max(11, Mathf.RoundToInt(p.Size * scale));
                Color c = p.Color; c.a = 1f - t * t;
                Rect r = new Rect(screen.x - 110 * scale, Screen.height - screen.y - 20 * scale, 220 * scale, 40 * scale);
                Text(r, p.Text, popupStyle, c);
            }
        }
        void DrawLowHealthPulse()
        {
            var p = GameManager.Instance.Player;
            if (p && p.Current <= p.Maximum * .3f)
            {
                float pulse = (.5f + Mathf.Sin(Time.unscaledTime * 6) * .5f) * .16f;
                Fill(new Rect(viewport.x, viewport.y, viewport.width, 14), new Color(1, .1f, .2f, pulse));
                Fill(new Rect(viewport.x, viewport.yMax - 14, viewport.width, 14), new Color(1, .1f, .2f, pulse));
                Fill(new Rect(viewport.x, viewport.y, 14, viewport.height), new Color(1, .1f, .2f, pulse));
                Fill(new Rect(viewport.xMax - 14, viewport.y, 14, viewport.height), new Color(1, .1f, .2f, pulse));
            }
        }
        void DrawMain()
        {
            Fill(viewport, new Color(.016f, .012f, .12f));
            if (gate) GUI.DrawTexture(new Rect(0, 0, 1280, 720), gate, ScaleMode.ScaleToFit);
            if (!reduceMotion)
            {
                for (int i = 0; i < 28; i++)
                {
                    float t = Mathf.Repeat(Time.unscaledTime * (.1f + i % 4 * .02f) + i * .37f, 1);
                    float x = 565 + i * 113 % 640 + Mathf.Sin(t * 7 + i) * 12;
                    Fill(new Rect(x, 615 - t * 320, 2 + i % 2, 4), new Color(1, .68f, .26f, Mathf.Sin(t * Mathf.PI)));
                }
            }
            if (howTo) { DrawGuide(); return; }
            if (ranking) { DrawRanking(); return; }
            if (settings) return;
            if (logo) GUI.DrawTexture(new Rect(80, 90, 410, 180), logo);
            Text(new Rect(80, 274, 400, 32), "Vượt sáu căn phòng. Hạ Hộ Vệ. Tìm tự do.", normal, muted);
            if (Button(80, 338, 365, "BẮT ĐẦU PHIÊU LƯU", gold)) GameManager.Instance.Play();
            if (Button(80, 395, 365, "HƯỚNG DẪN")) howTo = true;
            if (Button(80, 452, 365, "CÀI ĐẶT")) settings = true;
            if (Button(80, 509, 365, "THOÁT GAME")) Quit();
            if (Button(80, 566, 365, "RANKING TOP 5", teal)) ranking = true;
            Fill(new Rect(80, 619, 365, 1), slate);
            Text(new Rect(80, 628, 185, 20), "ĐIỂM CAO NHẤT", small, muted);
            Text(new Rect(80, 650, 185, 32), SaveManager.HighScore.ToString("N0"), heading, gold);
            Text(new Rect(280, 628, 195, 20), "PHÒNG SÂU NHẤT", small, muted);
            Text(new Rect(280, 650, 180, 32), SaveManager.HighestRoom + " / 6", heading, teal);
        }
        void DrawRanking()
        {
            Fill(viewport, new Color(0, 0, .06f, .84f));
            Panel(new Rect(270, 58, 740, 604), gold);
            Text(new Rect(320, 83, 640, 44), "BẢNG RANKING — TOP 5", heading, gold);
            Text(new Rect(320, 132, 640, 30), "Kết quả tự động lưu sau mỗi lần thắng hoặc thua", small, muted);
            Fill(new Rect(320, 180, 640, 2), gold);
            Text(new Rect(340, 194, 80, 25), "HẠNG", small, muted);
            Text(new Rect(460, 194, 260, 25), "ĐIỂM", small, muted);
            Text(new Rect(770, 194, 150, 25), "PHÒNG", small, muted);
            for (int i = 0; i < 5; i++)
            {
                float y = 235 + i * 62;
                int score = SaveManager.RankingScore(i);
                Color rowColor = i == 0 ? brightGold : Color.white;
                Fill(new Rect(320, y - 8, 640, 48), i % 2 == 0 ? new Color(.08f, .11f, .19f) : new Color(.05f, .07f, .13f));
                Text(new Rect(340, y, 80, 30), "#" + (i + 1), heading, rowColor);
                Text(new Rect(460, y, 260, 30), score > 0 ? score.ToString("N0") : "—", heading, score > 0 ? rowColor : muted);
                Text(new Rect(770, y, 150, 30), score > 0 ? SaveManager.RankingRoom(i) + " / 6" : "—", normal, score > 0 ? teal : muted);
            }
            if (Button(320, 565, 640, "QUAY LẠI", teal)) ranking = false;
        }
        static readonly string[] Keys = { "WASD / Mũi tên", "Chuột trái", "R", "SPACE", "E", "1 / 2 / 3", "ESC", "F11" };
        static readonly string[] Tips =
        {
            "Di chuyển và quay người theo 8 hướng", "Rê chuột để ngắm, giữ bắn để vừa lùi vừa bắn", "Nạp đạn từ kho dự trữ",
            "Lướt né đòn, bắn ngay sau đó để gây 150% sát thương",
            "Mở rương, nhận chúc phúc hoặc giao dịch", "Đổi súng lục, tiểu liên hoặc súng hoa cải",
            "Tạm dừng, tiếp tục hoặc đóng cửa sổ", "Bật hoặc tắt toàn màn hình"
        };
        void DrawGuide()
        {
            Fill(viewport, new Color(0, 0, .06f, .72f));
            Panel(new Rect(255, 65, 770, 590), teal);
            Text(new Rect(300, 87, 650, 40), "HƯỚNG DẪN", heading, teal);
            for (int i = 0; i < Keys.Length; i++)
            {
                float y = 142 + i * 40;
                Fill(new Rect(300, y, 156, 32), slate);
                Text(new Rect(300, y, 156, 32), Keys[i], smallCentered, brightGold);
                Text(new Rect(480, y, 515, 32), Tips[i], normal, Color.white);
            }
            Text(new Rect(300, 470, 680, 95),
                "Hạ quái liên tiếp trong 5 giây để tăng combo. Từ x3, mỗi mạng hồi 2 máu.\n" +
                "Quái tinh anh có thanh máu vàng, thêm 60% máu và cho gấp đôi điểm.\n" +
                "Dọn phòng không mất máu để nhận thêm 250 điểm và 5 vàng.\n" +
                "Đi qua cổng bên phải khi phong ấn chuyển sang màu ngọc.", normal, muted);
            if (Button(300, 585, 680, "QUAY LẠI", teal)) howTo = false;
        }
        public bool ReducedMotion => reduceMotion;
        static readonly string[] ShopIcons = { "health", "ammo", "smg", "shotgun", "sword", "arrow", "hero", "pistol" };
        static void Icon(Rect box, string key)
        {
            Sprite sprite = DungeonAtlas.Get(key, "coin");
            if (!sprite) return;
            Rect source = sprite.rect;
            Texture2D sheet = sprite.texture;
            float scale = Mathf.Min(box.width / source.width, box.height / source.height);
            Vector2 size = source.size * scale;
            GUI.DrawTextureWithTexCoords(new Rect(box.center - size * .5f, size), sheet,
                new Rect(source.x / sheet.width, source.y / sheet.height, source.width / sheet.width, source.height / sheet.height));
        }
        // HUD cập nhật mỗi frame để phản ánh HP, đạn, score, combo, room, dash và Boss HP.
        void DrawHUD()
        {
            // HUD hiển thị HP, room/objective, score/coin/combo, vũ khí, đạn, dash và Boss HP.
            var g = GameManager.Instance;
            var p = g.Player;
            var w = p.GetComponent<WeaponManager>();
            var dash = p.GetComponent<PlayerDash>();
            var s = g.Score;
            var room = g.Rooms;
            Matrix4x4 centeredMatrix = GUI.matrix;
            GUI.matrix = centeredMatrix * Matrix4x4.Translate(Vector3.up * viewport.yMin);
            Panel(new Rect(14, 6, 310, 49), crimson);
            Text(new Rect(28, 10, 110, 24), p.Current <= p.Maximum * .3f ? "NGUY CẤP" : "SINH LỰC", small, crimson);
            Text(new Rect(144, 10, 165, 24), p.Current + " / " + p.Maximum, right, Color.white);
            Meter(28, 36, 282, 10, (float)p.Current / p.Maximum, crimson);
            for (int i = 1; i < 10; i++) Fill(new Rect(28 + i * 28.2f, 36, 2, 10), ink);

            DrawLiveRanking(s.Points);

            Panel(new Rect(362, 6, 556, 49), room.Cleared ? teal : gold);
            Text(new Rect(375, 9, 530, 22), "PHÒNG " + (room.Index + 1) + " / 6     " + RoomManager.Titles[room.Index], centered, gold);
            string objective = room.Cleared ? (room.IsShop ? "Gặp thương nhân hoặc đi qua cổng bên phải" : "Cổng bên phải đã mở")
                : "Còn " + room.EnemiesRemaining + " quái" + (room.ShrineAvailable ? "     |     Đài tế sẵn sàng" : "");
            Text(new Rect(375, 30, 530, 19), objective, smallCentered, room.Cleared ? teal : Color.white);
            for (int i = 0; i < 6; i++)
                Fill(new Rect(362 + i * 93, 52, 91, 3), i < room.Index ? teal : i == room.Index ? gold : slate);

            Panel(new Rect(956, 6, 310, 49));
            Text(new Rect(970, 9, 180, 22), s.Points.ToString("N0") + " ĐIỂM", small, Color.white);
            Icon(new Rect(1150, 12, 16, 16), "coin");
            Text(new Rect(1168, 9, 84, 22), s.Coins + " VÀNG", right, gold);
            Text(new Rect(970, 29, 145, 22), s.Combo >= 3 ? "HÚT MÁU x" + s.Combo : "COMBO x" + s.Combo, small, s.Combo >= 3 ? crimson : muted);
            Meter(1100, 37, 152, 6, s.ComboTimer, s.Combo >= 3 ? crimson : gold);

            GUI.matrix = centeredMatrix * Matrix4x4.Translate(Vector3.up * (viewport.yMax - 720));
            Panel(new Rect(14, 665, 390, 49), teal);
            for (int i = 0; i < 3; i++)
            {
                Rect slot = new Rect(24 + i * 36, 674, 30, 30);
                Fill(slot, slate);
                if (w.Index == i) OutlineBox(slot, teal, 2);
                Text(slot, w.Has(i) ? (i + 1).ToString() : "-", centered, w.Index == i ? teal : muted);
            }
            Icon(new Rect(138, 669, 40, 24), w.Current.Title.ToLowerInvariant());
            Text(new Rect(185, 669, 108, 24), WeaponNamesVi[w.Index], small, Color.white);
            Text(new Rect(252, 669, 138, 24), w.Ammo + " / " + w.Reserve, right, w.Ammo == 0 ? crimson : brightGold);
            Meter(138, 696, 252, 7, w.Reloading ? w.ReloadProgress : (float)w.Ammo / w.Current.Magazine, w.Reloading ? gold : teal);
            Panel(new Rect(910, 665, 356, 49), dash.EmpoweredShot ? gold : teal);
            Text(new Rect(922, 669, 164, 24), dash.Ready >= 1 ? "[SPACE]  LƯỚT" : "ĐANG HỒI LƯỚT", small, teal);
            Text(new Rect(1070, 669, 184, 24), dash.EmpoweredShot ? "PHÁT KẾ x1.5" : "[R]  NẠP ĐẠN", right, dash.EmpoweredShot ? brightGold : muted);
            Meter(922, 696, 332, 7, dash.Ready, teal);
            var boss = room.Boss;
            bool activeBoss = boss && !boss.Dead;
            if (activeBoss)
            {
                var bc = boss.GetComponent<BossController>();
                bool rage = bc && bc.PhaseTwo;
                Panel(new Rect(420, 665, 474, 49), crimson);
                Text(new Rect(432, 669, 450, 24), (rage ? "HỘ VỆ CUỒNG NỘ" : "HỘ VỆ HẦM NGỤC") + "    " + boss.Current + " / " + boss.MaxHealth, centered, rage ? gold : Color.white);
                Meter(432, 696, 450, 8, (float)boss.Current / boss.MaxHealth, rage ? crimson : new Color(.8f, .43f, 1));
            }
            if (Time.unscaledTime < promptUntil)
            {
                float y = activeBoss ? 620 : 669;
                Panel(new Rect(418, y, 478, 40));
                Text(new Rect(426, y, 462, 40), prompt, smallCentered, brightGold);
            }
            GUI.matrix = centeredMatrix;
        }
        void DrawLiveRanking(int currentScore)
        {
            Panel(new Rect(14, 65, 190, 160), teal);
            Text(new Rect(24, 72, 170, 20), "RANKING", smallCentered, teal);
            int currentRank = SaveManager.CurrentRank(currentScore);
            Text(new Rect(24, 96, 170, 20), "BẠN #" + currentRank + "   " + currentScore.ToString("N0"), small, brightGold);
            Fill(new Rect(24, 118, 170, 1), slate);
            for (int i = 0; i < 5; i++)
            {
                bool isCurrentPlayer = currentRank == i + 1;
                int savedIndex = i - (currentRank <= i + 1 ? 1 : 0);
                int score = isCurrentPlayer ? currentScore : SaveManager.RankingScore(savedIndex);
                float y = 124 + i * 19;
                Color rowColor = isCurrentPlayer ? brightGold : (i == 0 ? brightGold : muted);
                Text(new Rect(24, y, 42, 18), isCurrentPlayer ? "BẠN" : "#" + (i + 1), small, rowColor);
                Text(new Rect(70, y, 125, 18), score > 0 ? score.ToString("N0") : isCurrentPlayer ? "0" : "CHƯA CÓ", small, isCurrentPlayer ? brightGold : (score > 0 ? Color.white : muted));
            }
        }
        void Shade() { Fill(viewport, new Color(.01f, .015f, .055f, .8f)); }
        void DrawPause()
        {
            if (settings) return;
            Shade();
            var g = GameManager.Instance;
            var w = g.Player.GetComponent<WeaponManager>();
            Panel(new Rect(385, 106, 510, 508));
            Text(new Rect(425, 132, 430, 72), "TẠM DỪNG", title, gold);
            Text(new Rect(425, 204, 430, 30), "PHÒNG " + (g.Rooms.Index + 1) + "    " + RoomManager.Titles[g.Rooms.Index], centered, Color.white);
            Text(new Rect(425, 239, 430, 28), $"Sát thương {w.DamageMultiplier:P0}    Tốc bắn {w.FireRateMultiplier:P0}    Tốc chạy {g.Player.GetComponent<PlayerMovement>().Speed:0.0}", smallCentered, muted);
            if (Button(425, 296, 430, "TIẾP TỤC", teal)) g.Pause(false);
            if (Button(425, 360, 430, "CÀI ĐẶT")) settings = true;
            if (Button(425, 424, 430, "VỀ MENU CHÍNH")) g.MainMenu();
            if (Button(425, 488, 430, "THOÁT GAME")) Quit();
            if (Button(425, 552, 430, "RANKING TOP 5", teal)) ranking = true;
        }
        void DrawSettings()
        {
            Shade();
            Panel(new Rect(350, 136, 580, 448), teal);
            Text(new Rect(390, 170, 500, 45), "ÂM THANH & HÌNH ẢNH", heading, teal);
            Text(new Rect(390, 230, 500, 32), "Âm lượng tổng    " + Mathf.RoundToInt(SaveManager.Volume * 100) + "%", normal, Color.white);
            float volume = GUI.HorizontalSlider(new Rect(390, 276, 500, 25), SaveManager.Volume, 0, 1);
            if (Mathf.Abs(volume - SaveManager.Volume) > .001f) SaveManager.SetVolume(volume);
            if (Button(390, 323, 500, "GIẢM RUNG & CHỚP SÁNG     " + (reduceMotion ? "BẬT" : "TẮT")))
            {
                reduceMotion = !reduceMotion;
                PlayerPrefs.SetInt("DungeonEscape.ReduceMotion", reduceMotion ? 1 : 0);
                PlayerPrefs.Save();
            }
            if (Button(390, 389, 500, "BẬT / TẮT TOÀN MÀN HÌNH     [F11]")) PauseManager.ToggleFullscreen();
            if (Button(390, 485, 500, "QUAY LẠI", teal)) settings = false;
        }
        void DrawEnd(bool victory)
        {
            Shade();
            var g = GameManager.Instance;
            var s = g.Score;
            Color accent = victory ? gold : crimson;
            Panel(new Rect(315, 72, 650, 576), accent);
            Text(new Rect(365, 100, 550, 75), victory ? "CHIẾN THẮNG" : "THẤT BẠI", title, accent);
            string rank = s.Points >= 9000 ? "S" : s.Points >= 6000 ? "A" : s.Points >= 3000 ? "B" : "C";
            Text(new Rect(365, 178, 550, 36), "HẠNG " + rank + "     /     " + s.Points.ToString("N0") + " ĐIỂM", heading, gold);
            Result(236, "Quái đã hạ", s.Kills.ToString());
            Result(280, "Phòng chiến đấu đã vượt", s.RoomsCleared + " / 5");
            Result(324, "Vàng thu thập", s.CoinsCollected + "   (còn " + s.Coins + ")");
            Result(368, "Thời gian", (int)(g.TimePlayed / 60) + ":" + ((int)g.TimePlayed % 60).ToString("00"));
            Result(412, "Kỷ lục", SaveManager.HighScore.ToString("N0"));
            if (Button(365, 490, 550, victory ? "CHƠI LẠI" : "THỬ LẠI", gold)) g.Play();
            if (Button(365, 554, 550, "VỀ MENU CHÍNH")) g.MainMenu();
        }
        void Result(float y, string label, string value)
        {
            Fill(new Rect(365, y, 550, 1), slate);
            Text(new Rect(365, y, 330, 42), label, normal, muted);
            Text(new Rect(695, y, 220, 42), value, right, Color.white);
        }
        void DrawShop()
        {
            Shade();
            var g = GameManager.Instance;
            var w = g.Player.GetComponent<WeaponManager>();
            Panel(new Rect(206, 96, 868, 528));
            Icon(new Rect(246, 115, 54, 54), "merchant");
            Text(new Rect(312, 126, 460, 42), "TRẠM THƯƠNG NHÂN", heading, gold);
            Text(new Rect(784, 126, 250, 42), g.Score.Coins + " VÀNG", right, brightGold);
            Text(new Rect(246, 171, 770, 30), "Chọn vật phẩm để mua ngay. Nhấn E hoặc Esc để đóng.", normal, muted);
            for (int i = 0; i < ShopManager.Labels.Length; i++)
            {
                float x = 246 + i % 2 * 404, y = 225 + i / 2 * 70;
                bool owned = (i == 2 && w.Has(1)) || (i == 3 && w.Has(2));
                bool full = i == 0 && g.Player.Current >= g.Player.Maximum;
                int cost = ShopManager.Prices[i];
                int missing = cost - g.Score.Coins;
                bool available = !owned && !full && missing <= 0;
                Rect card = new Rect(x, y, 384, 55);
                bool hover = available && card.Contains(Event.current.mousePosition);
                Fill(card, hover ? new Color(.13f, .25f, .31f) : slate);
                OutlineBox(card, hover ? teal : available ? gold : panelInner);
                Icon(new Rect(x + 10, y + 8, 39, 39), ShopIcons[i]);
                Text(new Rect(x + 60, y, 190, 55), ShopManager.Labels[i], normal, available ? Color.white : muted);
                string price = owned ? "ĐÃ CÓ" : full ? "ĐẦY MÁU" : missing > 0 ? "THIẾU " + missing : cost + " VÀNG";
                Text(new Rect(x + 245, y, 124, 55), price, right, available ? brightGold : muted);
                if (GUI.Button(card, GUIContent.none, GUIStyle.none) && available) shop.Buy(i);
            }
            if (Button(246, 537, 788, "TIẾP TỤC HÀNH TRÌNH", teal)) shop.Close();
        }
        void Quit()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
    }
}
