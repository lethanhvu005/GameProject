using UnityEngine;
namespace DungeonEscape
{
    [CreateAssetMenu(menuName = "Dungeon Escape/Weapon")]
    public sealed class Weapon : ScriptableObject
    {
        public string Title;
        public int Damage = 20, Magazine = 12, Pellets = 1;
        public float FireInterval = .3f, ReloadSeconds = 1.5f, BulletSpeed = 22, Spread = 0;
        public Sprite Sprite;
    }
}
