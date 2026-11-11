using UnityEngine;
namespace DungeonEscape
{
    public sealed class PauseManager : MonoBehaviour
    {
        void Update()
        {
            if (!Input.GetKeyDown(KeyCode.Escape)) return;
            if (UIManager.Instance.CloseOverlay()) return;
            if (GetComponent<ShopManager>().IsOpen) { GetComponent<ShopManager>().Close(); return; }
            var g = GameManager.Instance;
            if (g.State == RunState.Playing || g.State == RunState.Paused) g.Pause(g.State == RunState.Playing);
        }
    }
}
