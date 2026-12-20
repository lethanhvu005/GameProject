# Dungeon Escape — Unity 2D / C#

Game hành động top-down cho Windows, gồm 6 phòng: ba phòng chiến đấu → cửa hàng → phòng chiến đấu cuối → Dungeon Guardian. Đồ họa pixel và âm thanh được tạo riêng cho project, không cần tải asset bên ngoài.

## Chạy giao diện mới

1. Trong **Unity Hub → Add → Add project from disk**, chọn thư mục chứa `Assets`, `Packages` và `ProjectSettings`.
2. Dùng **Unity 6000.5.9f1**, mở `Assets/Scenes/MainMenu.unity` và nhấn **Play**.
3. Chọn **BẮT ĐẦU PHIÊU LƯU**. Có thể mở trực tiếp `Game.unity` để thử chiến đấu.

Bản EXE có sẵn trong `Builds/Windows` được tạo trước lần đổi giao diện này. Để chơi bản mới trên Windows, xem mục **Build lại** bên dưới.

![Cổng hầm ngục](Assets/Resources/DungeonGate.png)

## Giao diện và bản đồ

- Trong **Cài đặt**, bật **Giảm rung & chớp sáng** để tắt rung camera, chớp đỏ toàn màn hình và giảm chuyển động trang trí.
- Khi hết đạn, tâm ngắm báo nạp hoặc hết dự trữ. Khi nạp, thanh tiến độ xuất hiện ngay dưới tâm ngắm.
- Màu cờ và thảm thay đổi theo phòng. Mũi tên xanh đánh dấu cổng đã mở. Hào quang rương tắt sau khi nhận đồ.
- Nhân vật và năm loại quái có tám hướng nhìn. Khi chỉ nhấn phím, nhân vật nhìn theo hướng chạy. Khi rê chuột hoặc giữ bắn, nhân vật quay theo tâm ngắm. Thả phím và ngừng ngắm để giữ hướng cuối.
- Cung thủ nhìn về người chơi khi lùi bắn. Hộ Vệ giữ hướng lao từ lúc báo đòn. Thương nhân quay theo bốn hướng khi người chơi đến gần.
- Các hình phía trước, bên, sau và chéo nằm trong `DungeonCast.png`, `DungeonTurns.png` và `DungeonDiagonals.png`. Vũ khí, vật phẩm và cổng nằm trong `DungeonGear.png`. Tọa độ cắt ảnh tính từ góc trên trái trong `Assets/Scripts/UI/DungeonAtlas.cs`.
- Trong Editor, chọn **Dungeon Escape → Validate direction sprites** để kiểm tra chuyển hướng, lật hình và tải tài nguyên.

### Bảng xem trước hướng nhân vật

Các hàng lần lượt là nhân vật chính, bộ xương, Orc, cung thủ, dơi, Hộ Vệ và thương nhân. Hàng cuối là các vật phẩm và cảnh vật. Bảng được dựng từ các vùng ảnh trong bộ sprite.

![Tám hướng nhìn và vật phẩm](Docs/DirectionPreview.png)

Project dùng Built-in Render Pipeline và Input Manager truyền thống. `Active Input Handling` đã cấu hình là `Input Manager (Old)`. Không cần Cinemachine, URP hoặc plugin AI. Dự án dùng API Unity 6 (`Rigidbody2D.linearVelocity`).

## Điều khiển

| Phím | Chức năng |
|---|---|
| WASD / phím mũi tên | Di chuyển 8 hướng |
| Chuột | Ngắm |
| Giữ chuột trái | Bắn |
| R | Nạp đạn từ lượng dự trữ |
| Space | Dash 0,2 giây, hồi 2 giây; miễn sát thương khi dash |
| E | Mở rương / giao dịch khi đứng gần thương nhân |
| 1 / 2 / 3 | Pistol / SMG / Shotgun đã mở khóa |
| Esc | Pause / Resume; đóng shop nếu đang mở |

Tiêu diệt hết quái rồi đi qua cửa **bên phải**. Cửa chưa mở thì không thể qua phòng. Nhặt rương ở góc trên trái để nhận tiếp tế và tiền. SMG có trong rương phòng 2; Shotgun có trong rương phòng 5, hoặc mua tại shop. Nhặt vật phẩm bằng cách đi qua. Bình máu đầy sẽ nằm lại để dùng sau.

## Hệ thống đã triển khai

