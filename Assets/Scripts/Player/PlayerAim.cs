using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Chuyển con trỏ chuột thành hướng ngắm trong world space.
    /// Gun pivot, muzzle flash và hướng projectile đều dùng chung Direction.
    /// </summary>
    // Movement and dash update first. Shooting reads this frame's pose in Update.
    [DefaultExecutionOrder(-10)]
    public sealed class PlayerAim : MonoBehaviour
    {
        public Transform Gun;
        public Vector2 Direction { get; private set; } = Vector2.down;
        public Vector2 Muzzle => (Vector2)Gun.position + Direction * barrelLength;
        Camera view;
        PlayerMovement movement;
        PlayerDash dash;
        SpriteRenderer weapon, muzzleFlash;
        float recoil, flashTimer, aimUntil, barrelLength = .55f;
        Vector2 lastPointer;
        bool inverted;
        void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            dash = GetComponent<PlayerDash>();
            weapon = Gun.GetComponent<SpriteRenderer>();
        }
        void Start()
        {
            view = Camera.main;
            lastPointer = Input.mousePosition;
            var flashGo = new GameObject("Muzzle flash");
            flashGo.transform.SetParent(Gun, false);
            flashGo.transform.localPosition = Vector3.right * barrelLength;
            flashGo.transform.localScale = Vector3.one * 1.4f;
            muzzleFlash = flashGo.AddComponent<SpriteRenderer>();
            muzzleFlash.sprite = RuntimeSprite.Load("glow");
            muzzleFlash.sortingOrder = 25;
            muzzleFlash.color = new Color(1, .85f, .35f, 0);
        }
        public void SortWeapon(bool behind, int bodyOrder)
        {
            weapon.sortingOrder = bodyOrder + (behind ? -1 : 5);
        }
        public void Kick(bool empowered = false)
        {
            recoil = empowered ? .13f : .08f;
            flashTimer = Time.time + .065f;
            if (muzzleFlash)
            {
                muzzleFlash.color = empowered ? new Color(1f, .92f, .35f, .95f) : new Color(.45f, .95f, 1f, .85f);
                muzzleFlash.transform.localScale = Vector3.one * (empowered ? 2.1f : 1.4f);
            }
        }
        void Update()
        {
            // Lấy vị trí chuột.
            Vector2 pointer = Input.mousePosition;
            bool moved = (pointer - lastPointer).sqrMagnitude >= 1f;
            lastPointer = pointer;
            if (!GameManager.Instance.IsPlaying || (UIManager.Instance && UIManager.Instance.BlocksShooting))
            {
                aimUntil = 0;
                return;
            }
            if (!view) view = Camera.main;
            Vector2 travel = dash.IsDashing ? dash.Direction : movement.Direction;
            bool firing = Input.GetMouseButton(0);
            if (moved || firing) aimUntil = Time.time + .18f;
            bool aiming = firing || (!dash.IsDashing && Time.time < aimUntil);
            if (aiming && view)
            {
                // Đổi vị trí chuột từ screen space sang world space để xác định hướng ngắm.
                // Đổi vị trí chuột sang vị trí trong game.
                Vector2 delta = view.ScreenToWorldPoint(pointer) - transform.position;
                // Tạo hướng từ Player đến chuột.
                if (delta.sqrMagnitude > .0025f) Direction = delta.normalized;
            }
            else if (travel.sqrMagnitude > .01f) Direction = travel.normalized;

            // Pivot súng nằm trên đường đạn; recoil chỉ đẩy pivot lùi nhẹ để tạo cảm giác bắn.
            // Giữ muzzle và projectile nằm trên cùng một tia ngắm.
            // Xoay súng theo hướng chuột.
            recoil = Mathf.MoveTowards(recoil, 0, Time.deltaTime * 1.2f);
            Gun.localPosition = Direction * (.34f - recoil);
            Gun.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(Direction.y, Direction.x) * Mathf.Rad2Deg);
            if (Mathf.Abs(Direction.x) > .08f) inverted = Direction.x < 0;
            Gun.localScale = new Vector3(1, inverted ? -1 : 1, 1);
            if (weapon.sprite) barrelLength = weapon.sprite.bounds.max.x;
            muzzleFlash.transform.localPosition = Vector3.right * barrelLength;
            if (Time.time >= flashTimer)
            {
                var c = muzzleFlash.color;
                c.a = Mathf.MoveTowards(c.a, 0, Time.deltaTime * 18f);
                muzzleFlash.color = c;
            }
        }
    }
}
