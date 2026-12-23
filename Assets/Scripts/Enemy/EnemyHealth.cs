using UnityEngine;
namespace DungeonEscape
{
    public enum EnemyKind { Skeleton, Bat, Orc, Archer, Guardian }
    /// <summary>
    /// HP, điểm thưởng và coin drop của một enemy. Khi chết, báo RoomManager
    /// để kiểm tra điều kiện mở cửa phòng.
    /// </summary>
    public class EnemyHealth : MonoBehaviour
    {
        public EnemyKind Kind;
        public int MaxHealth = 50, ScoreValue = 100, MinCoins = 1, MaxCoins = 3;
        public int Current { get; private set; }
        public bool IsElite { get; private set; }
        public bool Dead => Current <= 0;
        void Awake() { Current = MaxHealth; }
        public void PromoteElite()
        {
            if (IsElite || Kind == EnemyKind.Guardian) return;
            IsElite = true;
            MaxHealth = Mathf.RoundToInt(MaxHealth * 1.6f);
            Current = MaxHealth;
            ScoreValue = Mathf.RoundToInt(ScoreValue * 2f);
            MinCoins += 2; MaxCoins += 4;
            transform.localScale *= 1.18f;
            GetComponent<ActorVisual>()?.SetEliteTint(new Color(1f, .86f, .42f));
            var ai = GetComponent<EnemyAI>();
            if (ai) ai.Speed *= 1.15f;
        }
        public void Damage(int amount, bool critical = false)
        {
            if (Dead) return;
            // Clamp HP để damage lớn không tạo giá trị âm và không xử lý chết hai lần.
            Current = Mathf.Max(0, Current - amount);
            GetComponent<ActorVisual>().Flash(); AudioManager.Instance.Play("hit");
            if (UIManager.Instance)
            {
                Color popColor = critical ? new Color(1f, .85f, .25f) : Color.white;
                UIManager.Instance.Popup((Vector2)transform.position + Vector2.up * .6f, (critical ? "CHÍ MẠNG " : "-") + amount, popColor, critical ? 18 : 15);
            }
            if (Dead)
            {
                GetComponent<EnemyAI>().SetDead();
                GetComponent<Collider2D>().enabled = false;
                GameManager game = GameManager.Instance;
                game.Score.Kill(ScoreValue);
                if (game.Score.Combo >= 3 && game.Player)
                {
                    game.Player.Heal(2); // Bloodlust combo sustain
                    EffectPool.Shockwave(game.Player.transform.position, new Color(.3f, 1f, .55f, .75f), 1.8f, .24f);
                }
                int coins = Random.Range(MinCoins, MaxCoins + 1);
                if (Kind == EnemyKind.Guardian) game.Score.AddCoins(coins);
                else Pickup.Create(PickupType.Coin, transform.position, coins);
                if (Random.value < (IsElite ? .65f : .28f)) Pickup.Create(PickupType.Health, (Vector2)transform.position + Vector2.right * .45f);
                if (Random.value < .65f || Kind == EnemyKind.Orc || IsElite) Pickup.Create(PickupType.Ammo, (Vector2)transform.position + Vector2.left * .4f);
                Color deathCol = IsElite ? new Color(1f, .78f, .22f) : new Color(.9f, .22f, .42f);
                EffectPool.Shockwave(transform.position, deathCol, IsElite ? 3.2f : 2.1f, .28f);
                EffectPool.Decal(transform.position, "blood", new Color(.65f, .12f, .28f, .7f), IsElite ? 1.35f : 1f, 8f);
                EffectPool.Burst(transform.position, deathCol, IsElite ? 26 : 16);
                if (IsElite || Kind == EnemyKind.Guardian) CameraFollow.Shake(Kind == EnemyKind.Guardian ? .45f : .18f);
                GetComponent<ActorVisual>().Die(); AudioManager.Instance.Play("death");
                game.Rooms.EnemyDied(this); Destroy(gameObject, .5f);
            }
        }
    }
}
