using System.Collections.Generic;
using UnityEngine;

namespace DungeonEscape
{
    internal static class DungeonAtlas
    {
        // Top-left coordinates in the original transparent 1254 px sheet.
        static readonly Dictionary<string, Rect> Bounds = new Dictionary<string, Rect>
        {
            {"hero", new Rect(48,24,214,280)}, {"side", new Rect(369,29,198,275)},
            {"back", new Rect(680,26,208,278)}, {"merchant", new Rect(976,9,233,301)},
            {"skeleton", new Rect(24,332,256,276)}, {"bat", new Rect(312,378,315,189)},
            {"orc", new Rect(632,348,305,258)}, {"archer", new Rect(975,340,255,268)},
            {"guardian", new Rect(8,628,305,303)}, {"chest", new Rect(348,683,251,224)},
            {"chest_open", new Rect(666,650,236,260)}, {"shrine", new Rect(955,627,288,298)},
            {"pillar", new Rect(48,948,214,294)}, {"crate", new Rect(348,975,244,257)},
            {"barrel", new Rect(664,973,239,265)}, {"torch", new Rect(987,942,223,294)}
        };
        // Alternate views and equipment use 1448 x 1086 sheets. The last number
        // is pixels per world unit, matched to each original front-view height.
        static readonly Dictionary<string, Cut> Extras = new Dictionary<string, Cut>
        {
            {"skeleton_side", new Cut(0, 94,32,232,301,303)},
            {"skeleton_back", new Cut(0, 430,32,226,301,303)},
            {"orc_side", new Cut(0, 762,28,294,305,362)},
            {"orc_back", new Cut(0, 1104,33,320,298,352)},
            {"archer_side", new Cut(0, 59,390,253,295,300)},
            {"archer_back", new Cut(0, 402,390,256,295,300)},
            {"bat_side", new Cut(0, 742,418,281,207,332)},
            {"bat_back", new Cut(0, 1092,431,333,195,324)},
            {"guardian_side", new Cut(0, 42,724,239,336,338)},
            {"guardian_back", new Cut(0, 411,729,270,331,334)},
            {"merchant_side", new Cut(0, 794,731,232,329,329)},
            {"merchant_back", new Cut(0, 1138,732,237,328,329)},

            {"hero_near", new Cut(1, 67,44,242,290,312)},
            {"hero_far", new Cut(1, 428,43,216,291,312)},
            {"skeleton_near", new Cut(1, 778,41,226,294,295)},
            {"skeleton_far", new Cut(1, 1142,43,247,292,295)},
            {"orc_near", new Cut(1, 45,384,300,302,363)},
            {"orc_far", new Cut(1, 415,383,284,303,363)},
            {"archer_near", new Cut(1, 769,385,267,301,305)},
            {"archer_far", new Cut(1, 1121,384,240,302,305)},
            {"guardian_near", new Cut(1, 30,708,298,345,345)},
            {"guardian_far", new Cut(1, 379,709,287,342,345)},
            {"bat_near", new Cut(1, 726,763,324,211,332)},
            {"bat_far", new Cut(1, 1097,756,322,206,332)},

            {"pistol", new Cut(2, 38,99,278,189,365,.26f,.70f)},
            {"smg", new Cut(2, 363,75,343,221,394,.32f,.65f)},
            {"shotgun", new Cut(2, 721,106,357,159,377,.36f,.68f)},
            {"arrow", new Cut(2, 1123,127,296,105,411,.72f,.5f)},
            {"coin", new Cut(2, 69,412,229,232,292)},
            {"health", new Cut(2, 439,384,216,281,322)},
            {"ammo", new Cut(2, 765,388,288,272,333)},
            {"statue", new Cut(2, 1144,330,246,375,375)},
            {"door", new Cut(2, 18,719,327,333,333)},
            {"portal", new Cut(2, 381,719,326,333,333)},
            {"sword", new Cut(2, 759,742,294,302,330)},
            {"bones", new Cut(2, 1125,761,283,272,343)}
        };
        readonly struct Cut
        {
            public readonly int Sheet;
            public readonly Rect Rect;
            public readonly Vector2 Pivot;
            public readonly float Ppu;
            public Cut(int sheet, int x, int y, int width, int height, float ppu, float px = .5f, float py = .5f)
            {
                Sheet = sheet;
                Rect = new Rect(x,y,width,height);
                Pivot = new Vector2(px,py);
                Ppu = ppu;
            }
        }
        static readonly string[] Names = { "DungeonTurns", "DungeonDiagonals", "DungeonGear", "DungeonCast" };
        static readonly Texture2D[] Sheets = new Texture2D[Names.Length];
        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();
        public static Sprite Get(string key, string fallback)
        {
            if (Cache.TryGetValue(key, out Sprite existing) && existing) return existing;
            if (!Extras.TryGetValue(key, out Cut cut))
            {
                if (!Bounds.TryGetValue(key, out Rect r)) return RuntimeSprite.Load(fallback);
                float ppu = Mathf.Max(r.width, r.height);
                if (key == "chest" || key == "chest_open") ppu = 260;
                if (key == "hero" || key == "side" || key == "back") ppu = 300;
                cut = new Cut(3, (int)r.x, (int)r.y, (int)r.width, (int)r.height, ppu);
            }
            int index = cut.Sheet;
            if (!Sheets[index]) Sheets[index] = Resources.Load<Texture2D>(Names[index]);
            var sheet = Sheets[index];
            if (!sheet) return RuntimeSprite.Load(fallback);
            float scale = sheet.width / (index == 3 ? 1254f : 1448f);
            Rect rect = cut.Rect;
            Rect crop = new Rect(rect.x * scale, sheet.height - rect.yMax * scale, rect.width * scale, rect.height * scale);
            Sprite sprite = Sprite.Create(sheet, crop, cut.Pivot, cut.Ppu * scale, 0, SpriteMeshType.FullRect);
            sprite.name = key;
            return Cache[key] = sprite;
        }
    }
}
