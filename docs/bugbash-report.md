# Bug Bash Report — Hero Escape (M26)

Cập nhật: 2026-12-20. Phạm vi: toàn game (Level01 + Main Menu + scene flow).

## Cách chạy

- Harness Play mode tạm trong Unity `6000.6.12f1` batchmode (`-nographics`), sau đó xoá khỏi repo.
- Runner đo trên scene thật: teleport Player, gọi API gameplay, reload scene, chuyển scene Menu ↔ Level, thu toàn bộ `Error/Exception/Assert` từ `Application.logMessageReceived`.
- Kết quả lần chạy cuối: **62 pass / 0 fail**, exit code 0, không có Error/Exception từ game.

## Phạm vi đã kiểm

- Khởi động Level01: đủ hệ thống, singleton duy nhất (`GameManager`, `SceneFader`), HUD ban đầu `5/5`.
- Hazard: damage đầu tiên, bất tử 1s chặn damage lặp, hết bất tử nhận damage lại.
- Cửa khóa khi chưa có chìa: không thắng, hiện "Cần chìa khóa!".
- Kill zone: hồi sinh về start, đầy máu, velocity ngang = 0, `DeathCount` tăng đúng 1.
- Checkpoint: cập nhật điểm hồi sinh; chết giữ nguyên điểm và chìa khóa.
- Chết khi đang bay/đánh/dash: reset vận tốc, gravity, cooldown.
- Spam 40 vòng J/K/L/nâng cấp + pause/resume: state và `timeScale` nhất quán, vẫn điều khiển được.
- Pause: khóa Player; hit stop + pause không kẹt `timeScale`; pause giữa dash không để gravity = 0; pause giữa ultimate không lỗi.
- Settings mở từ pause: đóng panel không resume game; nút Tiếp tục resume đúng.
- `R` khi pause: reload về `Playing`, reset `timeScale`, HP, điểm, chìa.
- Quái: Slime contact damage; Orc ném đá; enemy chết sau đòn lethal.
- Victory: khóa Player/Orc/Slime, Slime đứng yên, không nhận damage/chết sau Victory, Esc bị bỏ qua, panel + hint `M`.
- `R` sau Victory reset toàn bộ; `M` về Main Menu; quay lại menu dựng HUD mới, chỉ còn 1 `SceneFader`.
- Settings clamp 0..1; fade chặn gọi chồng; cuối cùng không có Error/Exception.

## Bug tìm thấy & đã sửa

| # | Mức độ | Bug | Nguyên nhân | Sửa |
|---|---|---|---|---|
| 1 | Cao | Slime vẫn nhảy và có thể gây damage sau Pause/Victory | `GameManager` chỉ disable `EnemyController`, không xử lý `SlimeController` | Freeze/disable cả 2 loại; khi Victory đóng băng `Rigidbody2D` (`simulated = false`) |
| 2 | Cao | Đá bay hoặc Slime có thể trừ máu Player sau khi đã Victory | `PlayerHealth.TakeDamage` không kiểm tra trạng thái game; `RockProjectile` vẫn gây damage | Guard `GameState.Playing` trong `PlayerHealth.TakeDamage/Kill` và `RockProjectile.OnTriggerEnter2D` |
| 3 | Trung bình | Hazard vẫn gây damage khi Victory | `Hazard` chỉ kiểm tra `IsPaused` | Đổi sang kiểm tra `CurrentState == Playing` |
| 4 | Trung bình (UX) | Esc trong Settings vừa đóng panel vừa resume game | Action `Pause` vẫn hoạt động khi modal mở | Thêm `GameManager.SetPauseInputEnabled`; `PauseMenuController` tắt khi mở Settings, bật lại khi đóng |

File sửa: `Assets/_Project/Scripts/Core/GameManager.cs`, `Gameplay/Player/PlayerHealth.cs`, `Gameplay/Enemy/RockProjectile.cs`, `Gameplay/Level/Hazard.cs`, `UI/PauseMenuController.cs`.

## Giới hạn của lần bug bash

- Không inject được sự kiện phím thật (Esc) qua Input System trong batchmode → nhánh Esc được kiểm tra gián tiếp qua state/API; cần thử tay trong Editor.
- Chưa test click chuột UI, gamepad, build PC thật, hiệu năng/GC dài hạn.
- Chưa có người chơi thật — playtest người vẫn nằm trong roadmap (`QA-03`).
