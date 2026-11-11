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
        readonly Color ink = new Color(.038f, .05f, .078f, .96f),
            panelInner = new Color(.07f, .09f, .14f, .95f),
            gold = new Color(.95f, .76f, .38f),
            brightGold = new Color(1f, .88f, .55f),
            muted = new Color(.62f, .69f, .78f),
            teal = new Color(.28f, .92f, .86f),
            crimson = new Color(.92f, .28f, .42f);
        GUIStyle small, normal, title, heading, button, centered, smallCentered, popupStyle;
        string toast = "", prompt = ""; float toastUntil, promptUntil, flashUntil;
        bool howTo, settings; ShopManager shop;
        readonly List<FloatingText> popups = new List<FloatingText>();
        public bool BlocksShooting => settings || howTo || (shop && shop.IsOpen);
        public bool CloseOverlay()
        {
            if (settings) { settings = false; return true; }
            if (howTo) { howTo = false; return true; }
            return false;
        }
        void Awake() { Instance = this; shop = GetComponent<ShopManager>(); }
        public void Notify(string text) { toast = text; toastUntil = Time.unscaledTime + 3.2f; }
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
            normal = new GUIStyle(GUI.skin.label) { fontSize = 19, fontStyle = FontStyle.Normal };
            small = new GUIStyle(normal) { fontSize = 13, fontStyle = FontStyle.Bold };
            heading = new GUIStyle(normal) { fontSize = 26, fontStyle = FontStyle.Bold };
            title = new GUIStyle(normal) { fontSize = 56, fontStyle = FontStyle.Bold };
            centered = new GUIStyle(normal) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            smallCentered = new GUIStyle(small) { alignment = TextAnchor.MiddleCenter };
            popupStyle = new GUIStyle(normal) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            button = new GUIStyle(GUI.skin.button) { fontSize = 17, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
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
            GUI.Label(new Rect(r.x + 1.5f, r.y + 1.5f, r.width, r.height), text, style);
            GUI.color = color;
            GUI.Label(r, text, style);
            GUI.color = Color.white;
        }
        bool Button(float x, float y, float w, string label, Color? accent = null)
        {
            Rect r = new Rect(x, y, w, 43);
            Fill(new Rect(x + 2, y + 3, w, 43), new Color(0, 0, 0, .55f));
            GUI.backgroundColor = accent ?? gold;
            bool hit = GUI.Button(r, label, button);
            GUI.backgroundColor = Color.white;
            OutlineBox(r, brightGold, 1);
            return hit;
        }
        void Panel(Rect r, Color? accent = null)
        {
            Color frame = accent ?? gold;
            Fill(new Rect(r.x + 4, r.y + 5, r.width, r.height), new Color(0, 0, 0, .5f));
            Fill(r, ink);
            Fill(new Rect(r.x + 3, r.y + 3, r.width - 6, r.height - 6), panelInner);
            OutlineBox(r, new Color(frame.r, frame.g, frame.b, .45f), 1);
            Fill(new Rect(r.x, r.y, r.width, 3), frame);
            Fill(new Rect(r.x + 4, r.y + 4, 8, 2), frame);
            Fill(new Rect(r.xMax - 12, r.y + 4, 8, 2), frame);
        }
        void OnGUI()
        {
            Styles();
            DrawPopups();
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(Screen.width / 1280f, Screen.height / 720f, 1));
            var game = GameManager.Instance;
            if (game.State == RunState.Menu) { DrawMain(); return; }
            if (!game.Player) return;
            DrawVignette();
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
                Rect r = new Rect(screen.x - 70, Screen.height - screen.y - 15, 140, 30);
                Text(r, p.Text, popupStyle, c);
            }
        }
        void DrawVignette()
        {
            Fill(new Rect(0, 0, 1280, 26), new Color(.01f, .015f, .03f, .45f));
            Fill(new Rect(0, 694, 1280, 26), new Color(.01f, .015f, .03f, .45f));
            var p = GameManager.Instance.Player;
            if (p && p.Current <= p.Maximum * .3f)
            {
                float pulse = (.5f + Mathf.Sin(Time.unscaledTime * 6) * .5f) * .18f;
                Fill(new Rect(0, 0, 1280, 18), new Color(1, .1f, .2f, pulse));
                Fill(new Rect(0, 702, 1280, 18), new Color(1, .1f, .2f, pulse));
                Fill(new Rect(0, 0, 18, 720), new Color(1, .1f, .2f, pulse));
                Fill(new Rect(1262, 0, 18, 720), new Color(1, .1f, .2f, pulse));
            }
        }
        void DrawMain()
        {
            Fill(new Rect(0, 0, 1280, 720), new Color(.015f, .022f, .042f, .72f));
            Panel(new Rect(85, 58, 590, 604));
            Text(new Rect(125, 88, 510, 28), "⚔  TACTICAL TOP-DOWN DUNGEON ACTION  ⚔", small, gold);
            Text(new Rect(122, 128, 540, 80), "DUNGEON", title, Color.white);
            Text(new Rect(122, 190, 540, 80), "ESCAPE", title, gold);
            Fill(new Rect(125, 275, 480, 2), new Color(gold.r, gold.g, gold.b, .35f));
            Text(new Rect(125, 290, 510, 68), "Six chambers. Deadly elite wardens. One immortal Guardian.\nMaster the Dash-Strike, chain Bloodlust combos & reclaim the light.", normal, muted);
            if (!howTo && !settings)
            {
                if (Button(125, 378, 300, "▶   ENTER THE DUNGEON")) GameManager.Instance.Play();
                if (Button(125, 434, 300, "TACTICAL COMPENDIUM")) howTo = true;
                if (Button(125, 490, 300, "AUDIO & SETTINGS")) settings = true;
                if (Button(125, 546, 300, "EXIT TO DESKTOP")) Quit();
            }

            Panel(new Rect(720, 110, 475, 235));
            Text(new Rect(755, 134, 400, 36), "HALL OF LEGENDS", heading, gold);
            Fill(new Rect(755, 174, 405, 1), new Color(1, 1, 1, .12f));
            Text(new Rect(755, 192, 410, 40), "HIGH SCORE          " + SaveManager.HighScore.ToString("N0"), normal, Color.white);
            Text(new Rect(755, 234, 410, 40), "DEEPEST CHAMBER     " + SaveManager.HighestRoom + " / 6", normal, teal);
            Text(new Rect(755, 282, 410, 30), SaveManager.HighestRoom >= 6 ? "★ DUNGEON CONQUEROR ★" : "Status: Expedition in Progress", small, gold);

            Panel(new Rect(720, 375, 475, 235), teal);
            Text(new Rect(755, 398, 410, 34), "COMBAT DOCTRINE", heading, teal);
            Text(new Rect(755, 442, 415, 150),
                "• SHADOW STEP: Dash [SPACE] empowers your next shot (+50% CRIT).\n" +
                "• BLOODLUST: Maintain Combo x3+ to leech +2 HP per kill.\n" +
                "• ANCIENT SHRINES: Activate [E] in combat rooms for free blessings.\n" +
                "• FLAWLESS CLEAR: Clear a room unscathed for +250 pts & +5 Gold.", small, Color.white);

            if (howTo)
            {
                Panel(new Rect(280, 85, 720, 550));
                Text(new Rect(320, 112, 640, 45), "TACTICAL COMPENDIUM & CONTROLS", heading, gold);
                Text(new Rect(320, 172, 640, 360),
                    "WASD / Arrow Keys       Move in 8 directions\n" +
                    "Mouse / Left Click      Aim & Fire current weapon\n" +
                    "R                       Reload magazine from reserve ammo\n" +
                    "SPACE                   Shadow-Step Dash (Invulnerable + Next Shot 1.5x CRIT)\n" +
                    "E                       Open Chest / Activate Shrine / Trade with Merchant\n" +
                    "1 / 2 / 3               Switch between Pistol, SMG, and Shotgun\n" +
                    "ESC                     Pause / Close active window\n\n" +
                    "DUNGEON RULES:\n" +
                    "• Golden Elite enemies have +60% HP but drop extra Gold, Potions & Ammo.\n" +
                    "• Chain kills within 5s to build Combo up to x4 and trigger Bloodlust healing.\n" +
                    "• Clear all hostiles without taking damage for a Flawless Chamber bonus!", normal, Color.white);
                if (Button(320, 558, 640, "RETURN TO MENU")) howTo = false;
            }
            if (settings) DrawSettings();
        }
        void DrawHUD()
        {
            var g = GameManager.Instance; var p = g.Player; var w = p.GetComponent<WeaponManager>(); var s = g.Score;
            var dash = p.GetComponent<PlayerDash>();

            // Top-Left: Player Status & Vitality
            Panel(new Rect(20, 18, 320, 108));
            Text(new Rect(36, 28, 290, 28), "VANGUARD", small, gold);
            Text(new Rect(135, 26, 190, 28), p.Current + " / " + p.Maximum + " HP", normal, Color.white);
            Fill(new Rect(36, 58, 288, 16), new Color(.16f, .1f, .18f));
            float hpRatio = Mathf.Clamp01((float)p.Current / p.Maximum);
            Fill(new Rect(36, 58, 288f * hpRatio, 16), crimson);
            Fill(new Rect(36, 58, 288f * hpRatio, 4), new Color(1f, .55f, .65f, .6f));
            OutlineBox(new Rect(36, 58, 288, 16), new Color(1, 1, 1, .2f));
            string statsLine = "DMG " + Mathf.RoundToInt(w.DamageMultiplier * 100) + "%   •   ROF " + Mathf.RoundToInt(w.FireRateMultiplier * 100) + "%   •   SPD " + p.GetComponent<PlayerMovement>().Speed.ToString("0.0");
            Text(new Rect(36, 84, 290, 24), statsLine, small, muted);

            // Top-Center: Chamber Progress Stepper & Objective
            Panel(new Rect(365, 18, 550, 108));
            Text(new Rect(380, 25, 520, 24), "CHAMBER " + (g.Rooms.Index + 1) + " / 6   —   " + RoomManager.Titles[g.Rooms.Index], smallCentered, gold);
            for (int i = 0; i < 6; i++)
            {
                float bx = 430 + i * 72, by = 54;
                Rect node = new Rect(bx, by, 56, 16);
                Color nodeCol = i < g.Rooms.Index ? teal : (i == g.Rooms.Index ? gold : new Color(.18f, .22f, .3f));
                Fill(node, nodeCol);
                OutlineBox(node, Color.white, 1);
                string tag = i == 3 ? "SHOP" : (i == 5 ? "BOSS" : "RM " + (i + 1));
                Text(new Rect(bx, by - 1, 56, 18), tag, smallCentered, i <= g.Rooms.Index ? Color.black : muted);
                if (i < 5) Fill(new Rect(bx + 56, by + 7, 16, 2), i < g.Rooms.Index ? teal : new Color(.25f, .3f, .4f));
            }
            string statusText = g.Rooms.Cleared
                ? (g.Rooms.IsShop ? "SANCTUARY OPEN  •  TRADE [E] OR EXIT EAST →" : "EASTERN GATE UNLOCKED  •  PROCEED →")
                : "HOSTILES REMAINING: " + g.Rooms.EnemiesRemaining + (g.Rooms.ShrineAvailable ? "   •   SHRINE READY [E]" : "");
            Text(new Rect(380, 82, 520, 28), statusText, smallCentered, g.Rooms.Cleared ? teal : Color.white);

            // Top-Right: Score, Gold & Combo Meter
            Panel(new Rect(940, 18, 320, 108));
            Text(new Rect(958, 26, 285, 30), "SCORE   " + s.Points.ToString("N0"), normal, Color.white);
            Text(new Rect(958, 56, 160, 28), "GOLD   " + s.Coins, normal, gold);
            Color comboCol = s.Combo >= 3 ? new Color(1f, .45f, .35f) : (s.Combo > 1 ? brightGold : muted);
            Text(new Rect(1105, 56, 145, 28), s.Combo >= 3 ? "BLOODLUST x" + s.Combo : "COMBO x" + s.Combo, small, comboCol);
            Fill(new Rect(958, 92, 284, 8), new Color(.14f, .16f, .22f));
            if (s.ComboTimer > 0)
                Fill(new Rect(958, 92, 284f * s.ComboTimer, 8), s.Combo >= 3 ? crimson : gold);

            // Bottom-Left: Weapon Deck & Ammunition
            Panel(new Rect(20, 594, 395, 106));
            for (int i = 0; i < 3; i++)
            {
                bool owned = w.Has(i);
                bool active = w.Index == i;
                Rect slot = new Rect(36 + i * 118, 606, 110, 24);
                Fill(slot, active ? gold : (owned ? new Color(.16f, .22f, .32f) : new Color(.08f, .1f, .15f)));
                OutlineBox(slot, active ? brightGold : new Color(1, 1, 1, .15f));
                string wName = "[" + (i + 1) + "] " + w.Weapons[i].Title.ToUpper();
                Text(slot, owned ? wName : "[" + (i + 1) + "] LOCKED", smallCentered, active ? Color.black : (owned ? Color.white : muted));
            }
            Text(new Rect(36, 636, 260, 34), w.Current.Title.ToUpper() + "   " + w.Ammo + " / " + w.Reserve, heading, Color.white);
            float magRatio = w.Reloading ? w.ReloadProgress : Mathf.Clamp01((float)w.Ammo / w.Current.Magazine);
            Fill(new Rect(36, 676, 360, 10), new Color(.14f, .18f, .24f));
            Fill(new Rect(36, 676, 360f * magRatio, 10), w.Reloading ? gold : teal);
            Text(new Rect(250, 642, 150, 26), w.Reloading ? "RELOADING " + Mathf.RoundToInt(w.ReloadProgress * 100) + "%" : (w.Ammo == 0 ? "[R] RELOAD!" : "[R] RELOAD"), small, w.Ammo == 0 ? gold : muted);

            // Bottom-Right: Shadow-Step Dash & Empower Status
            Panel(new Rect(960, 608, 300, 92), dash.EmpoweredShot ? brightGold : teal);
            float ready = dash.Ready;
            string dashLabel = dash.EmpoweredShot ? "★ CRIT SHOT ARMED (1.5x) ★" : (ready >= 1 ? "[SPACE] SHADOW DASH READY" : "DASH RECHARGING...");
            Text(new Rect(978, 620, 265, 26), dashLabel, small, dash.EmpoweredShot ? brightGold : teal);
            Fill(new Rect(978, 654, 264, 12), new Color(.12f, .18f, .22f));
            Fill(new Rect(978, 654, 264 * ready, 12), dash.EmpoweredShot ? brightGold : teal);
            Text(new Rect(978, 672, 265, 20), "Dodge damage & empower next shot", small, muted);

            // Center Toast Banner
            if (Time.unscaledTime < toastUntil)
            {
                float remain = toastUntil - Time.unscaledTime;
                float alpha = Mathf.Clamp01(Mathf.Min(remain * 2f, 1f));
                Panel(new Rect(330, 138, 620, 66), new Color(gold.r, gold.g, gold.b, alpha));
                Text(new Rect(345, 144, 590, 54), toast, centered, new Color(brightGold.r, brightGold.g, brightGold.b, alpha));
            }
            if (Time.unscaledTime < promptUntil)
            {
                Panel(new Rect(390, 636, 500, 50), gold);
                Text(new Rect(400, 641, 480, 40), prompt, centered, brightGold);
            }

            // Boss Health Bar
            var boss = g.Rooms.Boss;
            if (boss && !boss.Dead)
            {
                var bc = boss.GetComponent<BossController>();
                Panel(new Rect(350, 535, 580, 68), crimson);
                string phaseTag = bc && bc.PhaseTwo ? "DUNGEON GUARDIAN  •  PHASE II (ENRAGED)" : "DUNGEON GUARDIAN  •  ANCIENT WARDEN";
                Text(new Rect(370, 542, 540, 26), phaseTag + "    " + boss.Current + " / " + boss.MaxHealth, smallCentered, bc && bc.PhaseTwo ? brightGold : Color.white);
                Fill(new Rect(370, 574, 540, 14), new Color(.18f, .08f, .18f));
                Fill(new Rect(370, 574, 540f * boss.Current / boss.MaxHealth, 14), bc && bc.PhaseTwo ? new Color(1f, .25f, .55f) : new Color(.82f, .22f, .72f));
                OutlineBox(new Rect(370, 574, 540, 14), new Color(1, 1, 1, .25f));
            }
        }
        void DrawPause()
        {
            Fill(new Rect(0, 0, 1280, 720), new Color(0, 0, 0, .68f));
            Panel(new Rect(420, 140, 440, 450));
            Text(new Rect(455, 168, 370, 65), "PAUSED", title, gold);
            Text(new Rect(455, 232, 370, 28), "Expedition on hold — Chamber " + (GameManager.Instance.Rooms.Index + 1) + " / 6", small, muted);
            if (settings) return;
            if (Button(465, 285, 350, "RESUME EXPEDITION")) GameManager.Instance.Pause(false);
            if (Button(465, 345, 350, "AUDIO & SETTINGS")) settings = true;
            if (Button(465, 405, 350, "RETURN TO MAIN MENU")) GameManager.Instance.MainMenu();
            if (Button(465, 465, 350, "QUIT TO DESKTOP")) Quit();
        }
        void DrawSettings()
        {
            Panel(new Rect(350, 200, 580, 330));
            Text(new Rect(390, 230, 500, 50), "AUDIO & SETTINGS", heading, gold);
            Text(new Rect(390, 302, 500, 35), "MASTER VOLUME   " + Mathf.RoundToInt(SaveManager.Volume * 100) + "%", normal, Color.white);
            float volume = GUI.HorizontalSlider(new Rect(390, 360, 500, 25), SaveManager.Volume, 0, 1);
            if (Mathf.Abs(volume - SaveManager.Volume) > .001f) SaveManager.SetVolume(volume);
            if (Button(390, 445, 500, "SAVE & BACK")) settings = false;
        }
        void DrawEnd(bool victory)
        {
            var g = GameManager.Instance; var s = g.Score;
            Fill(new Rect(0, 0, 1280, 720), new Color(.01f, .02f, .04f, .88f));
            Panel(new Rect(320, 55, 640, 610), victory ? gold : crimson);
            Text(new Rect(365, 82, 550, 80), victory ? "VICTORY" : "GAME OVER", title, victory ? gold : crimson);
            string rank = s.Points >= 9000 ? "S  (GRANDMASTER VANGUARD)" : s.Points >= 6000 ? "A  (ELITE SLAYER)" : s.Points >= 3000 ? "B  (DUNGEON VETERAN)" : "C  (CHALLENGER)";
            Text(new Rect(365, 165, 550, 32), victory ? "The Dungeon Guardian has fallen. Freedom is yours!" : "You fought bravely in the depths of the forgotten keep.", normal, muted);
            Fill(new Rect(365, 208, 550, 2), new Color(1, 1, 1, .12f));
            Text(new Rect(365, 224, 540, 275),
                "MASTERY RANK         " + rank + "\n" +
                "FINAL SCORE          " + s.Points.ToString("N0") + "\n" +
                "COINS COLLECTED      " + s.CoinsCollected + "  (" + s.Coins + " remaining)\n" +
                "HOSTILES SLAIN       " + s.Kills + "\n" +
                "CHAMBERS CLEARED     " + s.RoomsCleared + " / 5\n" +
                "EXPEDITION TIME      " + System.TimeSpan.FromSeconds(g.TimePlayed).ToString(@"mm\:ss") + "\n" +
                "ALL-TIME HIGH SCORE  " + SaveManager.HighScore.ToString("N0"), normal, Color.white);
            if (Button(365, 525, 550, victory ? "PLAY AGAIN" : "TRY AGAIN")) g.Play();
            if (Button(365, 582, 550, "MAIN MENU")) g.MainMenu();
        }
        void DrawShop()
        {
            var g = GameManager.Instance; var w = g.Player.GetComponent<WeaponManager>();
            Panel(new Rect(310, 125, 660, 490), gold);
            Text(new Rect(345, 148, 590, 40), "THE WANDERER'S ARCANE EMPORIUM", heading, gold);
            Text(new Rect(345, 190, 590, 28), "AVAILABLE GOLD: " + g.Score.Coins + " G       •       [E / ESC] Close Emporium", small, teal);
            for (int i = 0; i < ShopManager.Labels.Length; i++)
            {
                float x = 345 + (i % 2) * 300, y = 236 + (i / 2) * 68;
                bool owned = (i == 2 && w.Has(1)) || (i == 3 && w.Has(2));
                string label = owned ? ShopManager.Labels[i] + "  ·  OWNED" : ShopManager.Labels[i] + "  ·  " + ShopManager.Prices[i] + " G";
                Color btnColor = owned ? muted : (g.Score.Coins >= ShopManager.Prices[i] ? gold : new Color(.45f, .42f, .38f));
                if (Button(x, y, 285, label, btnColor)) shop.Buy(i);
            }
            if (Button(345, 535, 585, "CONTINUE EXPEDITION", teal)) shop.Close();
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
