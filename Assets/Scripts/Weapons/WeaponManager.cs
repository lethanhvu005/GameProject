using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Quản lý danh sách súng, súng đang chọn, magazine và reserve ammo.
    /// Weapon asset giữ thông số; các mảng magazines/unlocked giữ trạng thái của run hiện tại.
    /// </summary>
    public sealed class WeaponManager : MonoBehaviour
    {
        public Weapon[] Weapons;
        public int Index { get; private set; }
        public Weapon Current => Weapons[Index];
        public int Ammo => magazines[Index];
        public int Reserve { get; private set; } = 60;
        public float DamageMultiplier = 1, FireRateMultiplier = 1;
        public bool Reloading { get; private set; }
        public float ReloadProgress => Reloading ? 1 - (reloadEnd - Time.time) / Current.ReloadSeconds : 0;
        int[] magazines; bool[] unlocked; float reloadEnd;
        void Awake()
        {
            magazines = new int[Weapons.Length]; unlocked = new bool[Weapons.Length];
            for (int i = 0; i < Weapons.Length; i++) magazines[i] = Weapons[i].Magazine;
            unlocked[0] = true;
        }
        void Start() { Select(0); }
        void Update()
        {
            if (!GameManager.Instance.IsPlaying) return;
            // R bắt đầu reload; 1/2/3 chỉ chuyển sang súng đã unlock.
            if (Input.GetKeyDown(KeyCode.R)) Reload();
            if (Input.GetKeyDown(KeyCode.Alpha1)) Select(0);
            if (Input.GetKeyDown(KeyCode.Alpha2)) Select(1);
            if (Input.GetKeyDown(KeyCode.Alpha3)) Select(2);
            if (Reloading && Time.time >= reloadEnd)
            {
                // Nạp chỉ số đạn còn thiếu trong magazine, không làm mất đạn thừa.
                int amount = Mathf.Min(Current.Magazine - Ammo, Reserve);
                magazines[Index] += amount; Reserve -= amount; Reloading = false;
            }
        }
        public bool Has(int index) => unlocked[index];
        public void Unlock(int index) { unlocked[index] = true; Select(index); }
        public void Select(int index)
        {
            if (!unlocked[index]) return;
            Reloading = false; Index = index;
            GetComponent<PlayerAim>().Gun.GetComponent<SpriteRenderer>().sprite = DungeonAtlas.Get(Current.Title.ToLowerInvariant(), Current.Title.ToLowerInvariant());
        }
        // Trừ một viên sau khi PlayerShooting đã vượt qua fire interval.
        public bool Consume() { if (Reloading || Ammo <= 0) return false; magazines[Index]--; return true; }
        public void AddAmmo(int amount) { Reserve += amount; }
        public bool Reload()
        {
            // Reload không tự động; không reload khi băng đầy hoặc reserve đã hết.
            if (Reloading || Ammo == Current.Magazine || Reserve <= 0) return false;
            Reloading = true; reloadEnd = Time.time + Current.ReloadSeconds;
            AudioManager.Instance.Play("reload"); return true;
        }
    }
}
