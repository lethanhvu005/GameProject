# Cấu hình Unity và hướng dẫn triển khai

## Project đã cấu hình sẵn

Mở scene `Assets/Scenes/MainMenu.unity`, nhấn Play. Không có bước gán reference thủ công bắt buộc. `DungeonProjectBuilder.Setup()` là mã nguồn thực hiện toàn bộ cấu hình bên dưới và lưu thành asset thật.

### Scene và GameObject

| GameObject | Component | Reference / cấu hình |
|---|---|---|
| Main Camera | Camera, AudioListener, CameraFollow | Tag MainCamera; Orthographic 9,4; vị trí (0,0,-10); Target nhận player khi run bắt đầu |
| Dungeon Systems | GameManager, ScoreManager, RoomManager, EnemySpawner, ShopManager, AudioManager, UIManager, PauseManager | Tự liên kết component cùng GameObject; không kéo thả |
| Player prefab | Rigidbody2D, CircleCollider2D, PlayerMovement, PlayerDash, PlayerHealth, PlayerAim, PlayerShooting, WeaponManager, ActorVisual | Tag Player, layer Player; gravity 0, Freeze Rotation Z, Continuous, Interpolate |
| Player / Weapon pivot | SpriteRenderer | PlayerAim.Gun trỏ tới Transform này; sorting order 20 |
| Player / Sprite rig / Body | SpriteRenderer | ActorVisual.Body trỏ tới Transform này; ArtName = hero |
| Enemy prefab | Rigidbody2D, CircleCollider2D, EnemyHealth, EnemyAI, EnemyAttack, ActorVisual | layer Enemy, gravity 0, Freeze Rotation Z; tên art theo loại |
| Archer prefab | các component Enemy + EnemyArcher | FireInterval 1,5; damage 15; projectile speed 8 |
| Guardian prefab | BossHealth, BossController + các component Enemy | 2000 HP; không gắn thêm EnemyHealth vì BossHealth kế thừa nó |
| Pickup prefab | SpriteRenderer, CircleCollider2D (Is Trigger), Coin/HealthPotion/AmmoPickup | layer Item; giá trị Type đã cấu hình |
| Crate / Barrel | SpriteRenderer, BoxCollider2D, Breakable | layer Destructible; runtime tạo trong RoomManager |
| Treasure chest | SpriteRenderer, Chest | layer Interactable; E trong bán kính 1,8; không dùng physics trigger |
| Torch | SpriteRenderer, TorchFlame | tự tạo sprite glow và bụi |
| Projectile | SpriteRenderer, CircleCollider2D (Is Trigger), Bullet | tạo/pool ở runtime, va chạm chính bằng CircleCast có layer mask |

### Inspector

- `Assets/Resources/Prefabs/Player.prefab`: chỉnh **Player Movement → Speed**, **Player Health → Max Health / Damage Grace**, **Player Dash → Duration / Cooldown / Speed**.
- **Weapon Manager → Weapons**: phần tử 0=Pistol, 1=SMG, 2=Shotgun, tham chiếu ScriptableObject trong `Resources/Weapons`.
- `Assets/Resources/Weapons/*.asset`: chỉnh Damage, Magazine, Pellets, Fire Interval, Reload Seconds, Bullet Speed, Spread và Sprite.
- Enemy prefab: chỉnh Max Health, Score Value, Min/Max Coins; AI Speed, Detection Range, Attack Distance; Attack Damage, Cooldown.
- Guardian prefab: chỉnh Ring Cooldown, Summon Cooldown, Charge Cooldown, Charge Speed.
- CameraFollow → Smooth Time chỉnh độ mượt.
- Đội hình từng phòng nằm trong `EnemySpawner.SpawnRoom`; địa hình nằm trong `RoomManager.BuildRoom`; danh mục/giá cửa hàng nằm trong `ShopManager`.

### Layer, tag và physics

| Index | Layer | Mục đích |
|---|---|---|
| 8 | Player | Thân player |
| 9 | Enemy | Thân quái/Boss |
| 10 | Bullet | Đạn player |
| 11 | EnemyBullet | Đạn quái |
| 12 | Wall | Tường/cột/cửa khóa |
| 13 | Item | Trigger nhặt đồ |
| 14 | Interactable | Rương |
| 15 | Destructible | Thùng/barrel phá được |

