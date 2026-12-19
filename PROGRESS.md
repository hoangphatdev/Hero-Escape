# PROGRESS — Hero Escape

> Đọc file này đầu mỗi session. Cập nhật sau mỗi phase/bước lớn. Giữ tối đa 50 dòng.

## Trạng thái các phase

| Phase | Nội dung | Trạng thái | Ghi chú |
|---|---|---|---|
| M0 | Scaffold project (F01) | Xong | Thư mục, layer, input asset, sprite placeholder, scene Level01, build settings |
| M1 | Player movement & jump feel (F02) | Xong | `PlayerController`; đã test Play mode trong Unity 6000.6.12f1 |
| M2 | Level placeholder + bẫy + kill zone + camera (F03/F04) | Xong | Tilemap 315 tile, Hazard, KillZone, PlayerHealth, camera follow/confiner; smoke test Play mode pass |
| M3 | Player combat + health/respawn (F05/F06) | Xong | `PlayerCombat` + `AttackPoint`, `EnemyHealth`; F06 hoàn tất ở M5 |
| M4 | Enemy Orc FSM + 2 instance (F07) | Xong | `EnemyController` FSM, `Enemy.prefab`, 2 Orc trong `Level01`; smoke test Play mode pass |
| M5 | Pickups, checkpoint, exit door, GameManager (F08–F10) | Xong | `GameManager` + 5 interactable script + 3 prefab pickup; smoke test Play mode pass |
| M6 | HUD, Victory/Restart flow (F11) | Xong | `HUDController` + `HUD Canvas` (legacy Text); smoke test Play mode pass |
| M7 | Playtest, tune, sửa edge case (F12) | Xong | Full playthrough bot + 68 check edge case pass, 0 fail; không đổi số liệu gameplay |
| M8 | Pause game (Esc) + UI pause/resume (Should) | Xong | `GameManager` state `Paused` + `Pause Panel`; smoke test 27 pass / 0 fail |

## Phase gần nhất: M8 — Pause (Should)

- Trạng thái: Xong; compile + Play mode smoke test bằng Unity batchmode `6000.6.12f1` (27 pass / 0 fail).
- File đã sửa:
  - `Assets/_Project/Input/PlayerInput.inputactions` — thêm action `Pause` (Esc).
  - `Assets/_Project/Scripts/Core/GameManager.cs` — state `Paused`, `IsPaused`, `TogglePause()/PauseGame()/ResumeGame()` (timeScale 0/1, khóa/bật Player + Enemy), `RestartLevel` reset timeScale.
  - `Assets/_Project/Scripts/UI/HUDController.cs` — `_pausePanel`, bật/tắt theo state.
  - `Assets/_Project/Scripts/Gameplay/Level/Hazard.cs` — bỏ qua damage khi pause.
  - `Assets/_Project/Scenes/Level01.unity` — `Pause Panel` (title + hint) trong HUD Canvas, gán `_pausePanel`.
  - `docs/backlog.md`, `docs/architecture.md`, `docs/decisions.md`, `references/project-state.md`, `PROGRESS.md`.
- Kết quả test: Esc pause/resume đúng state + timeScale, khóa/bật Player/Combat/2 Enemy, input bị bỏ qua khi pause, Hazard không trừ máu khi pause, panel hiện/ẩn đúng, di chuyển lại được sau resume, R khi pause reload về Playing + reset HP/score, Esc bị bỏ qua khi Victory. Harness tạm đã xoá, repo sạch.

## Bước tiếp theo

1. Chọn mục Should/Could còn lại trong `docs/backlog.md` (animation, audio, gamepad, one-way/moving platform, main menu, màn thứ 2…).
2. Nếu playtest tay thấy quá ngắn/dễ, tune `moveSpeed`/`jumpForce`/HP quái trong Inspector (`Player`, `Enemy.prefab`); bot tối ưu hoàn thành ~10s nên người mới có thể lâu hơn do học/hồi sinh.
