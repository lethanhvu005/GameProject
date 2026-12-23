using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Thùng có HP riêng; khi bị phá sẽ roll coin, potion hoặc ammo rồi cập nhật navigation.
    /// </summary>
    public sealed class Breakable : MonoBehaviour
    {
        [SerializeField] int health = 30;
        public void Damage(int value)
        {
            // Thùng bị phá có xác suất rơi coin, potion hoặc ammo rồi được xóa khỏi phòng.
            if (health <= 0) return;
            health -= value; EffectPool.Burst(transform.position, new Color(.75f, .45f, .18f), 8);
            if (health > 0) return;
            float roll = Random.value;
            if (roll < .4f) Pickup.Create(PickupType.Coin, transform.position, Random.Range(2, 5));
            else Pickup.Create(roll < .65f ? PickupType.Health : PickupType.Ammo, transform.position);
            EffectPool.Shockwave(transform.position, new Color(.95f, .68f, .28f, .8f), 2.1f, .24f);
            EffectPool.Burst(transform.position, new Color(.85f, .55f, .22f), 16);
            CameraFollow.Shake(.09f);
            GetComponent<Collider2D>().enabled = false; GameManager.Instance.Rooms.Navigation.Rebuild(); Destroy(gameObject);
        }
    }
}
