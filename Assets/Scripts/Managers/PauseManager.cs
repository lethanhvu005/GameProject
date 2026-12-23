using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Nhận ESC và yêu cầu GameManager đổi Playing/Paused; shop và overlay UI được ưu tiên đóng trước.
    /// </summary>
    public sealed class PauseManager : MonoBehaviour
    {
        void Update()
        {
            // ESC chuyển giữa Playing và Paused; Time.timeScale được GameManager điều khiển.
            if (Input.GetKeyDown(KeyCode.F11)) ToggleFullscreen();
            if (!Input.GetKeyDown(KeyCode.Escape)) return;
            if (UIManager.Instance.CloseOverlay()) return;
            if (GetComponent<ShopManager>().IsOpen) { GetComponent<ShopManager>().Close(); return; }
            var g = GameManager.Instance;
            if (g.State == RunState.Playing || g.State == RunState.Paused) g.Pause(g.State == RunState.Playing);
        }
        public static void ToggleFullscreen()
        {
            #if UNITY_EDITOR
            var gameViewType = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView");
            var window = gameViewType != null ? UnityEditor.EditorWindow.GetWindow(gameViewType) : UnityEditor.EditorWindow.focusedWindow;
            if (window != null)
            {
                window.maximized = !window.maximized;
                UIManager.Instance?.Notify(window.maximized ? "ĐÃ BẬT TOÀN MÀN HÌNH (F11)" : "ĐÃ THOÁT TOÀN MÀN HÌNH (F11)");
                return;
            }
            #endif
            bool full = !Screen.fullScreen;
            if (full)
            {
                Resolution res = Screen.currentResolution;
                Screen.SetResolution(res.width, res.height, FullScreenMode.FullScreenWindow);
            }
            else
            {
                Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
            }
            UIManager.Instance?.Notify(full ? "ĐÃ BẬT TOÀN MÀN HÌNH (F11)" : "ĐÃ CHUYỂN CHẾ ĐỘ CỬA SỔ (F11)");
        }
    }
}
