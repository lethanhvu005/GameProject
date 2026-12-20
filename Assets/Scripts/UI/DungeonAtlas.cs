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
        static Texture2D sheet;
        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();
        public static Sprite Get(string key, string fallback)
        {
            if (!Bounds.TryGetValue(key, out Rect r)) return RuntimeSprite.Load(fallback);
            if (Cache.TryGetValue(key, out Sprite existing) && existing) return existing;
            if (!sheet) sheet = Resources.Load<Texture2D>("DungeonCast");
            if (!sheet) return RuntimeSprite.Load(fallback);
            float scale = sheet.width / 1254f;
            Rect crop = new Rect(r.x * scale, sheet.height - r.yMax * scale, r.width * scale, r.height * scale);
            float ppu = Mathf.Max(r.width, r.height);
            if (key == "chest" || key == "chest_open") ppu = 260;
            if (key == "hero" || key == "side" || key == "back") ppu = 300;
            Sprite sprite = Sprite.Create(sheet, crop, new Vector2(.5f, .5f), ppu * scale, 0, SpriteMeshType.FullRect);
            sprite.name = key;
            return Cache[key] = sprite;
        }
    }
}
