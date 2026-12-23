using UnityEngine;
namespace DungeonEscape
{
    [DefaultExecutionOrder(-20)]
    /// <summary>
    /// Dash di chuyển Player nhanh trong thời lượng ngắn và cấp i-frame.
    /// PlayerMovement dùng Direction/Speed của component này khi IsDashing true.
    /// </summary>
    public sealed class PlayerDash : MonoBehaviour
    {
        [SerializeField] float duration = .2f, cooldown = 2, speed = 16;
        float endTime, nextDash, trailTime, empowerUntil;
        ActorVisual visual;
        public bool IsDashing => Time.time < endTime;
        public bool EmpoweredShot => Time.time < empowerUntil;
        public float Ready => Mathf.Clamp01(1 - (nextDash - Time.time) / cooldown);
        public Vector2 Direction { get; private set; }
        public float Speed => speed;
        void Awake() { visual = GetComponent<ActorVisual>(); }
        void Update()
        {
            if (!GameManager.Instance.IsPlaying) return;
            if (Input.GetKeyDown(KeyCode.Space)) TryDash();
        }
        void LateUpdate()
        {
            if (!GameManager.Instance.IsPlaying) return;
            if (IsDashing && Time.time > trailTime)
            {
                trailTime = Time.time + .028f;
                EffectPool.Burst(transform.position, new Color(.25f, .92f, 1), 3);
                if (visual && visual.Body)
                {
                    var sr = visual.Body.GetComponent<SpriteRenderer>();
                    EffectPool.Ghost(sr.sprite, visual.Body.position, visual.Body.lossyScale, new Color(.25f, .95f, 1f, .58f), .22f, sr.flipX);
                }
            }
        }
        public void ConsumeEmpower() { empowerUntil = 0; }
        public bool TryDash()
        {
            // Dash lấy hướng di chuyển gần nhất, có thời lượng ngắn và cooldown.
            // LastDirection cho phép Dash hoạt động ngay cả khi Player vừa dừng.
            if (Time.time < nextDash) return false;
            Direction = GetComponent<PlayerMovement>().LastDirection;
            endTime = Time.time + duration; nextDash = Time.time + cooldown;
            empowerUntil = Time.time + 1.35f;
            EffectPool.Shockwave(transform.position, new Color(.3f, .95f, 1f, .85f), 2.4f, .26f);
            EffectPool.Burst(transform.position, new Color(.35f, .95f, 1f), 12);
            AudioManager.Instance.Play("dash"); return true;
        }
    }
}
