using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Rương yêu cầu Player ở gần và nhấn E. Opened bảo đảm phần thưởng chỉ trao một lần.
    /// </summary>
    public sealed class Chest : MonoBehaviour
    {
        public GameObject Aura;
        public bool Opened { get; private set; }
        void Update()
        {
            var g = GameManager.Instance;
            if (!g.IsPlaying || !g.Player || Opened) return;
            if (Vector2.Distance(transform.position, g.Player.transform.position) < 1.8f)
            { UIManager.Instance.SetPrompt("[E] MỞ RƯƠNG KHO BÁU"); if (Input.GetKeyDown(KeyCode.E)) Open(); }
        }
        public void Open()
        {
            // Rương chỉ nhận tương tác một lần và trao điểm, coin, đạn, máu hoặc vũ khí.
            if (Opened) return; Opened = true;
            var game = GameManager.Instance; var weapons = game.Player.GetComponent<WeaponManager>();
            game.Score.AddPoints(300); game.Score.AddCoins(15); weapons.AddAmmo(30); game.Player.Heal(15);
            if (game.Rooms.Index == 1) weapons.Unlock(1);
            if (game.Rooms.Index == 4) weapons.Unlock(2);
            GetComponent<SpriteRenderer>().sprite = DungeonAtlas.Get("chest_open", "chest_open");
            if (Aura) Aura.SetActive(false);
            EffectPool.Shockwave(transform.position, new Color(1f, .86f, .32f, .9f), 3.4f, .35f);
            EffectPool.Burst(transform.position, Color.yellow, 24); AudioManager.Instance.Play("chest");
            CameraFollow.Shake(.15f);
            UIManager.Instance.Notify("KHO BÁU +300 ĐIỂM  |  +15 VÀNG  |  TIẾP TẾ ĐẠN & MÁU");
        }
    }
}
