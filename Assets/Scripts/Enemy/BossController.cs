using UnityEngine;
namespace DungeonEscape
{
    public sealed class BossController : MonoBehaviour
    {
        public float RingCooldown = 4, SummonCooldown = 8, ChargeCooldown = 6, ChargeSpeed = 11;
        public bool PhaseTwo => health.Current <= health.MaxHealth / 2;
        public bool Charging => Time.time < chargeEnd;
        public bool Telegraphing => chargeAt > 0 && Time.time < chargeAt;
        public Vector2 ChargeDirection { get; private set; }
        EnemyHealth health; float nextRing, nextSummon, nextCharge, chargeAt, chargeEnd;
        bool enraged;
        void Awake() { health = GetComponent<EnemyHealth>(); }
        void Start() { nextRing = Time.time + 3; nextSummon = Time.time + 8; nextCharge = Time.time + 5; }
        void Update()
        {
            var game = GameManager.Instance;
            if (!game.IsPlaying || health.Dead) return;
            if (PhaseTwo && !enraged) { enraged = true; UIManager.Instance.Notify("GUARDIAN ENRAGED • PHASE II"); CameraFollow.Shake(.4f); }
            float multiplier = PhaseTwo ? .65f : 1;
            if (Time.time >= nextRing)
            {
                nextRing = Time.time + RingCooldown * multiplier;
                for (int i = 0; i < 12; i++)
                {
                    float a = i * Mathf.PI / 6 + Time.time * .3f;
                    Vector2 d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    Bullet.Spawn((Vector2)transform.position + d * 1.1f, d, PhaseTwo ? 7 : 5, 20, true);
                }
                GetComponent<ActorVisual>().Attack(); AudioManager.Instance.Play("boss"); CameraFollow.Shake(.16f);
            }
            if (Time.time >= nextSummon)
            {
                nextSummon = Time.time + SummonCooldown * multiplier;
                // Limit live adds to avoid an unbounded summon backlog.
                if (game.Rooms.EnemiesRemaining < 10)
                    for (int i = 0; i < (PhaseTwo ? 5 : 3); i++) game.Rooms.Spawner.Spawn(EnemyKind.Skeleton, game.Rooms.SafeSpawnNear(transform.position, i));
                EffectPool.Burst(transform.position, Color.magenta, 25);
                UIManager.Instance.Notify("THE GUARDIAN SUMMONS THE FALLEN");
            }
            if (Time.time >= nextCharge)
            {
                nextCharge = Time.time + ChargeCooldown * multiplier; chargeAt = Time.time + .85f;
                ChargeDirection = (game.Player.transform.position - transform.position).normalized;
                UIManager.Instance.Notify("GUARDIAN CHARGE — DASH TO EVADE");
            }
            if (chargeAt > 0 && Time.time >= chargeAt)
            { chargeAt = 0; chargeEnd = Time.time + .7f; GetComponent<ActorVisual>().Attack(); CameraFollow.Shake(.25f); }
            if (Telegraphing) EffectPool.Burst((Vector2)transform.position + ChargeDirection * 1.5f, Color.red, 1);
        }
        void OnCollisionStay2D(Collision2D collision)
        {
            if (Charging) collision.collider.GetComponent<PlayerHealth>()?.Damage(30);
        }
    }
}
