using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Shop chỉ hoạt động trong phòng 4. Buy kiểm tra khoảng cách, giá, trạng thái sở hữu
    /// rồi áp dụng heal/ammo/weapon/damage/speed/maxHP/fireRate upgrade.
    /// </summary>
    public sealed class ShopManager : MonoBehaviour
    {
        public static readonly string[] Labels = { "Hồi +25 Máu", "Đạn +90 viên", "Súng tiểu liên SMG", "Súng hoa cải Shotgun", "Sát thương +10%", "Tốc chạy +10%", "Máu tối đa +20", "Tốc độ bắn +10%" };
        public static readonly int[] Prices = { 8, 8, 20, 25, 30, 25, 40, 35 };
        public bool IsOpen { get; private set; }
        public bool NearMerchant => GameManager.Instance.Rooms.IsShop && GameManager.Instance.Player && Vector2.Distance(GameManager.Instance.Player.transform.position, new Vector2(0, 2)) < 3.5f;
        void Update()
        {
            var g = GameManager.Instance;
            if (!g.IsPlaying) { IsOpen = false; return; }
            if (!NearMerchant) IsOpen = false;
            else { UIManager.Instance.SetPrompt("[E] GIAO DỊCH VỚI THƯƠNG NHÂN"); if (Input.GetKeyDown(KeyCode.E)) IsOpen = !IsOpen; }
        }
        public void Close() { IsOpen = false; }
        public bool Buy(int index)
        {
            // Shop kiểm tra khoảng cách, coin và vật phẩm đã sở hữu trước khi áp dụng upgrade.
            if (!GameManager.Instance.IsPlaying || !NearMerchant || index < 0 || index >= Prices.Length) return false;
            var p = GameManager.Instance.Player; var w = p.GetComponent<WeaponManager>();
            if (index == 0 && p.Current == p.Maximum) { UIManager.Instance.Notify("MÁU ĐÃ ĐẦY"); return false; }
            if ((index == 2 && w.Has(1)) || (index == 3 && w.Has(2))) { UIManager.Instance.Notify("ĐÃ SỞ HỮU VŨ KHÍ NÀY"); return false; }
            if (!GameManager.Instance.Score.Spend(Prices[index])) { UIManager.Instance.Notify("KHÔNG ĐỦ VÀNG"); return false; }
            switch (index)
            {
                case 0: p.Heal(25); break;
                case 1: w.AddAmmo(90); break;
                case 2: w.Unlock(1); break;
                case 3: w.Unlock(2); break;
                case 4: w.DamageMultiplier *= 1.1f; break;
                case 5: p.GetComponent<PlayerMovement>().Speed *= 1.1f; break;
                case 6: p.UpgradeHealth(20); break;
                case 7: w.FireRateMultiplier *= 1.1f; break;
            }
            AudioManager.Instance.Play("coin"); UIManager.Instance.Notify("ĐÃ MUA: " + Labels[index]); return true;
        }
    }
}