Tag dùng sẵn `Player`, `MainCamera`. Body không có trọng lực. Physics material `NoFriction` không ma sát/bounce. Enemy–Enemy không collision để tránh kẹt đoàn. Đạn không dùng contact để đẩy actor; `Bullet.FixedUpdate` sweep theo mask Wall/Destructible và đúng phe mục tiêu. `Pickup` dùng trigger thực với Rigidbody2D của player.

### Tự tạo prefab thủ công nếu muốn nghiên cứu

1. Tạo GameObject với tên phù hợp; thêm component theo bảng.
2. Tạo child `Sprite rig/Body`, thêm SpriteRenderer và sprite trong Resources/Art.
3. Gán ActorVisual.Body; đặt ArtName đúng tiền tố file, ví dụ `skeleton`.
4. Gán layer cho **root chứa collider**, cấu hình Rigidbody2D theo bảng.
5. Với Player, tạo `Weapon pivot`, gán PlayerAim.Gun và 3 Weapon asset vào WeaponManager.
6. Kéo GameObject từ Hierarchy vào `Assets/Resources/Prefabs` để lưu. Giữ tên prefab vì EnemySpawner/Pickup dùng đường dẫn Resources.

## 26 bước tương ứng đề bài

Mỗi bước dưới đây đã có code đầy đủ trong project; đọc theo thứ tự để theo dõi dependency.

| Bước | Hệ thống | Script / cách gắn |
|---|---|---|
| 1 | Cấu trúc project | DungeonProjectBuilder tạo folders, layers, scenes, assets |
| 2 | Di chuyển | PlayerMovement trên Player; Rigidbody2D + collider |
| 3 | Camera | CameraFollow trên Main Camera, target tự gán |
| 4 | Ngắm | PlayerAim trên Player; Gun trỏ Weapon pivot |
| 5 | Bắn | PlayerShooting + WeaponManager; Bullet quản lý sweep và pool |
| 6 | Máu | PlayerHealth trên Player; EnemyHealth trên quái |
| 7 | AI | EnemyAI trên quái; GridNavigation tìm đường quanh vật cản |
| 8 | Tấn công | EnemyAttack; EnemyArcher cho bắn xa |
| 9 | Chết | EnemyHealth.Damage gọi score/drop/room và visual.Die |
| 10 | Điểm | ScoreManager trên Dungeon Systems, combo 5 giây |
| 11 | Tiền | Coin prefab, trigger player, ScoreManager.AddCoins |
| 12 | Phòng | RoomManager trên Dungeon Systems; gate collider |
| 13 | Spawn | EnemySpawner trên Dungeon Systems, prefab Resources |
| 14 | Drop | Pickup.Create; HealthPotion, AmmoPickup, Breakable |
| 15 | Vũ khí | 3 Weapon ScriptableObject; WeaponManager trên Player |
| 16 | Dash | PlayerDash trên Player, PlayerHealth kiểm tra i-frame |
| 17 | Shop | ShopManager trên Dungeon Systems; E gần merchant |
| 18 | Boss | Guardian prefab: BossHealth + BossController |
| 19 | Menu | MainMenu scene, UIManager.DrawMain, GameManager.Play |
| 20 | Pause | PauseManager, GameManager.Pause, Time.timeScale |
| 21 | Game Over | PlayerHealth gọi GameManager.Finish(false), UIManager |
| 22 | Victory | RoomManager nhận Guardian chết, Finish(true) |
| 23 | Save | SaveManager PlayerPrefs; score/room/volume |
| 24 | Audio | AudioManager, WAV trong Resources/Audio |
| 25 | Animation | ActorVisual, sprite 4 hướng × 2 frame, pose/hit/death |
| 26 | Hiệu ứng | EffectPool, TorchFlame, camera shake, UI flash |

## Các lựa chọn triển khai

- Phòng nối tiếp bằng gate và chuyển layout, không tải tất cả phòng lên một bản đồ lớn cùng lúc.
- AI dùng tìm đường lưới uniform-cost (BFS), không cần A* plugin; cập nhật đường đi cách 0,45–0,55 giây.
- Sprite animation dùng code, không Animator Controller; trạng thái idle/run/attack/hit/death thể hiện bằng chọn sprite và biến đổi sprite rig.
- Light dùng sprite glow, hoạt động trên Built-in, không phụ thuộc URP Light2D.
- UI dùng IMGUI thay vì Canvas. Mọi panel/HUD/menu nằm trong UIManager, không có reference UI cần gán.
- Particle là sprite được pool; không cần ParticleSystem component.
- Scene GameOver/Victory không tách riêng, là overlay trong Game scene đúng tùy chọn của đề.
