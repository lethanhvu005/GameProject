using UnityEngine;
namespace DungeonEscape
{
    public sealed class ScoreManager : MonoBehaviour
    {
        public int Points { get; private set; }
        public int Coins { get; private set; }
        public int CoinsCollected { get; private set; }
        public int Kills { get; private set; }
        public int RoomsCleared { get; private set; }
        public int Combo => Time.time - lastKill <= 5 ? combo : 1;
        public float ComboTimer => Combo > 1 ? Mathf.Clamp01(1 - (Time.time - lastKill) / 5f) : 0;
        int combo; float lastKill = -100;
        public void Kill(int points)
        {
            combo = Time.time - lastKill <= 5 ? Mathf.Min(combo + 1, 4) : 1;
            lastKill = Time.time; Points += points * combo; Kills++;
        }
        public void AddPoints(int amount) { Points += amount; }
        public void ClearRoom() { RoomsCleared++; Points += 500; }
        public void AddCoins(int amount) { Coins += amount; CoinsCollected += amount; }
        public bool Spend(int amount) { if (Coins < amount) return false; Coins -= amount; return true; }
    }
}
