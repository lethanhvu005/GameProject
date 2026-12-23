using UnityEngine;
namespace DungeonEscape
{
    // Chạy trước PlayerMovement để trạng thái Dash được cập nhật kịp thời.
    [DefaultExecutionOrder(-20)]
    /// <summary>
    /// Dash di chuyển Player nhanh trong thời lượng ngắn và cấp i-frame.
    /// PlayerMovement dùng Direction/Speed của component này khi IsDashing true.
    /// </summary>
    public sealed class PlayerDash : MonoBehaviour
    {
        // duration: thời gian Player được lao nhanh; cooldown: thời gian chờ giữa hai lần Dash.
        // speed: vận tốc Dash, lớn hơn tốc độ đi bộ thông thường.
        [SerializeField] float duration = .2f, cooldown = 2, speed = 16;

        // endTime là thời điểm Dash hiện tại kết thúc.
        // nextDash là thời điểm sớm nhất Player được Dash lần tiếp theo.
        // trailTime điều khiển tần suất tạo vệt bóng phía sau Player.
        // empowerUntil là thời điểm hết hiệu lực phát bắn cường hóa sau Dash.
        float endTime, nextDash, trailTime, empowerUntil;
        ActorVisual visual;

        // Player đang Dash khi thời gian hiện tại vẫn nhỏ hơn endTime.
        public bool IsDashing => Time.time < endTime;

        // Sau khi Dash, Player có một khoảng ngắn để phát bắn cường hóa.
        public bool EmpoweredShot => Time.time < empowerUntil;

        // Giá trị từ 0 đến 1 dùng cho thanh cooldown trên HUD.
        // 1 nghĩa là Dash sẵn sàng, 0 nghĩa là vừa sử dụng xong.
        public float Ready => Mathf.Clamp01(1 - (nextDash - Time.time) / cooldown);

        // Hướng lao được lấy từ hướng di chuyển cuối cùng của Player.
        public Vector2 Direction { get; private set; }

        // PlayerMovement đọc property này để thay tốc độ đi bộ bằng tốc độ Dash.
        public float Speed => speed;

        void Awake()
        {
            // Cache ActorVisual để tạo hiệu ứng ghost mà không tìm component mỗi frame.
            visual = GetComponent<ActorVisual>();
        }
        void Update()
        {
            // Không nhận input khi đang Pause, Game Over hoặc Victory.
            if (!GameManager.Instance.IsPlaying) return;

            // Space là phím kích hoạt Dash; TryDash tự kiểm tra cooldown.
            if (Input.GetKeyDown(KeyCode.Space)) TryDash();
        }
        void LateUpdate()
        {
            // Vệt hiệu ứng chỉ được tạo khi game đang chạy và Player đang trong Dash.
            if (!GameManager.Instance.IsPlaying) return;
            if (IsDashing && Time.time > trailTime)
            {
                // Tạo burst particle và ghost sprite theo chu kỳ ngắn để thể hiện tốc độ lao.
                trailTime = Time.time + .028f;
                EffectPool.Burst(transform.position, new Color(.25f, .92f, 1), 3);
                if (visual && visual.Body)
                {
                    var sr = visual.Body.GetComponent<SpriteRenderer>();
                    EffectPool.Ghost(sr.sprite, visual.Body.position, visual.Body.lossyScale, new Color(.25f, .95f, 1f, .58f), .22f, sr.flipX);
                }
            }
        }
        // PlayerShooting gọi hàm này ngay sau khi sử dụng phát bắn cường hóa.
        public void ConsumeEmpower() { empowerUntil = 0; }

        public bool TryDash()
        {
            // Nếu cooldown chưa kết thúc thì không cho Dash và không tạo hiệu ứng.
            if (Time.time < nextDash) return false;

            // Lấy hướng cuối cùng từ PlayerMovement.
            // Nhờ LastDirection, Player vẫn Dash được sau khi vừa dừng di chuyển.
            Direction = GetComponent<PlayerMovement>().LastDirection;

            // Đặt thời điểm kết thúc Dash và thời điểm được phép Dash lại.
            endTime = Time.time + duration; nextDash = Time.time + cooldown;

            // Dash mở một cửa sổ ngắn cho phát bắn cường hóa.
            empowerUntil = Time.time + 1.35f;

            // Các hiệu ứng này chỉ tạo feedback hình ảnh/âm thanh, không quyết định logic di chuyển.
            EffectPool.Shockwave(transform.position, new Color(.3f, .95f, 1f, .85f), 2.4f, .26f);
            EffectPool.Burst(transform.position, new Color(.35f, .95f, 1f), 12);
            AudioManager.Instance.Play("dash"); return true;
        }
    }
}
