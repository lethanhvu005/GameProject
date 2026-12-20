using UnityEngine;

namespace DungeonEscape
{
    // Reuse small point-filtered tiles across rooms. All ornaments are visual only.
    internal static class RoomArt
    {
        static readonly Color32[] Accents =
        {
            new Color32(94,210,244,255), new Color32(185,137,255,255),
            new Color32(245,141,86,255), new Color32(64,239,188,255),
            new Color32(102,145,255,255), new Color32(252,80,158,255)
        };
        static readonly Sprite[] Tiles = new Sprite[8];
        public static Color Accent(int room) => Accents[room];
        public static Sprite Tile(int kind)
        {
            if (Tiles[kind]) return Tiles[kind];
            var tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < 32; y++)
            for (int x = 0; x < 32; x++)
            {
                int d = Mathf.Abs(x - 15) + Mathf.Abs(y - 15);
                int noise = ((x * 137 + y * 71 + x * y * 23 + kind * 17) % 13) - 6;
                Color c = Color.clear;
                if (kind < 4)
                {
                    int light = 0;
                    if (x == 0 || y == 0) light = -18;
                    else if (x == 1 || y == 31) light = 10;
                    else if (x == 31 || y == 1) light = -8;
                    else if (kind == 1 && y > 18 && x == 12 + (31 - y) / 2 + y % 3) light = -16;
                    else if (kind == 2 && (d == 9 || d == 6)) light = 9;
                    else if (kind == 3 && x < 10 && y < 8 && noise > 3) light = -12;
                    c = Stone(45 + light + noise / 2);
                }
                else if (kind == 4)
                {
                    int u = (x + (y / 12 % 2) * 10) % 32, v = y % 12;
                    int light = u == 0 || v == 0 ? 17 : v == 11 || u == 1 ? 102 : v < 3 ? 38 : 66;
                    if (y >= 24) light = y == 31 ? 138 : y == 24 ? 29 : 94;
                    c = Stone(light + noise);
                }
                else if (kind == 5)
                {
                    // Woven strip with a double border and repeating diamonds.
                    c = new Color(.38f, .38f, .52f, .37f);
                    if (y == 1 || y == 30 || y == 3 || y == 28 || d == 6 || d == 2)
                        c = new Color(1, 1, 1, .55f);
                }
                else if (kind == 6 && y > Mathf.Abs(x - 15) / 2 && x > 4 && x < 27)
                {
                    c = d == 6 || d == 2 || x == 6 || x == 25 || y == 30 ? Color.white :
                        new Color(.46f, .42f, .57f);
                }
                else if (kind == 7)
                {
                    int arrow = x + Mathf.Abs(y - 15);
                    if (Mathf.Abs(y - 15) <= 9 && ((arrow >= 13 && arrow <= 16) || (arrow >= 22 && arrow <= 25)))
                        c = Color.white;
                }
                tex.SetPixel(x, y, c);
            }
            tex.Apply(false, true);
            return Tiles[kind] = Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(.5f,.5f), 32, 0, SpriteMeshType.FullRect);
        }
        static Color Stone(int value) => new Color32((byte)value, (byte)(value + 6), (byte)(value + 24), 255);
        public static void Decorate(RoomManager room)
        {
            Color accent = Accent(room.Index);
            for (int i = -13; i <= 13; i++)
                Ornament(room, "Woven aisle", i, 0, 1, 2.4f, 5, -25, accent);
            foreach (int x in new[] { -13, -7, 0, 7, 13 })
                Ornament(room, "House banner", x, 8.32f, 1.55f, 2.05f, 6, 5, accent);
        }
        public static SpriteRenderer Ornament(RoomManager room, string label, float x, float y, float w, float h, int tile, int order, Color tint)
        {
            var go = new GameObject(label);
            go.transform.SetParent(room.Root, false);
            go.transform.localPosition = new Vector3(x, y, 0);
            go.transform.localScale = new Vector3(w, h, 1);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Tile(tile);
            sr.sortingOrder = order;
            sr.color = tint;
            return sr;
        }
    }
}
