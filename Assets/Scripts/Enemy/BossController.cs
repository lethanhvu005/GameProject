using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Dungeon Guardian có charge, vòng projectile và summon Skeleton.
    /// HP <= 50% chuyển Phase II: nhanh hơn và cooldown ngắn hơn.
    /// </summary>
    public sealed class BossController : MonoBehaviour
    {
        public float RingCooldown = 4, SummonCooldown = 8, ChargeCooldown = 6, ChargeSpeed = 11;
        public bool PhaseTwo => health.Current <= health.MaxHealth / 2;
        public bool Charging => Time.time < chargeEnd;
        public bool Telegraphing => chargeAt > 0 && Time.time < chargeAt;
        public Vector2 ChargeDirection { get; private set; }
        EnemyHealth health; ActorVisual visual; float nextRing, nextSummon, nextCharge, chargeAt, chargeEnd, nextGhost;
        bool enraged;
        void Awake() { health = GetComponent<EnemyHealth>(); visual = GetComponent<ActorVisual>(); }
        void Start() { nextRing = Time.time + 3; nextSummon = Time.time + 8; nextCharge = Time.time + 5; }
        void Update()
        {
            var game = GameManager.Instance;
            if (!game.IsPlaying || health.Dead) return;
            if (PhaseTwo && !enraged)
            {
                enraged = true;
                EffectPool.Shockwave(transform.position, new Color(1f, .25f, .65f, .95f), 6.5f, .45f);
                EffectPool.Burst(transform.position, new Color(1f, .35f, .75f), 32);
                UIManager.Instance.Notify("HỘ VỆ NỔI GIẬN • GIAI ĐOẠN II");
                CameraFollow.Shake(.4f);
            }
            float multiplier = PhaseTwo ? .65f : 1;
            // Boss luân phiên vòng đạn, triệu hồi Skeleton và charge; Phase II rút ngắn cooldown.
            if (Time.time >= nextRing)
            {
                nextRing = Time.time + RingCooldown * multiplier;
                EffectPool.Shockwave(transform.position, new Color(.95f, .3f, .85f, .85f), 4.5f, .32f);
                for (int i = 0; i < 12; i++)
                {
                    float a = i * Mathf.PI / 6 + Time.time * .3f;
                    Vector2 d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    Bullet.Spawn((Vector2)transform.position + d * 1.1f, d, PhaseTwo ? 7 : 5, 20, true);
                }
                visual.Attack(); AudioManager.Instance.Play("boss"); CameraFollow.Shake(.16f);
            }
            if (Time.time >= nextSummon)
            {
                nextSummon = Time.time + SummonCooldown * multiplier;
                EffectPool.Shockwave(transform.position, new Color(.85f, .25f, 1f, .9f), 5.2f, .38f);
                // Limit live adds to avoid an unbounded summon backlog.
                if (game.Rooms.EnemiesRemaining < 10)
                    for (int i = 0; i < (PhaseTwo ? 5 : 3); i++)
                    {
                        Vector2 sp = game.Rooms.SafeSpawnNear(transform.position, i);
                        EffectPool.Shockwave(sp, new Color(.9f, .3f, 1f, .85f), 2.2f, .3f);
                        game.Rooms.Spawner.Spawn(EnemyKind.Skeleton, sp);
                    }
                EffectPool.Burst(transform.position, Color.magenta, 25);
                UIManager.Instance.Notify("HỘ VỆ TRIỆU HỒI ĐỘI QUÂN HÀI CỐT!");
            }
            if (Time.time >= nextCharge)
            {
                nextCharge = Time.time + ChargeCooldown * multiplier; chargeAt = Time.time + .85f;
                ChargeDirection = (game.Player.transform.position - transform.position).normalized;
                EffectPool.Shockwave(transform.position, new Color(1f, .2f, .3f, .85f), 3.6f, .3f);
                UIManager.Instance.Notify("HỘ VỆ LAO TỚI — NHẤN [SPACE] ĐỂ NÉ!");
            }
            if (chargeAt > 0 && Time.time >= chargeAt)
            {
                chargeAt = 0; chargeEnd = Time.time + .7f;
                EffectPool.Shockwave(transform.position, new Color(1f, .3f, .35f, .9f), 4f, .25f);
                visual.Attack(); CameraFollow.Shake(.25f);
            }
            if (Telegraphing)
            {
                for (int i = 1; i <= 4; i++)
                    EffectPool.Burst((Vector2)transform.position + ChargeDirection * (i * 1.6f), new Color(1f, .2f, .3f, .85f), 1);
            }
        }
        void LateUpdate()
        {
            if (!GameManager.Instance.IsPlaying) return;
            if (Charging && Time.time >= nextGhost && visual && visual.Body)
            {
                nextGhost = Time.time + .04f;
                var sr = visual.Body.GetComponent<SpriteRenderer>();
                EffectPool.Ghost(sr.sprite, visual.Body.position, visual.Body.lossyScale, new Color(1f, .2f, .55f, .55f), .24f, sr.flipX);
            }
        }
        void OnCollisionStay2D(Collision2D collision)
        {
            if (Charging) collision.collider.GetComponent<PlayerHealth>()?.Damage(30);
        }
    }
}
