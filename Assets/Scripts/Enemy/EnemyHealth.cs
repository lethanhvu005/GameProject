using UnityEngine;
namespace DungeonEscape
{
    public enum EnemyKind { Skeleton, Bat, Orc, Archer, Guardian }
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
            Current = Mathf.Max(0, Current - amount);
            GetComponent<ActorVisual>().Flash(); AudioManager.Instance.Play("hit");
            if (UIManager.Instance)
            {
                Color popColor = critical ? new Color(1f, .85f, .25f) : Color.white;
                UIManager.Instance.Popup((Vector2)transform.position + Vector2.up * .6f, (critical ? "CRIT " : "-") + amount, popColor, critical ? 19 : 15);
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
                }
                int coins = Random.Range(MinCoins, MaxCoins + 1);
                if (Kind == EnemyKind.Guardian) game.Score.AddCoins(coins);
                else Pickup.Create(PickupType.Coin, transform.position, coins);
                if (Random.value < (IsElite ? .65f : .28f)) Pickup.Create(PickupType.Health, (Vector2)transform.position + Vector2.right * .45f);
                if (Random.value < .65f || Kind == EnemyKind.Orc || IsElite) Pickup.Create(PickupType.Ammo, (Vector2)transform.position + Vector2.left * .4f);
                EffectPool.Burst(transform.position, IsElite ? new Color(1f, .75f, .2f) : new Color(.85f, .22f, .42f), IsElite ? 24 : 16);
                GetComponent<ActorVisual>().Die(); AudioManager.Instance.Play("death");
                game.Rooms.EnemyDied(this); Destroy(gameObject, .5f);
            }
        }
    }
}
