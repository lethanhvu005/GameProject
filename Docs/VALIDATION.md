# Kiểm thử Dungeon Escape

## Lệnh tái tạo và build

Chạy PowerShell trong thư mục project, đóng Unity Editor đang mở project trước khi chạy batch:

```powershell
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.5.9f1\Editor\Unity.exe'
$project = (Get-Location).Path
& $unity -batchmode -nographics -projectPath $project -executeMethod DungeonProjectBuilder.SetupAndBuild -quit -logFile "$project\Logs\build.log"
```

`SetupAndBuild` tạo lại asset/scene; nếu đã chỉnh asset, chỉ dùng `DungeonProjectBuilder.BuildWindows`.

Kết quả thành công phải có cả `DUNGEON_STATIC_VALIDATION_SUCCESS` và `DUNGEON_WINDOWS_BUILD_SUCCESS`.

## Runtime validation trong Play Mode

```powershell
& $unity -batchmode -nographics -projectPath $project -executeMethod DungeonSmokeRunner.Run -logFile "$project\Logs\runtime.log"
```

Không thêm `-quit`: runtime runner tự đóng Unity khi xong. Thành công có `DUNGEON_RUNTIME_VALIDATION_SUCCESS` và `Logs/runtime-results.txt`. Runner khôi phục High Score, Highest Room, volume sau khi test để không làm bẩn dữ liệu người chơi.

Các kiểm tra gồm: spawn, máu ban đầu, cửa khóa; đạn thực trúng Enemy/Player/tường; player bị tường chặn; reload từng phần; không bắn khi hết băng; đổi vũ khí; giới hạn hồi máu; dash/cooldown; trigger coin/potion/ammo; rương không nhận hai lần; đường đi vòng cột; pause/resume; clear/đi qua gate; các phòng và shop; mua upgrade, không mua trùng súng; Boss HP/phase/triệu hồi/đạn; Victory/lưu điểm; restart; Game Over; trở về Main Menu.

Runtime test dùng damage trực tiếp để tăng tốc clear phòng và giết Boss. Nó xác nhận luồng hệ thống và một số tương tác physics thực, không thay thế chơi tay toàn bộ run để đánh giá độ khó, cảm giác ngắm/bắn và âm thanh.

## Kiểm tra tay gợi ý

1. Menu → How To Play → Back; Settings kéo volume; thoát/chạy lại kiểm tra volume lưu.
2. Giữ WASD, ngắm chuột, bắn/đổi vũ khí/reload; thử dash sát tường.
3. Mở rương, phá thùng, nhặt vật phẩm; clear quái, đi qua cửa phải.
4. Shop: thiếu tiền, máu đầy, súng đã sở hữu, mua nâng cấp.
5. Boss: né charge có thông báo, vòng đạn, skeleton; kiểm tra phase II.
6. Chết/restart/menu, Victory/play again, high score sau mở lại game.

Log trong `Logs/` là bằng chứng của các lần chạy thực tế. Không coi việc chỉ có file test hoặc một lệnh mẫu là test đã qua.
