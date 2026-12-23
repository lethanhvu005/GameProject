using UnityEngine;
namespace DungeonEscape
{
    public enum PickupType { Coin, Health, Ammo }
    /// <summary>
    /// Pickup dùng trigger collider. Coin tăng tài sản, Health hồi HP có giới hạn,
    /// Ammo tăng reserve ammo; item tự hủy sau khi nhận.
    /// </summary>
    public class Pickup : MonoBehaviour
    {
        public PickupType Type; public int Amount = 1;
        Vector3 origin; float born; bool collected;
        public static void Create(PickupType type, Vector2 position, int amount = 1)
        {
            var go = Instantiate(Resources.Load<GameObject>("Prefabs/" + type), position, Quaternion.identity, GameManager.Instance.Rooms.Root);
            go.GetComponent<Pickup>().Amount = amount;
        }
        void Start()
        {
            origin = transform.position; born = Time.time;
            var renderer = GetComponent<SpriteRenderer>();
            string key = Type == PickupType.Coin ? "coin" : Type == PickupType.Health ? "health" : "ammo";
            renderer.sprite = DungeonAtlas.Get(key, key);
        }
        void Update()
        {
            var g = GameManager.Instance;
            if (g && g.IsPlaying && g.Player && (Type != PickupType.Health || g.Player.Current < g.Player.Maximum))
            {
                Vector3 target = g.Player.transform.position;
                float dist = Vector2.Distance(origin, target);
                if (dist < 2.6f)
                {
                    origin = Vector3.MoveTowards(origin, target, (8.5f - dist * 2f) * Time.deltaTime);
                }
            }
            float bob = UIManager.Instance && UIManager.Instance.ReducedMotion ? 0 : Mathf.Sin((Time.time - born) * 4) * .08f;
            transform.position = origin + Vector3.up * bob;
        }
        void OnTriggerEnter2D(Collider2D other) { Collect(other.GetComponent<PlayerHealth>()); }
        void OnTriggerStay2D(Collider2D other) { Collect(other.GetComponent<PlayerHealth>()); }
        public void Collect(PlayerHealth player)
        {
            // Trigger pickup cộng coin, hồi máu hoặc tăng reserve ammo khi Player đi qua.
            if (!player || collected || !GameManager.Instance.IsPlaying) return;
            if (Type == PickupType.Health && player.Current == player.Maximum) return;
            collected = true;
            if (Type == PickupType.Coin)
            {
                GameManager.Instance.Score.AddCoins(Amount);
                UIManager.Instance?.Popup((Vector2)transform.position + Vector2.up * .4f, "+" + Amount + " Vàng", new Color(1f, .84f, .32f), 14);
            }
            else if (Type == PickupType.Health)
            {
                int healed = Mathf.Min(25, player.Maximum - player.Current);
                player.Heal(healed);
                UIManager.Instance?.Popup((Vector2)transform.position + Vector2.up * .4f, "+" + healed + " Máu", new Color(.35f, 1f, .55f), 15);
            }
            else
            {
                player.GetComponent<WeaponManager>().AddAmmo(30);
                UIManager.Instance?.Popup((Vector2)transform.position + Vector2.up * .4f, "+30 Đạn", new Color(.4f, .92f, 1f), 14);
            }
            AudioManager.Instance.Play(Type == PickupType.Coin ? "coin" : "pickup");
            Color fxCol = Type == PickupType.Health ? new Color(.35f, 1f, .55f) : (Type == PickupType.Coin ? new Color(1f, .86f, .3f) : new Color(.4f, .92f, 1f));
            EffectPool.Shockwave(transform.position, fxCol, 1.5f, .2f);
            EffectPool.Burst(transform.position, fxCol, 9);
            Destroy(gameObject);
        }
    }
}
