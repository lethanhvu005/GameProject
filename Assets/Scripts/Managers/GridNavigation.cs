using System.Collections.Generic;
using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Lưới 29x17 phủ căn phòng. Ô có Wall/Destructible sẽ bị đánh dấu blocked.
    /// BFS lưu parent của từng ô để dựng lại đường đi ngắn nhất.
    /// </summary>
    public sealed class GridNavigation
    {
        const int Width = 29, Height = 17;
        readonly bool[] blocked = new bool[Width * Height];
        readonly int[] parent = new int[Width * Height];
        readonly Queue<int> frontier = new Queue<int>();
        readonly List<Vector2> reverse = new List<Vector2>();
        public void Rebuild()
        {
            // Đồng bộ transform trước OverlapBox để nhận đúng vật cản vừa tạo/phá.
            Physics2D.SyncTransforms();
            for (int i = 0; i < blocked.Length; i++) blocked[i] = Physics2D.OverlapBox(Position(i), new Vector2(.92f, .92f), 0, LayerMask.GetMask("Wall", "Destructible"));
        }
        int Cell(Vector2 p) => Mathf.Clamp(Mathf.RoundToInt(p.x) + 14, 0, Width - 1) + Mathf.Clamp(Mathf.RoundToInt(p.y) + 8, 0, Height - 1) * Width;
        Vector2 Position(int i) => new Vector2(i % Width - 14, i / Width - 8);
        public void FindPath(Vector2 start, Vector2 goal, List<Vector2> result)
        {
            // BFS duyệt các ô ngang/dọc và lưu parent để dựng đường ngắn nhất quanh vật cản.
            result.Clear(); frontier.Clear(); reverse.Clear();
            for (int i = 0; i < parent.Length; i++) parent[i] = -1;
            int source = Cell(start), target = Cell(goal);
            parent[source] = source; frontier.Enqueue(source);
            // A uniform-cost grid uses BFS to find a shortest route around pillars.
            while (frontier.Count > 0 && parent[target] < 0)
            {
                int current = frontier.Dequeue(), x = current % Width, y = current / Width;
                if (x > 0) Visit(current - 1, current);
                if (x < Width - 1) Visit(current + 1, current);
                if (y > 0) Visit(current - Width, current);
                if (y < Height - 1) Visit(current + Width, current);
            }
            if (parent[target] < 0) return;
            int cursor = target;
            while (cursor != source) { reverse.Add(Position(cursor)); cursor = parent[cursor]; }
            for (int i = reverse.Count - 1; i >= 0; i--) result.Add(reverse[i]);
        }
        void Visit(int cell, int from)
        { if (!blocked[cell] && parent[cell] < 0) { parent[cell] = from; frontier.Enqueue(cell); } }
    }
}
