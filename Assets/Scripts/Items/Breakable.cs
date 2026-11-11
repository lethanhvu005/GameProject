using UnityEngine;
namespace DungeonEscape
{
    public sealed class Breakable : MonoBehaviour
    {
        [SerializeField] int health = 30;
        public void Damage(int value)
        {
            if (health <= 0) return;
            health -= value; EffectPool.Burst(transform.position, new Color(.7f, .4f, .15f), 8);
            if (health > 0) return;
            float roll = Random.value;
            if (roll < .4f) Pickup.Create(PickupType.Coin, transform.position, Random.Range(2, 5));
            else Pickup.Create(roll < .65f ? PickupType.Health : PickupType.Ammo, transform.position);
            GetComponent<Collider2D>().enabled = false; GameManager.Instance.Rooms.Navigation.Rebuild(); Destroy(gameObject);
        }
    }
}
