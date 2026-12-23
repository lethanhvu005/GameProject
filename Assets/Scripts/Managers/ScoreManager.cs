using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Điểm, combo, coin và số phòng của một run. Points không reset khi chuyển phòng;
    /// vì vậy ranking cuối run là tổng điểm của toàn bộ hành trình.
    /// </summary>
    public sealed class ScoreManager : MonoBehaviour
    {
        public int Points { get; private set; }
        public int Coins { get; private set; }
        public int CoinsCollected { get; private set; }
        public int Kills { get; private set; }
        public int RoomsCleared { get; private set; }
        public int LastRoomBonus { get; private set; }
        public int LastRoomTimeBonus { get; private set; }
        public int Combo => Time.time - lastKill <= 5 ? combo : 1;
        public float ComboTimer => Combo > 1 ? Mathf.Clamp01(1 - (Time.time - lastKill) / 5f) : 0;
        int combo; float lastKill = -100;
        public void Kill(int points)
        {
            // Điểm hạ quái được nhân theo combo nếu các lần hạ cách nhau không quá 5 giây.
            combo = Time.time - lastKill <= 5 ? Mathf.Min(combo + 1, 4) : 1;
            lastKill = Time.time; Points += points * combo; Kills++;
        }
        public void AddPoints(int amount) { Points += amount; }
        public int ClearRoom(float clearSeconds, bool noDamage)
        {
            // Điểm phòng gồm base score, thưởng tốc độ và thưởng hoàn hảo nếu không mất máu.
            RoomsCleared++;
            // Hoàn thành càng nhanh thì time bonus càng lớn, tối đa 1000 điểm.
            LastRoomTimeBonus = Mathf.Clamp(1000 - Mathf.RoundToInt(clearSeconds * 25f), 0, 1000);
            LastRoomBonus = 500 + LastRoomTimeBonus + (noDamage ? 250 : 0);
            Points += LastRoomBonus;
            return LastRoomBonus;
        }
        public void AddCoins(int amount) { Coins += amount; CoinsCollected += amount; }
        public bool Spend(int amount) { if (Coins < amount) return false; Coins -= amount; return true; }
    }
}
