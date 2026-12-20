using UnityEngine;

namespace DungeonEscape
{
    // A five-column bitmap alphabet for the two lines of the title.
    internal static class GateLogo
    {
        const string Letters = "DUNGEOSCAP";
        static readonly int[,] Rows =
        {
            {30,17,17,17,17,17,30}, {17,17,17,17,17,17,14},
            {17,25,25,21,19,19,17}, {15,16,16,23,17,17,15},
            {31,16,16,30,16,16,31}, {14,17,17,17,17,17,14},
            {15,16,16,14,1,1,30}, {15,16,16,16,16,16,15},
            {14,17,17,31,17,17,17}, {30,17,17,30,16,16,16}
        };
        public static Texture2D Create()
        {
            var texture = new Texture2D(82, 36, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixels32(new Color32[82 * 36]);
            Write(texture, "DUNGEON", 0, new Color32(166, 215, 245, 255), Color.white);
            Write(texture, "ESCAPE", 18, new Color32(244, 121, 42, 255), new Color32(255, 234, 139, 255));
            texture.Apply(false, true);
            return texture;
        }
        static void Write(Texture2D texture, string word, int top, Color bottom, Color highlight)
        {
            for (int layer = 1; layer >= 0; layer--)
            for (int i = 0; i < word.Length; i++)
            for (int row = 0; row < 7; row++)
            for (int col = 0; col < 5; col++)
            {
                if ((Rows[Letters.IndexOf(word[i]), row] & (16 >> col)) == 0) continue;
                Color color = layer == 1 ? bottom * new Color(.42f, .36f, .55f) : Color.Lerp(highlight, bottom, row / 6f);
                for (int j = 0; j < 4; j++)
                    texture.SetPixel(12 * i + 2 * col + j % 2, 35 - top - row * 2 - j / 2 - layer * 2, color);
            }
        }
    }
}
