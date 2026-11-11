using UnityEngine;
namespace DungeonEscape
{
    public sealed class PlayerDash : MonoBehaviour
    {
        [SerializeField] float duration = .2f, cooldown = 2, speed = 16;
        float endTime, nextDash, trailTime, empowerUntil;
        public bool IsDashing => Time.time < endTime;
        public bool EmpoweredShot => Time.time < empowerUntil;
        public float Ready => Mathf.Clamp01(1 - (nextDash - Time.time) / cooldown);
        public Vector2 Direction { get; private set; }
        public float Speed => speed;
        void Update()
        {
            if (!GameManager.Instance.IsPlaying) return;
            if (Input.GetKeyDown(KeyCode.Space)) TryDash();
            if (IsDashing && Time.time > trailTime)
            {
                trailTime = Time.time + .03f;
                EffectPool.Burst(transform.position, new Color(.25f, .92f, 1), 4);
            }
        }
        public void ConsumeEmpower() { empowerUntil = 0; }
        public bool TryDash()
        {
            if (Time.time < nextDash) return false;
            Direction = GetComponent<PlayerMovement>().LastDirection;
            endTime = Time.time + duration; nextDash = Time.time + cooldown;
            empowerUntil = Time.time + 1.35f;
            EffectPool.Burst(transform.position, new Color(.35f, .95f, 1f), 10);
            AudioManager.Instance.Play("dash"); return true;
        }
    }
}
