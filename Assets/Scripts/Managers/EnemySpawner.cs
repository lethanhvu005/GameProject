using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Chọn prefab theo EnemyKind, đặt vị trí spawn và đăng ký enemy với RoomManager.
    /// Room 4 dùng Random để đội hình thay đổi giữa các run.
    /// </summary>
    public sealed class EnemySpawner : MonoBehaviour
    {
        public EnemyHealth Spawn(EnemyKind kind, Vector2 position, bool elite = false)
        {
            var prefab = Resources.Load<GameObject>("Prefabs/" + kind);
            var enemy = Instantiate(prefab, position, Quaternion.identity, GameManager.Instance.Rooms.Root).GetComponent<EnemyHealth>();
            if (elite) enemy.PromoteElite();
            GameManager.Instance.Rooms.Register(enemy); return enemy;
        }
        public void SpawnRoom(int index)
        {
            // Mỗi phòng có đội hình riêng; phòng 4 sinh quái ngẫu nhiên để tăng độ lặp lại.
            if (index == 0)
            {
                Spawn(EnemyKind.Skeleton, new Vector2(1, 4));
                Spawn(EnemyKind.Skeleton, new Vector2(5, -4));
                Spawn(EnemyKind.Skeleton, new Vector2(9, 2));
            }
            if (index == 1)
            {
                Spawn(EnemyKind.Skeleton, new Vector2(2, 4));
                Spawn(EnemyKind.Skeleton, new Vector2(4, -4), true);
                Spawn(EnemyKind.Bat, new Vector2(8, 3));
                Spawn(EnemyKind.Bat, new Vector2(9, -3));
            }
            if (index == 2)
            {
                Spawn(EnemyKind.Orc, new Vector2(0, 4), true);
                Spawn(EnemyKind.Orc, new Vector2(3, -4));
                Spawn(EnemyKind.Archer, new Vector2(10, 3));
                Spawn(EnemyKind.Archer, new Vector2(10, -3), true);
            }
            if (index == 4)
            {
                for (int i = 0; i < 8; i++)
                    Spawn((EnemyKind)Random.Range(0, 4), new Vector2(2 + i % 4 * 2.4f, i < 4 ? 4.5f : -4.5f), i == 2 || i == 6);
            }
            if (index == 5) Spawn(EnemyKind.Guardian, new Vector2(7, 0));
        }
    }
}
