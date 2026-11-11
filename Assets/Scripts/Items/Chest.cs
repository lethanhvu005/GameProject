using UnityEngine;
namespace DungeonEscape
{
    public sealed class Chest : MonoBehaviour
    {
        public bool Opened { get; private set; }
        void Update()
        {
            var g = GameManager.Instance;
            if (!g.IsPlaying || !g.Player || Opened) return;
            if (Vector2.Distance(transform.position, g.Player.transform.position) < 1.8f)
            { UIManager.Instance.SetPrompt("[E] OPEN TREASURE CHEST"); if (Input.GetKeyDown(KeyCode.E)) Open(); }
        }
        public void Open()
        {
            if (Opened) return; Opened = true;
            var game = GameManager.Instance; var weapons = game.Player.GetComponent<WeaponManager>();
            game.Score.AddPoints(300); game.Score.AddCoins(15); weapons.AddAmmo(30); game.Player.Heal(15);
            if (game.Rooms.Index == 1) weapons.Unlock(1);
            if (game.Rooms.Index == 4) weapons.Unlock(2);
            GetComponent<SpriteRenderer>().sprite = RuntimeSprite.Load("chest_open");
            EffectPool.Burst(transform.position, Color.yellow, 20); AudioManager.Instance.Play("chest");
            UIManager.Instance.Notify("TREASURE +300  |  +15 COINS  |  SUPPLIES");
        }
    }
}
