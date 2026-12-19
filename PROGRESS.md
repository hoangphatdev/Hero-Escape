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
| M9 | Bộ 3 kỹ năng combat + cây kỹ năng (F14, Should) | Xong | J đánh tay, K dash xuyên quái, L mưa kiếm; HUD cooldown + panel Tab; smoke test 26 pass / 0 fail |

## Phase gần nhất: M9 — Bộ 3 kỹ năng combat (Should)

- Trạng thái: Xong; compile + Play mode smoke test bằng Unity batchmode `6000.6.12f1` (26 pass / 0 fail).
- File đã sửa:
  - `Assets/_Project/Input/PlayerInput.inputactions` — thêm `Dash` (K), `Ultimate` (L), `SkillPanel` (Tab).
  - `Assets/_Project/Scripts/Gameplay/Player/PlayerCombat.cs` — 3 kỹ năng: đánh tay (J), dash xuyên quái (K, tạm loại collision layer Enemy), mưa kiếm ultimate (L, 6 nhát AoE); property cooldown cho HUD.
  - `Assets/_Project/Scripts/Gameplay/Player/PlayerController.cs` — `StartDash`/`EndDash` (gravity 0, khóa điều khiển, clamp tốc độ khi kết thúc).
  - `Assets/_Project/Scripts/UI/HUDController.cs` — `Skill Text` hiện cooldown J/K/L, `Skill Panel` (cây kỹ năng) toggle bằng Tab.
  - `Assets/_Project/Scenes/Level01.unity` — `Skill Text`, `Skill Panel` trong HUD Canvas, gán reference.
  - `docs/GDD.md`, `docs/backlog.md`, `docs/architecture.md`, `docs/decisions.md`, `references/project-state.md`, `PROGRESS.md`.
- Kết quả test: J damage + cooldown; K xuyên qua quái, damage đúng 1 lần, khôi phục collision, cooldown; HUD cooldown K/L; L trúng quái giữa/bên cạnh; cooldown đóng băng khi pause, skill bị chặn khi Victory; Tab mở/đóng panel. Harness tạm đã xoá, repo sạch.

## Bước tiếp theo

1. Chọn mục Should/Could còn lại trong `docs/backlog.md` (animation, audio, gamepad, one-way/moving platform, main menu, màn thứ 2…).
2. Nếu playtest tay thấy quá ngắn/dễ, tune `moveSpeed`/`jumpForce`/HP quái trong Inspector (`Player`, `Enemy.prefab`); bot tối ưu hoàn thành ~10s nên người mới có thể lâu hơn do học/hồi sinh.
