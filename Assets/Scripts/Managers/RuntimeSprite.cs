using System.Collections.Generic;
using UnityEngine;

namespace DungeonEscape
{
    public static class RuntimeSprite
    {
        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();
        static readonly Color32 Outline = C("111521"), Stone = C("2d384c"), LightStone = C("586680"), DarkStone = C("1c2433"), Gold = C("e5b55c"), BrightGold = C("ffe394"), DarkGold = C("8f6329");
        static Texture2D tex;
        static Color32 C(string hex) { ColorUtility.TryParseHtmlString("#" + hex, out Color c); return c; }
        static void Begin()
        {
            tex = new Texture2D(32, 32, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            tex.SetPixels32(new Color32[1024]);
        }
        static void R(int x, int y, int w, int h, Color32 c)
        { for (int a = Mathf.Max(0, x); a < Mathf.Min(32, x + w); a++) for (int b = Mathf.Max(0, y); b < Mathf.Min(32, y + h); b++) tex.SetPixel(a, b, c); }
        static void Line(int x, int y, int dx, int dy, int length, Color32 c) { for (int i = 0; i < length; i++) R(x + dx * i, y + dy * i, 1, 1, c); }
        static void Circle(int cx, int cy, int r, Color32 c)
        {
            for (int x = -r; x <= r; x++) for (int y = -r; y <= r; y++)
                if (x * x + y * y <= r * r) R(cx + x, cy + y, 1, 1, c);
        }
        static Sprite Finish(string name)
        {
            tex.Apply();
            var s = Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(.5f, .5f), 32);
            s.name = name + " (procedural)";
            Cache[name] = s;
            return s;
        }
        public static Sprite Load(string name)
        {
            if (Cache.TryGetValue(name, out var cached) && cached) return cached;
            var procedural = GenerateProcedural(name);
            if (procedural) return procedural;
            var source = Resources.Load<Sprite>("Art/" + name);
            if (source) { Cache[name] = source; return source; }
            var texture = Resources.Load<Texture2D>("Art/" + name);
            if (!texture) return null;
            var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f), 32);
            sprite.name = name + " (runtime)"; Cache[name] = sprite; return sprite;
        }
        static Sprite GenerateProcedural(string name)
        {
            var oldState = Random.state;
            Random.InitState(4719 + name.GetHashCode());
            try
            {
                switch (name)
                {
                    case "floor":
                        Begin(); R(0, 0, 32, 32, C("1b2230"));
                        R(1, 1, 14, 14, C("283246")); R(17, 1, 14, 14, C("252f42"));
                        R(1, 17, 14, 14, C("252f42")); R(17, 17, 14, 14, C("2a3448"));
                        R(2, 14, 12, 1, C("3a4760")); R(18, 14, 12, 1, C("38455e"));
                        R(2, 30, 12, 1, C("3a4760")); R(18, 30, 12, 1, C("3d4b66"));
                        R(1, 2, 1, 12, C("344157")); R(17, 2, 1, 12, C("344157"));
                        for (int i = 0; i < 28; i++) R(Random.Range(2, 30), Random.Range(2, 30), Random.Range(1, 3), 1, C(i % 3 == 0 ? "354259" : "1f2737"));
                        Line(6, 5, 1, 1, 4, C("161c28")); Line(22, 21, 1, -1, 5, C("161c28"));
                        return Finish(name);
                    case "wall":
                        Begin(); R(0, 0, 32, 32, Outline);
                        for (int row = 0; row < 3; row++) for (int col = -1; col < 3; col++)
                        {
                            int x = col * 16 + (row % 2) * 8;
                            R(x, row * 10 + 2, 15, 9, Stone);
                            R(x + 1, row * 10 + 9, 13, 2, LightStone);
                            R(x + 1, row * 10 + 2, 13, 2, DarkStone);
                            R(x + 1, row * 10 + 4, 2, 5, C("3c4961"));
                        }
                        R(0, 0, 32, 2, C("131824")); R(0, 30, 32, 2, C("6b7a96"));
                        return Finish(name);
                    case "door":
                        Begin(); R(3, 0, 26, 32, Outline); R(5, 1, 22, 30, C("4d3526"));
                        for (int x = 6; x < 26; x += 4) { R(x, 1, 2, 30, C("664834")); R(x + 2, 1, 1, 30, C("362419")); }
                        for (int x = 7; x < 26; x += 5) { R(x, 1, 2, 30, Gold); R(x, 1, 1, 30, BrightGold); }
                        R(3, 5, 26, 4, LightStone); R(3, 23, 26, 4, LightStone);
                        for (int x = 6; x <= 24; x += 6) { R(x, 6, 2, 2, DarkStone); R(x, 24, 2, 2, DarkStone); }
                        Circle(16, 15, 4, Gold); Circle(16, 15, 2, Outline);
                        return Finish(name);
                    case "pillar":
                        Begin(); R(4, 1, 24, 6, Outline); R(5, 2, 22, 4, LightStone); R(6, 5, 20, 2, BrightGold);
                        R(7, 7, 18, 19, Outline); R(8, 7, 16, 19, Stone);
                        for (int x = 9; x <= 21; x += 4) { R(x, 7, 2, 19, LightStone); R(x + 2, 7, 1, 19, DarkStone); }
                        R(4, 25, 24, 6, Outline); R(5, 26, 22, 4, LightStone); R(6, 29, 20, 2, C("7e8ca6"));
                        return Finish(name);
                    case "statue":
                        Begin(); R(6, 0, 20, 6, Outline); R(7, 1, 18, 4, LightStone); R(9, 5, 14, 2, Gold);
                        R(8, 7, 16, 14, Outline); R(9, 7, 14, 13, Stone); R(11, 9, 10, 9, LightStone);
                        R(4, 10, 5, 11, Stone); R(23, 10, 5, 11, Stone);
                        R(5, 12, 3, 8, LightStone); R(24, 12, 3, 8, LightStone);
                        R(10, 20, 12, 10, Outline); R(11, 21, 10, 8, LightStone);
                        R(13, 24, 2, 2, BrightGold); R(17, 24, 2, 2, BrightGold);
                        R(15, 11, 2, 12, Gold); R(12, 16, 8, 2, Gold);
                        return Finish(name);
                    case "crate":
                        Begin(); R(3, 3, 26, 26, Outline); R(4, 4, 24, 24, C("7a4e2d"));
                        R(4, 4, 24, 3, C("a66e42")); R(4, 25, 24, 3, C("a66e42"));
                        R(4, 4, 3, 24, C("a66e42")); R(25, 4, 3, 24, C("a66e42"));
                        for (int x = 8; x < 24; x += 4) R(x, 7, 1, 18, C("4d2f1a"));
                        Line(7, 7, 1, 1, 18, C("b87d4d")); Line(8, 7, 1, 1, 17, C("b87d4d"));
                        Line(24, 7, -1, 1, 18, C("915e36"));
                        R(4, 4, 3, 3, Gold); R(25, 4, 3, 3, Gold); R(4, 25, 3, 3, Gold); R(25, 25, 3, 3, Gold);
                        return Finish(name);
                    case "barrel":
                        Begin(); R(7, 2, 18, 28, Outline); R(5, 5, 22, 22, Outline);
                        R(6, 6, 20, 20, C("8c5835")); R(8, 3, 16, 26, C("a36840")); R(11, 3, 8, 26, C("ba7a4e"));
                        for (int x = 9; x < 24; x += 4) R(x, 3, 1, 26, C("59361f"));
                        R(5, 7, 22, 3, LightStone); R(5, 22, 22, 3, LightStone);
                        R(6, 8, 20, 1, C("8595b0")); R(6, 23, 20, 1, C("8595b0"));
                        Circle(16, 15, 3, DarkGold); Circle(16, 15, 2, Gold);
                        return Finish(name);
                    case "chest":
                    case "chest_open":
                        bool open = name == "chest_open";
                        Begin(); R(3, 4, 26, 20, Outline); R(4, 5, 24, 18, C("7d472a"));
                        R(4, 15, 24, 7, open ? C("fff0a8") : C("a6633c"));
                        R(4, 5, 24, 3, Gold); R(7, 5, 3, 18, Gold); R(22, 5, 3, 18, Gold);
                        R(8, 5, 1, 18, BrightGold); R(23, 5, 1, 18, BrightGold);
                        R(13, 10, 6, 7, Gold); R(14, 11, 4, 5, BrightGold); R(15, 12, 2, 3, Outline);
                        if (open)
                        {
                            R(6, 15, 20, 5, C("ffdf6b")); R(9, 16, 4, 3, C("50e6ff")); R(18, 16, 4, 3, C("ff4d79"));
                            R(3, 22, 26, 7, Outline); R(4, 23, 24, 5, C("5c321c")); R(4, 26, 24, 2, Gold);
                        }
                        return Finish(name);
                    case "torch":
                        Begin(); R(13, 2, 6, 14, Outline); R(14, 3, 4, 12, C("6e4c30"));
                        R(10, 9, 12, 4, Outline); R(11, 10, 10, 2, Gold);
                        Circle(16, 20, 6, C("e64825")); Circle(16, 20, 4, C("ff9d2e"));
                        Circle(16, 20, 2, C("fff7ad")); R(15, 25, 2, 4, C("ffae3c")); R(16, 28, 1, 2, C("fff7ad"));
                        return Finish(name);
                    case "glow":
                        Begin();
                        for (int x = 0; x < 32; x++) for (int y = 0; y < 32; y++)
                        {
                            float d = Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f)) / 16f;
                            tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Pow(Mathf.Clamp01(1 - d), 2.2f)));
                        }
                        return Finish(name);
                    case "spark":
                        Begin(); R(13, 13, 6, 6, Color.white); R(15, 10, 2, 12, Color.white); R(10, 15, 12, 2, Color.white);
                        return Finish(name);
                    case "ring":
                        Begin();
                        for (int x = 0; x < 32; x++) for (int y = 0; y < 32; y++)
                        {
                            float d = Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f));
                            float ringAlpha = Mathf.Clamp01(1f - Mathf.Abs(d - 12.5f) / 2.2f);
                            float innerGlow = Mathf.Clamp01(1f - d / 14f) * .2f;
                            tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Max(ringAlpha, innerGlow)));
                        }
                        return Finish(name);
                    case "shell":
                        Begin();
                        R(12, 14, 8, 4, Outline);
                        R(13, 15, 6, 2, Gold);
                        R(13, 16, 4, 1, BrightGold);
                        return Finish(name);
                    case "slash":
                        Begin();
                        for (int i = -10; i <= 10; i++)
                        {
                            int sx = 16 + Mathf.RoundToInt(Mathf.Cos(i * .12f) * 10);
                            int sy = 16 + i;
                            R(sx, sy, 3, 2, Color.white);
                        }
                        return Finish(name);
                    case "projectile":
                        Begin();
                        R(6, 13, 20, 6, new Color32(255, 255, 255, 110));
                        R(9, 14, 17, 4, Color.white); R(25, 15, 4, 2, Color.white);
                        return Finish(name);
                    case "coin":
                        Begin(); Circle(16, 16, 8, Outline); Circle(16, 16, 7, Gold);
                        Circle(16, 16, 5, BrightGold); R(15, 12, 2, 8, DarkGold);
                        R(12, 19, 2, 2, Color.white);
                        return Finish(name);
                    case "health":
                        Begin(); R(12, 23, 8, 5, Outline); R(13, 24, 6, 3, Gold);
                        R(12, 19, 8, 5, C("a3ced6"));
                        Circle(16, 12, 8, Outline); Circle(16, 12, 7, C("b8e6ed"));
                        Circle(16, 11, 5, C("e62e5c")); Circle(16, 10, 3, C("ff5c82"));
                        R(12, 13, 2, 4, Color.white);
                        return Finish(name);
                    case "ammo":
                        Begin(); R(4, 6, 24, 19, Outline); R(5, 7, 22, 17, C("345954"));
                        R(5, 20, 22, 4, C("5c8f86")); R(5, 19, 22, 1, Outline);
                        for (int x = 8; x <= 22; x += 4) { R(x, 9, 3, 8, Gold); R(x, 9, 1, 8, BrightGold); R(x + 1, 17, 1, 2, C("ff7b47")); }
                        return Finish(name);
                    case "bones":
                        Begin();
                        Line(6, 6, 1, 1, 19, C("b8bfc9")); Line(7, 6, 1, 1, 19, C("dde3ed"));
                        Line(25, 6, -1, 1, 19, C("b8bfc9")); Line(24, 6, -1, 1, 19, C("dde3ed"));
                        Circle(16, 17, 6, Outline); Circle(16, 17, 5, C("e6e4d5"));
                        R(13, 16, 2, 2, Outline); R(17, 16, 2, 2, Outline); R(14, 12, 4, 3, C("c9c6b3"));
                        return Finish(name);
                    case "chain":
                        Begin();
                        for (int y = 1; y < 29; y += 6) { R(13, y, 6, 6, Outline); R(14, y + 1, 4, 4, LightStone); R(15, y + 2, 2, 2, Outline); }
                        return Finish(name);
                    case "blood":
                        Begin();
                        Circle(15, 15, 6, C("4a1c31")); Circle(19, 13, 4, C("63223e"));
                        Circle(11, 18, 3, C("3b1526")); Circle(22, 19, 2, C("63223e"));
                        return Finish(name);
                    case "sword":
                        Begin();
                        Line(6, 6, 1, 1, 18, C("b0c2cf")); Line(7, 6, 1, 1, 18, C("6d8091"));
                        Line(6, 14, 1, -1, 9, Gold); R(5, 5, 4, 4, C("6e452c")); R(4, 4, 2, 2, Gold);
                        return Finish(name);
                    case "rune":
                        Begin();
                        for (int i = 0; i < 360; i++)
                        {
                            float a = i * Mathf.Deg2Rad;
                            R(16 + Mathf.RoundToInt(Mathf.Cos(a) * 14), 16 + Mathf.RoundToInt(Mathf.Sin(a) * 14), 1, 1, Color.white);
                            if (i % 2 == 0) R(16 + Mathf.RoundToInt(Mathf.Cos(a) * 10), 16 + Mathf.RoundToInt(Mathf.Sin(a) * 10), 1, 1, Color.white);
                        }
                        Line(6, 6, 1, 1, 20, Color.white); Line(6, 26, 1, -1, 20, Color.white);
                        R(15, 3, 2, 26, Color.white); R(3, 15, 26, 2, Color.white);
                        return Finish(name);
                    case "pistol":
                    case "smg":
                    case "shotgun":
                        Begin();
                        int len = name == "pistol" ? 16 : (name == "smg" ? 22 : 26);
                        R(2, 9, 6, 9, Outline); R(3, 10, 4, 7, C("8f5d38"));
                        R(2, 16, len, 7, Outline); R(3, 17, len - 2, 5, C("a5bac7"));
                        R(3, 20, len - 3, 2, C("dcebf2"));
                        R(5, 17, 9, 2, C("455f70"));
                        if (name == "pistol") R(13, 18, 3, 2, Gold);
                        if (name == "shotgun") { R(9, 14, 10, 4, Outline); R(10, 15, 8, 2, C("b87642")); R(22, 17, 3, 5, Gold); }
                        if (name == "smg") { R(11, 10, 5, 8, Outline); R(12, 11, 3, 6, C("3a505e")); R(16, 18, 4, 2, C("50e6ff")); }
                        return Finish(name);
                    case "merchant":
                        return DrawActorSprite("merchant", 0, "merchant");
                }
                int underscore = name.LastIndexOf('_');
                if (underscore > 0 && int.TryParse(name.Substring(underscore + 1), out int frame))
                {
                    string actor = name.Substring(0, underscore);
                    return DrawActorSprite(actor, frame, name);
                }
                return null;
            }
            finally
            {
                Random.state = oldState;
            }
        }
        static Sprite DrawActorSprite(string actor, int frame, string key)
        {
            Begin(); int direction = frame / 2, step = frame % 2;
            if (actor == "bat")
            {
                int flap = step == 0 ? 3 : -3;
                for (int i = 0; i < 10; i++)
                {
                    int wy = 14 + (i * flap) / 3;
                    R(2 + i, wy, 2, 9 - i / 2, Outline); R(3 + i, wy + 1, 1, 7 - i / 2, C("6c3d82"));
                    R(28 - i, wy, 2, 9 - i / 2, Outline); R(28 - i, wy + 1, 1, 7 - i / 2, C("6c3d82"));
                }
                Circle(16, 16, 6, Outline); Circle(16, 16, 5, C("8c52a8"));
                R(12, 21, 3, 5, C("b87cd4")); R(17, 21, 3, 5, C("b87cd4"));
                R(13, 16, 2, 2, C("ff3b5c")); R(17, 16, 2, 2, C("ff3b5c"));
                R(14, 13, 1, 2, Color.white); R(17, 13, 1, 2, Color.white);
                return Finish(key);
            }
            Color32 armor = C(actor == "hero" ? "3b9ab8" : actor == "skeleton" ? "d4d2be" : actor == "orc" ? "58823b" : actor == "archer" ? "9e425e" : actor == "guardian" ? "63398c" : "3d6899");
            Color32 trim = C(actor == "hero" ? "6ce0ff" : actor == "skeleton" ? "969482" : actor == "orc" ? "85b360" : actor == "archer" ? "d46a89" : actor == "guardian" ? "b56eff" : "7aa8de");
            if (actor == "hero" || actor == "guardian" || actor == "merchant")
            {
                Color32 cape = actor == "hero" ? C("b83246") : actor == "guardian" ? C("3b1754") : C("2d4c70");
                R(6, 6, 20, 14, Outline); R(7, 7, 18, 12, cape);
            }
            R(9, 2 + step * 2, 6, 8, Outline); R(17, 4 - step * 2, 6, 8, Outline);
            R(10, 3 + step * 2, 4, 6, C("424c5c")); R(18, 5 - step * 2, 4, 6, C("424c5c"));
            R(7, 8, 18, 13, Outline); R(8, 9, 16, 11, armor);
            R(9, 16, 14, 3, trim);
            R(8, 9, 16, 3, C("4a3828")); R(14, 9, 4, 4, Gold);
            R(4, 10 + step, 5, 10, Outline); R(5, 11 + step, 3, 8, armor); R(5, 16 + step, 3, 3, Gold);
            R(23, 10 - step, 5, 10, Outline); R(24, 11 - step, 3, 8, armor); R(24, 16 - step, 3, 3, Gold);
            R(9, 19, 14, 11, Outline);
            R(10, 20, 12, 9, actor == "hero" ? C("d0dfe6") : armor);
            R(11, 27, 10, 2, actor == "hero" ? Color.white : trim);
            if (direction != 1)
            {
                int offset = direction == 2 ? 2 : direction == 3 ? -2 : 0;
                R(11 + offset, 22, 10, 4, Outline);
                Color32 eye = actor == "hero" ? C("66ffe3") : actor == "guardian" ? C("ff3877") : C("ffcf52");
                R(12 + offset, 23, 3, 2, eye); R(17 + offset, 23, 3, 2, eye);
            }
            if (actor == "hero")
            {
                R(14, 29, 4, 3, C("e63956")); R(15, 30, 2, 2, C("ff758f"));
                R(14, 13, 4, 4, BrightGold);
            }
            if (actor == "skeleton")
            {
                R(11, 13, 10, 1, Outline); R(11, 15, 10, 1, Outline); R(15, 12, 2, 6, Outline);
                R(14, 20, 4, 2, Outline);
            }
            if (actor == "orc")
            {
                R(11, 21, 2, 3, Color.white); R(19, 21, 2, 3, Color.white);
                R(6, 26, 4, 4, LightStone); R(22, 26, 4, 4, LightStone);
            }
            if (actor == "guardian")
            {
                R(5, 25, 5, 7, Gold); R(22, 25, 5, 7, Gold);
                R(12, 29, 8, 3, Gold); R(15, 30, 2, 2, C("ff3877"));
                R(12, 13, 8, 5, C("ff52a8")); R(14, 14, 4, 3, Color.white);
            }
            if (actor == "archer")
            {
                R(9, 26, 14, 4, C("6e263e"));
                R(26, 7, 2, 18, Gold); R(28, 10, 1, 12, Color.white);
            }
            if (actor == "merchant")
            {
                R(7, 26, 18, 4, Gold); R(10, 29, 12, 3, BrightGold); R(15, 27, 2, 2, C("38e6ff"));
            }
            return Finish(key);
        }
    }
}
