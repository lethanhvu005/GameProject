using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Điều khiển di chuyển top-down của Player. Input đọc ở Update,
    /// vận tốc Rigidbody2D áp dụng ở FixedUpdate để không phụ thuộc FPS render.
    /// </summary>
    [DefaultExecutionOrder(-30)]
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        // Tốc độ world/giây; Shop có thể tăng giá trị này.
        [SerializeField] float speed = 5;
        public float Speed { get => speed; set => speed = value; }
        public Vector2 Direction { get; private set; }
        public Vector2 LastDirection { get; private set; } = Vector2.down;
        Rigidbody2D body; PlayerDash dash;
        void Awake()
        {
            // Cache component một lần, tránh GetComponent lặp trong vòng lặp gameplay.
            body = GetComponent<Rigidbody2D>(); dash = GetComponent<PlayerDash>();
        }
        void Update()
        {
            // Normalize để đi chéo không nhanh hơn đi thẳng. Khi không Playing thì khóa input.
            if (GameManager.Instance.IsPlaying)
            {
                float horizontal = Input.GetAxisRaw("Horizontal");
                float vertical = Input.GetAxisRaw("Vertical");

                Direction = new Vector2(horizontal, vertical).normalized;
            }
            else
            {
                Direction = Vector2.zero;
            }
            // Lưu hướng cuối để Dash vẫn biết hướng lao khi Player vừa dừng.
            if (Direction.sqrMagnitude > .01f) LastDirection = Direction;
        }
        void FixedUpdate()
        {
            // Dash dùng vận tốc riêng; bình thường dùng speed. FixedUpdate giúp va chạm ổn định.
            if (!GameManager.Instance.IsPlaying)
            {
                body.linearVelocity = Vector2.zero;
                return;
            }

            if (dash.IsDashing)
            {
                body.linearVelocity = dash.Direction * dash.Speed;
            }
            else
            {
                body.linearVelocity = Direction * speed;
            }
        }
    }
}
