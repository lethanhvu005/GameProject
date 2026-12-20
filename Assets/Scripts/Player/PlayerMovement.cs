using UnityEngine;
namespace DungeonEscape
{
    [DefaultExecutionOrder(-30)]
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [SerializeField] float speed = 5;
        public float Speed { get => speed; set => speed = value; }
        public Vector2 Direction { get; private set; }
        public Vector2 LastDirection { get; private set; } = Vector2.down;
        Rigidbody2D body; PlayerDash dash;
        void Awake() { body = GetComponent<Rigidbody2D>(); dash = GetComponent<PlayerDash>(); }
        void Update()
        {
            Direction = GameManager.Instance.IsPlaying ? new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized : Vector2.zero;
            if (Direction.sqrMagnitude > .01f) LastDirection = Direction;
        }
        void FixedUpdate()
        {
            body.linearVelocity = GameManager.Instance.IsPlaying ? (dash.IsDashing ? dash.Direction * dash.Speed : Direction * speed) : Vector2.zero;
        }
    }
}
