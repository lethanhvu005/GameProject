using System.Collections.Generic;
using UnityEngine;
namespace DungeonEscape
{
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
        readonly Color ink = new Color(.035f, .048f, .075f, .86f),
            panelInner = new Color(.065f, .085f, .135f, .82f),
            gold = new Color(.95f, .76f, .38f),
            brightGold = new Color(1f, .88f, .55f),
            muted = new Color(.65f, .72f, .82f),
            teal = new Color(.28f, .92f, .86f),
            crimson = new Color(.92f, .28f, .42f);
        GUIStyle small, normal, title, heading, button, centered, smallCentered, popupStyle;
        string toast = "", prompt = ""; float toastUntil, promptUntil, flashUntil;
        bool howTo, settings; ShopManager shop;
        readonly List<FloatingText> popups = new List<FloatingText>();
        static readonly string[] WeaponNamesVi = { "SÚNG LỤC", "TIỂU LIÊN", "HOA CẢI" };
        public bool BlocksShooting => settings || howTo || (shop && shop.IsOpen);
        public bool CloseOverlay()
        {
            if (settings) { settings = false; return true; }
            if (howTo) { howTo = false; return true; }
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
            small = new GUIStyle(normal) { fontSize = 12, fontStyle = FontStyle.Bold };
            heading = new GUIStyle(normal) { fontSize = 22, fontStyle = FontStyle.Bold };
            title = new GUIStyle(normal) { fontSize = 52, fontStyle = FontStyle.Bold };
            centered = new GUIStyle(normal) { fontSize = 16, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            smallCentered = new GUIStyle(small) { alignment = TextAnchor.MiddleCenter };
            popupStyle = new GUIStyle(normal) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            button = new GUIStyle(GUI.skin.button) { fontSize = 16, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            button.normal.background = Texture2D.whiteTexture; button.hover.background = Texture2D.whiteTexture; button.active.background = Texture2D.whiteTexture;
            button.normal.textColor = new Color(.05f, .07f, .11f); button.hover.textColor = Color.black; button.active.textColor = Color.black;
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
        bool Button(float x, float y, float w, string label, Color? accent = null)
        {
            Rect r = new Rect(x, y, w, 42);
            Fill(new Rect(x + 2, y + 3, w, 42), new Color(0, 0, 0, .5f));
            GUI.backgroundColor = accent ?? gold;
            bool hit = GUI.Button(r, label, button);
            GUI.backgroundColor = Color.white;
            OutlineBox(r, brightGold, 1);
            return hit;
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
        void OnGUI()
        {
            Styles();
            DrawPopups();
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(Screen.width / 1280f, Screen.height / 720f, 1));
            var game = GameManager.Instance;
            if (game.State == RunState.Menu) { DrawMain(); return; }
            if (!game.Player) return;
            DrawLowHealthPulse();
            DrawHUD();
            if (game.State == RunState.Playing && shop.IsOpen) DrawShop();
            if (game.State == RunState.Paused) DrawPause();
            if (game.State == RunState.GameOver || game.State == RunState.Victory) DrawEnd(game.State == RunState.Victory);
            if (settings) DrawSettings();
            if (game.State == RunState.Playing && Time.unscaledTime < flashUntil)
                Fill(new Rect(0, 0, 1280, 720), new Color(1, .05f, .12f, (flashUntil - Time.unscaledTime) * .75f));
            if (game.State == RunState.Playing && !shop.IsOpen)
            {
                Vector2 mouse = Input.mousePosition; mouse.x *= 1280f / Screen.width; mouse.y = 720 - mouse.y * 720 / Screen.height;
                bool empowered = game.Player.GetComponent<PlayerDash>().EmpoweredShot;
                Color crossCol = empowered ? brightGold : teal;
                Fill(new Rect(mouse.x - 10, mouse.y - 1, 6, 2), crossCol); Fill(new Rect(mouse.x + 4, mouse.y - 1, 6, 2), crossCol);
                Fill(new Rect(mouse.x - 1, mouse.y - 10, 2, 6), crossCol); Fill(new Rect(mouse.x - 1, mouse.y + 4, 2, 6), crossCol);
                Fill(new Rect(mouse.x - 1, mouse.y - 1, 2, 2), Color.white);
            }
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
                popupStyle.fontSize = p.Size;
                Color c = p.Color; c.a = 1f - t * t;
                Rect r = new Rect(screen.x - 85, Screen.height - screen.y - 15, 170, 30);
                Text(r, p.Text, popupStyle, c);
            }
        }
        void DrawLowHealthPulse()
        {
            var p = GameManager.Instance.Player;
            if (p && p.Current <= p.Maximum * .3f)
            {
                float pulse = (.5f + Mathf.Sin(Time.unscaledTime * 6) * .5f) * .16f;
                Fill(new Rect(0, 0, 1280, 14), new Color(1, .1f, .2f, pulse));
                Fill(new Rect(0, 706, 1280, 14), new Color(1, .1f, .2f, pulse));
                Fill(new Rect(0, 0, 14, 720), new Color(1, .1f, .2f, pulse));
                Fill(new Rect(1266, 0, 14, 720), new Color(1, .1f, .2f, pulse));
            }
        }
        void DrawMain()
        {
            Fill(new Rect(0, 0, 1280, 720), new Color(.015f, .022f, .042f, .72f));
            Panel(new Rect(85, 58, 590, 604));
            Text(new Rect(125, 86, 510, 28), "⚔  GAME HÀNH ĐỘNG BẮN SÚNG HẦM NGỤC 2D  ⚔", small, gold);
            Text(new Rect(122, 124, 540, 80), "DUNGEON", title, Color.white);
            Text(new Rect(122, 184, 540, 80), "ESCAPE", title, gold);
            Fill(new Rect(125, 268, 480, 2), new Color(gold.r, gold.g, gold.b, .35f));
            Text(new Rect(125, 282, 510, 68), "Sáu tầng hầm ngục. Những thủ lĩnh Tinh Anh hung hãn.\nLàm chủ kỹ năng Lướt Kích, tích chuỗi Huyết Chiến & tìm đường sống!", normal, muted);
            if (!howTo && !settings)
            {
                if (Button(125, 368, 320, "▶   BẮT ĐẦU PHIÊU LƯU")) GameManager.Instance.Play();
                if (Button(125, 422, 320, "HƯỚNG DẪN & LUẬT CHƠI")) howTo = true;
                if (Button(125, 476, 320, "ÂM THANH & HÌNH ẢNH")) settings = true;
                if (Button(125, 530, 320, "TOÀN MÀN HÌNH (F11)", teal)) PauseManager.ToggleFullscreen();
                if (Button(125, 584, 320, "THOÁT GAME")) Quit();
            }

            Panel(new Rect(720, 95, 475, 240));
            Text(new Rect(755, 118, 400, 36), "BẢNG VÀNG THÀNH TÍCH", heading, gold);
            Fill(new Rect(755, 158, 405, 1), new Color(1, 1, 1, .12f));
            Text(new Rect(755, 176, 410, 36), "ĐIỂM CAO NHẤT        " + SaveManager.HighScore.ToString("N0"), normal, Color.white);
            Text(new Rect(755, 216, 410, 36), "PHÒNG SÂU NHẤT       " + SaveManager.HighestRoom + " / 6", normal, teal);
            Text(new Rect(755, 264, 410, 28), SaveManager.HighestRoom >= 6 ? "★ CHIẾN THẦN CHINH PHỤC HẦM NGỤC ★" : "Trạng thái: Đang trên hành trình khám phá", small, gold);
            Text(new Rect(755, 294, 410, 24), "Mẹo: Nhấn phím [F11] bất kỳ lúc nào để bật/tắt Full màn hình", small, muted);

            Panel(new Rect(720, 360, 475, 255), teal);
            Text(new Rect(755, 382, 410, 34), "CƠ CHẾ CHIẾN ĐẤU ĐẶC BIỆT", heading, teal);
            Text(new Rect(755, 424, 415, 175),
                "• LƯỚT KÍCH (DASH): Nhấn [SPACE] giúp bất tử tạm thời & cường hóa phát bắn kế tiếp (+50% Sát thương Chí Mạng).\n" +
                "• HUYẾT CHIẾN: Đạt chuỗi hạ gục Combo x3 trở lên sẽ hút +2 Máu mỗi khi tiêu diệt quái.\n" +
                "• ĐÀI TẾ CỔ: Nhấn [E] tại tượng thờ để nhận chúc phúc miễn phí.\n" +
                "• HOÀN HẢO: Dọn phòng không mất máu thưởng +250 Điểm & +5 Vàng.", small, Color.white);

            if (howTo)
            {
                Panel(new Rect(250, 75, 780, 570));
                Text(new Rect(290, 102, 700, 40), "HƯỚNG DẪN ĐIỀU KHIỂN & LUẬT CHƠI", heading, gold);
                Text(new Rect(290, 158, 700, 395),
                    "WASD / Phím mũi tên     Di chuyển nhân vật 8 hướng\n" +
                    "Chuột / Chuột trái      Ngắm bắn & Khai hỏa vũ khí\n" +
                    "Phím R                  Nạp đạn từ băng đạn dự trữ\n" +
                    "Phím SPACE              Lướt né đòn (Miễn sát thương + Bắn phát tiếp theo x1.5 Chí mạng)\n" +
                    "Phím E                  Mở Rương báu / Cầu nguyện Đài Tế / Mua đồ tại Thương Nhân\n" +
                    "Phím 1 / 2 / 3          Đổi nhanh giữa Súng Lục, Tiểu Liên (SMG) và Hoa Cải (Shotgun)\n" +
                    "Phím F11                Bật / Tắt chế độ Toàn màn hình (Fullscreen)\n" +
                    "Phím ESC                Tạm dừng trò chơi / Đóng bảng cửa sổ\n\n" +
                    "LUẬT CHƠI HẦM NGỤC:\n" +
                    "• Quái vật Tinh Anh (viền vàng) có +60% Máu nhưng rơi gấp đôi Điểm, nhiều Vàng, Đạn & Bình máu.\n" +
                    "• Hạ quái liên tiếp trong 5 giây để tăng Combo lên x4 và kích hoạt Hút Máu Huyết Chiến.\n" +
                    "• Dọn sạch quái trong phòng mà không bị trúng đòn để nhận thưởng Hoàn Hảo!", normal, Color.white);
                if (Button(290, 570, 700, "QUAY LẠI MENU CHÍNH")) howTo = false;
            }
            if (settings) DrawSettings();
        }
        void DrawHUD()
        {
            var g = GameManager.Instance; var p = g.Player; var w = p.GetComponent<WeaponManager>(); var s = g.Score;
            var dash = p.GetComponent<PlayerDash>();

            // Góc Trên-Trái: Thanh Máu & Chỉ số gọn gàng trên dải viền ngoài tường Bắc
            Panel(new Rect(14, 8, 290, 52));
            Text(new Rect(24, 12, 145, 22), "CHIẾN BINH", small, gold);
            Text(new Rect(120, 11, 175, 22), p.Current + " / " + p.Maximum + " MÁU", small, Color.white);
            Fill(new Rect(24, 31, 270, 10), new Color(.16f, .1f, .18f));
            float hpRatio = Mathf.Clamp01((float)p.Current / p.Maximum);
            Fill(new Rect(24, 31, 270f * hpRatio, 10), crimson);
            OutlineBox(new Rect(24, 31, 270, 10), new Color(1, 1, 1, .2f));
            string statsLine = "ST " + Mathf.RoundToInt(w.DamageMultiplier * 100) + "%  •  Tốc bắn " + Mathf.RoundToInt(w.FireRateMultiplier * 100) + "%  •  Tốc chạy " + p.GetComponent<PlayerMovement>().Speed.ToString("0.0");
            Text(new Rect(24, 42, 275, 18), statsLine, small, muted);

            // Chính Giữa-Trên: Tiến trình 6 Phòng mỏng gọn
            Panel(new Rect(390, 8, 500, 52));
            Text(new Rect(400, 11, 480, 20), "PHÒNG " + (g.Rooms.Index + 1) + "/6 — " + RoomManager.Titles[g.Rooms.Index], smallCentered, gold);
            for (int i = 0; i < 6; i++)
            {
                float bx = 434 + i * 70, by = 30;
                Rect node = new Rect(bx, by, 56, 12);
                Color nodeCol = i < g.Rooms.Index ? teal : (i == g.Rooms.Index ? gold : new Color(.18f, .22f, .3f));
                Fill(node, nodeCol);
                OutlineBox(node, new Color(1, 1, 1, .4f), 1);
                string tag = i == 3 ? "SHOP" : (i == 5 ? "BOSS" : "P." + (i + 1));
                Text(new Rect(bx, by - 3, 56, 16), tag, smallCentered, i <= g.Rooms.Index ? Color.black : muted);
                if (i < 5) Fill(new Rect(bx + 56, by + 5, 14, 2), i < g.Rooms.Index ? teal : new Color(.25f, .3f, .4f));
            }
            string statusText = g.Rooms.Cleared
                ? (g.Rooms.IsShop ? "KHU AN TOÀN • MUA ĐỒ [E] HOẶC QUA CỔNG ĐÔNG →" : "CỔNG ĐÔNG ĐÃ MỞ • TIẾP TỤC →")
                : "QUÁI CÒN LẠI: " + g.Rooms.EnemiesRemaining + (g.Rooms.ShrineAvailable ? "  •  ĐÀI TẾ [E]" : "");
            Text(new Rect(400, 42, 480, 18), statusText, smallCentered, g.Rooms.Cleared ? teal : Color.white);

            // Góc Trên-Phải: Điểm số, Vàng, Combo & Phím tắt F11
            Panel(new Rect(976, 8, 290, 52));
            Text(new Rect(988, 11, 175, 22), "ĐIỂM: " + s.Points.ToString("N0"), small, Color.white);
            Text(new Rect(1155, 11, 105, 22), "[F11] Full MH", small, muted);
            Text(new Rect(988, 28, 130, 22), "VÀNG: " + s.Coins, small, gold);
            Color comboCol = s.Combo >= 3 ? new Color(1f, .45f, .35f) : (s.Combo > 1 ? brightGold : muted);
            Text(new Rect(1110, 28, 150, 22), s.Combo >= 3 ? "HUYẾT CHIẾN x" + s.Combo : "COMBO x" + s.Combo, small, comboCol);
            Fill(new Rect(988, 48, 266, 5), new Color(.14f, .16f, .22f));
            if (s.ComboTimer > 0)
                Fill(new Rect(988, 48, 266f * s.ComboTimer, 5), s.Combo >= 3 ? crimson : gold);

            // Góc Dưới-Trái: Kho Vũ Khí & Đạn (Nằm gọn dưới tường Nam, không đè lên map)
            Panel(new Rect(14, 658, 390, 54));
            for (int i = 0; i < 3; i++)
            {
                bool owned = w.Has(i);
                bool active = w.Index == i;
                Rect slot = new Rect(24 + i * 112, 663, 106, 17);
                Fill(slot, active ? gold : (owned ? new Color(.16f, .22f, .32f) : new Color(.08f, .1f, .15f)));
                OutlineBox(slot, active ? brightGold : new Color(1, 1, 1, .15f));
                string wName = "[" + (i + 1) + "] " + WeaponNamesVi[i];
                Text(new Rect(slot.x, slot.y - 1, slot.width, 18), owned ? wName : "[" + (i + 1) + "] KHÓA", smallCentered, active ? Color.black : (owned ? Color.white : muted));
            }
            Text(new Rect(24, 682, 235, 26), WeaponNamesVi[w.Index] + "  " + w.Ammo + " / " + w.Reserve, normal, Color.white);
            Text(new Rect(245, 684, 155, 22), w.Reloading ? "ĐANG NẠP " + Mathf.RoundToInt(w.ReloadProgress * 100) + "%" : (w.Ammo == 0 ? "[R] NẠP ĐẠN NGAY!" : "[R] Nạp đạn"), small, w.Ammo == 0 ? gold : muted);
            float magRatio = w.Reloading ? w.ReloadProgress : Mathf.Clamp01((float)w.Ammo / w.Current.Magazine);
            Fill(new Rect(24, 704, 368, 4), new Color(.14f, .18f, .24f));
            Fill(new Rect(24, 704, 368f * magRatio, 4), w.Reloading ? gold : teal);

            // Góc Dưới-Phải: Kỹ năng Lướt (Dash) & Cường hóa Chí mạng
            Panel(new Rect(976, 658, 290, 54), dash.EmpoweredShot ? brightGold : teal);
            float ready = dash.Ready;
            string dashLabel = dash.EmpoweredShot ? "★ ĐẠN CHÍ MẠNG SẴN SÀNG (x1.5) ★" : (ready >= 1 ? "[SPACE] LƯỚT NÉ ĐÒN SẴN SÀNG" : "ĐANG HỒI LƯỚT...");
            Text(new Rect(988, 663, 268, 20), dashLabel, small, dash.EmpoweredShot ? brightGold : teal);
            Fill(new Rect(988, 684, 266, 8), new Color(.12f, .18f, .22f));
            Fill(new Rect(988, 684, 266 * ready, 8), dash.EmpoweredShot ? brightGold : teal);
            Text(new Rect(988, 694, 268, 18), "Né sát thương & cường hóa phát bắn", small, muted);

            // Gợi ý tương tác [E] nằm gọn ở giữa mép dưới màn hình
            if (Time.unscaledTime < promptUntil)
            {
                Panel(new Rect(425, 664, 430, 44), gold);
                Text(new Rect(435, 673, 410, 26), prompt, centered, brightGold);
            }

            // Thông báo sự kiện (Toast) nhỏ gọn, mờ dần nhanh để không che khuất tầm nhìn
            if (Time.unscaledTime < toastUntil)
            {
                float remain = toastUntil - Time.unscaledTime;
                float alpha = Mathf.Clamp01(Mathf.Min(remain * 2.2f, 1f));
                Panel(new Rect(390, 64, 500, 44), new Color(gold.r, gold.g, gold.b, alpha * .7f));
                Text(new Rect(400, 67, 480, 38), toast, smallCentered, new Color(brightGold.r, brightGold.g, brightGold.b, alpha));
            }

            // Thanh máu Boss (Nằm gọn ở giữa mép dưới khi vào phòng Boss)
            var boss = g.Rooms.Boss;
            if (boss && !boss.Dead)
            {
                var bc = boss.GetComponent<BossController>();
                Panel(new Rect(415, 658, 450, 54), crimson);
                string phaseTag = bc && bc.PhaseTwo ? "HỘ VỆ HẦM NGỤC • CUỒNG NỘ (GIAI ĐOẠN II)" : "BOSS: HỘ VỆ HẦM NGỤC";
                Text(new Rect(425, 663, 430, 20), phaseTag + "   " + boss.Current + " / " + boss.MaxHealth, smallCentered, bc && bc.PhaseTwo ? brightGold : Color.white);
                Fill(new Rect(428, 686, 424, 12), new Color(.18f, .08f, .18f));
                Fill(new Rect(428, 686, 424f * boss.Current / boss.MaxHealth, 12), bc && bc.PhaseTwo ? new Color(1f, .25f, .55f) : new Color(.82f, .22f, .72f));
                OutlineBox(new Rect(428, 686, 424, 12), new Color(1, 1, 1, .25f));
            }
        }
        void DrawPause()
        {
            Fill(new Rect(0, 0, 1280, 720), new Color(0, 0, 0, .68f));
            Panel(new Rect(420, 115, 440, 490));
            Text(new Rect(455, 140, 370, 60), "TẠM DỪNG", title, gold);
            Text(new Rect(455, 202, 370, 26), "Đang ở Phòng " + (GameManager.Instance.Rooms.Index + 1) + " / 6 — " + RoomManager.Titles[GameManager.Instance.Rooms.Index], small, muted);
            if (settings) return;
            if (Button(465, 248, 350, "TIẾP TỤC CHƠI")) GameManager.Instance.Pause(false);
            if (Button(465, 304, 350, "TOÀN MÀN HÌNH (F11)", teal)) PauseManager.ToggleFullscreen();
            if (Button(465, 360, 350, "CÀI ĐẶT ÂM THANH")) settings = true;
            if (Button(465, 416, 350, "VỀ MENU CHÍNH")) GameManager.Instance.MainMenu();
            if (Button(465, 472, 350, "THOÁT GAME")) Quit();
        }
        void DrawSettings()
        {
            Panel(new Rect(350, 175, 580, 370));
            Text(new Rect(390, 202, 500, 45), "CÀI ĐẶT ÂM THANH & HÌNH ẢNH", heading, gold);
            Text(new Rect(390, 265, 500, 32), "ÂM LƯỢNG TỔNG:   " + Mathf.RoundToInt(SaveManager.Volume * 100) + "%", normal, Color.white);
            float volume = GUI.HorizontalSlider(new Rect(390, 312, 500, 25), SaveManager.Volume, 0, 1);
            if (Mathf.Abs(volume - SaveManager.Volume) > .001f) SaveManager.SetVolume(volume);
            if (Button(390, 365, 500, "BẬT / TẮT TOÀN MÀN HÌNH (F11)", teal)) PauseManager.ToggleFullscreen();
            if (Button(390, 425, 500, "LƯU & QUAY LẠI")) settings = false;
        }
        void DrawEnd(bool victory)
        {
            var g = GameManager.Instance; var s = g.Score;
            Fill(new Rect(0, 0, 1280, 720), new Color(.01f, .02f, .04f, .88f));
            Panel(new Rect(320, 55, 640, 610), victory ? gold : crimson);
            Text(new Rect(365, 80, 550, 75), victory ? "CHIẾN THẮNG" : "THẤT BẠI", title, victory ? gold : crimson);
            string rank = s.Points >= 9000 ? "S  (ĐẠI CHIẾN THẦN)" : s.Points >= 6000 ? "A  (THỢ SĂN TINH ANH)" : s.Points >= 3000 ? "B  (CHIẾN BINH DÀY DẠN)" : "C  (TÂN BINH QUẢ CẢM)";
            Text(new Rect(365, 160, 550, 32), victory ? "Hộ Vệ Hầm Ngục đã gục ngã. Bạn đã giành lại tự do!" : "Bạn đã chiến đấu hết mình nơi hầm ngục tối tăm.", normal, muted);
            Fill(new Rect(365, 202, 550, 2), new Color(1, 1, 1, .12f));
            Text(new Rect(365, 218, 540, 275),
                "ĐÁNH GIÁ CHIẾN TÍCH   " + rank + "\n" +
                "TỔNG ĐIỂM ĐẠT ĐƯỢC    " + s.Points.ToString("N0") + "\n" +
                "VÀNG THU THẬP         " + s.CoinsCollected + "  (Còn dư " + s.Coins + ")\n" +
                "QUÁI VẬT TIÊU DIỆT    " + s.Kills + "\n" +
                "SỐ PHÒNG VƯỢT QUA     " + s.RoomsCleared + " / 5\n" +
                "THỜI GIAN CHIẾN ĐẤU   " + System.TimeSpan.FromSeconds(g.TimePlayed).ToString(@"mm\:ss") + "\n" +
                "KỶ LỤC ĐIỂM CAO NHẤT  " + SaveManager.HighScore.ToString("N0"), normal, Color.white);
            if (Button(365, 520, 550, victory ? "CHƠI LẠI TỪ ĐẦU" : "THỬ LẠI NGAY")) g.Play();
            if (Button(365, 576, 550, "VỀ MENU CHÍNH")) g.MainMenu();
        }
        void DrawShop()
        {
            var g = GameManager.Instance; var w = g.Player.GetComponent<WeaponManager>();
            Panel(new Rect(300, 120, 680, 495), gold);
            Text(new Rect(335, 142, 610, 38), "CỬA HÀNG CỦA THƯƠNG NHÂN BÍ ẨN", heading, gold);
            Text(new Rect(335, 182, 610, 26), "VÀNG HIỆN CÓ: " + g.Score.Coins + " Vàng       •       Nhấn [E / ESC] để Đóng", small, teal);
            for (int i = 0; i < ShopManager.Labels.Length; i++)
            {
                float x = 335 + (i % 2) * 310, y = 228 + (i / 2) * 68;
                bool owned = (i == 2 && w.Has(1)) || (i == 3 && w.Has(2));
                string label = owned ? ShopManager.Labels[i] + "  ·  ĐÃ SỞ HỮU" : ShopManager.Labels[i] + "  ·  " + ShopManager.Prices[i] + " Vàng";
                Color btnColor = owned ? muted : (g.Score.Coins >= ShopManager.Prices[i] ? gold : new Color(.45f, .42f, .38f));
                if (Button(x, y, 295, label, btnColor)) shop.Buy(i);
            }
            if (Button(335, 535, 605, "TIẾP TỤC HÀNH TRÌNH", teal)) shop.Close();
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