- Menu, hướng dẫn, âm lượng, pause, restart, Game Over, Victory.
- Player 100 HP, tốc độ 5; Rigidbody2D, dash, camera giới hạn trong phòng.
- Pistol 20 damage / 12 viên / reload 1,5s; SMG 10 / 30 / 2s; Shotgun 6 pellet × 12 / 6 / 2,5s.
- Đạn dự trữ hữu hạn, reload từng phần không mất đạn; không tự reload. Đạn và hiệu ứng dùng pool. Đạn sweep collider để tránh xuyên tường khi tốc độ cao.
- Skeleton 50 HP, Bat 30 HP, Orc 150 HP, Archer 60 HP; Idle/Chase/Attack/Dead, AI tìm đường lưới quanh cột, Archer giữ khoảng cách và bắn mỗi 1,5 giây.
- Guardian 2000 HP: lao tới (có báo trước), vòng 12 viên đạn, triệu hồi 3–5 Skeleton, mạnh hơn khi còn ≤50% HP. Số quái triệu hồi sống đồng thời được giới hạn để tránh tăng vô hạn.
- Khóa/mở cửa; score clear phòng +500; combo x1–x4 với thời hạn 5 giây; coin, bình máu +25, đạn +30, rương +300, thùng phá được.
- Shop bán máu, đạn, vũ khí, damage +10%, speed +10%, max HP +20, fire rate +10%. Không trừ tiền khi mua lại súng đã có.
- Tường, sàn, cột, đuốc có ánh sáng nhấp nháy, bụi, thùng/barrel, xương, tượng, xích, rương, vết máu, vũ khí gãy.
- Chuyển động nhân vật, bước chạy, idle, phản hồi bắn/tấn công, hit và death; muzzle flash, hit/death/coin particles, screen flash và camera shake.
- Nhạc dungeon/Boss và 13 hiệu ứng âm thanh; volume lưu bằng PlayerPrefs.
- High Score, Highest Room lưu giữa các lần chạy. Không lưu tiến độ giữa run.

**Quy ước gameplay:** có 6 phòng vật lý, trong đó 5 phòng chiến đấu được tính vào `Rooms Cleared`; shop không cộng clear-room score. Thắng ngay khi Guardian chết, dù còn quái triệu hồi. Coin Boss được cộng trực tiếp trước Victory để bảo đảm nhận đủ 50 coin. Potion hồi tối đa tới Max HP hiện tại, kể cả khi đã mua nâng cấp.

## Cấu trúc

```text
Assets/
  Editor/                 Bộ dựng asset/scene, build, validation
  Scenes/                 MainMenu.unity, Game.unity
  Scripts/
    Player/               Movement, Aim, Shooting, Health, Dash
    Weapons/              Weapon, WeaponManager, Bullet
    Enemy/                AI, Attack, Archer, Health, Boss
    Items/                Pickup, Coin, Potion, Ammo, Chest, Breakable
    Managers/             Game, Room, Score, Shop, Audio, Save, Camera...
    UI/                   UIManager, ActorVisual, EffectPool, TorchFlame
    Diagnostics/          Kiểm thử runtime, chỉ biên dịch trong Editor
  Resources/
    Art/                  PNG pixel art, 32×32, Point filter, 32 PPU
    Audio/                WAV nhạc và SFX
    Weapons/              ScriptableObject thông số 3 súng
    Prefabs/              Các prefab thực sự được runtime sử dụng
  Prefabs/                Bản prefab để tham khảo theo nhóm
  Materials/              PhysicsMaterial2D không ma sát
Docs/UNITY_SETUP.md        Component, Inspector, layer và 26 bước
Docs/VALIDATION.md         Phạm vi kiểm thử và cách chạy lại
Builds/Windows/            Bản Windows x64
Logs/                     Log build và validation
```

**Chỉnh gameplay ở `Assets/Resources/Prefabs`**. Các bản trong `Assets/Prefabs` là bản tham khảo, không phải nguồn runtime. Tất cả PNG/WAV/scene/prefab đã được tạo sẵn và lưu trên đĩa. Phòng được dựng khi chạy; scene trong Edit Mode chỉ có Camera và Dungeon Systems. UI dùng IMGUI vẽ theo khung 1280×720 và tự scale theo cửa sổ. Animation dùng `ActorVisual`, không cần Animator Controller hoặc kéo thả clip.

## Build lại

Trong Unity: **Dungeon Escape → 3. Build Windows x64**. Hoặc **File → Build Profiles → Windows**, giữ thứ tự `MainMenu`, `Game`, chọn **Build**.

Menu **Dungeon Escape → 1. Generate project assets and scenes** sẽ tạo lại asset và ghi đè các scene/prefab/thông số mẫu. Chỉ dùng khi cần tái tạo project; không dùng sau khi đã tùy chỉnh mà chưa sao lưu.

## Mã nguồn và quyền dùng

Nền menu `DungeonGate.png` và các bộ hình `DungeonCast.png`, `DungeonTurns.png`, `DungeonDiagonals.png`, `DungeonGear.png` được tạo bằng AI cho dự án. Logo, sàn, tường, cờ và thảm được vẽ bằng mã trong `GateLogo.cs` và `RoomArt.cs`. Các tài nguyên gốc do `DungeonArt.cs` và `DungeonAudio.cs` tạo. Unity và các package giữ giấy phép riêng của nhà cung cấp.

