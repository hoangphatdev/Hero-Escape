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
| M10 | Polish màn 1 nhóm 2a (F15): nhịp độ, địa hình, tutorial, feedback | Xong | 3 Orc, one-way platform, khu bí mật, tutorial hint; 18 check + bot full màn 18.3s |
| M11 | Loại quái thứ 2: Slime nhảy (F16, nhóm 2b) | Xong | `SlimeController` + `Slime.prefab` + 2 instance; smoke test 11 pass / 0 fail |
| M12 | Nâng cấp kỹ năng bằng xu (F17, nhóm 2c) | Xong | Panel Tab + phím 1/2/3, Lv.3, giá 3/6 xu; smoke test 20 pass / 0 fail |

## Phase gần nhất: M12 — Nâng cấp kỹ năng bằng xu (nhóm 2c)

- Trạng thái: Xong; smoke test Play mode bằng Unity batchmode `6000.6.12f1` (20 pass / 0 fail).
- File đã sửa:
  - `Assets/_Project/Scripts/Gameplay/Player/PlayerCombat.cs` — level 1..3 cho 3 kỹ năng, `TryUpgradeSkill`, API hiển thị cho HUD; hiệu ứng damage/cooldown/số nhát.
  - `Assets/_Project/Scripts/Core/GameManager.cs` — `SpendScore(int)` trừ xu khi đủ.
  - `Assets/_Project/Scripts/UI/HUDController.cs` — phím `1/2/3` nâng cấp khi panel mở, cập nhật 3 entry (Lv, hiệu ứng, giá).
  - `Assets/_Project/Input/PlayerInput.inputactions` — thêm `UpgradeSkill1/2/3` (1/2/3).
  - `Assets/_Project/Scenes/Level01.unity` — gán 3 entry text, nới panel, đổi hint.
  - `docs/GDD.md`, `docs/backlog.md`, `docs/architecture.md`, `docs/decisions.md`, `references/project-state.md`, `PROGRESS.md`.
- Kết quả test: nâng cấp đúng cấp/giá, không vượt Lv.3, chặn khi thiếu xu hoặc đóng panel/Victory; basic Lv.3 gây 3 damage. Harness tạm đã xoá, repo sạch.
- Nhóm 2 đã hoàn tất (2a, 2b, 2c).

## Bước tiếp theo

1. Nhóm 2 đã xong; chọn mục Should/Could khác trong `docs/backlog.md` (animation, audio, gamepad, moving platform, main menu, màn thứ 2, Orc ném đá…).
2. Nếu playtest tay thấy quá ngắn/dễ, tune `moveSpeed`/`jumpForce`/HP quái trong Inspector (`Player`, `Enemy.prefab`, `Slime.prefab`); bot tối ưu hoàn thành ~10s nên người mới có thể lâu hơn do học/hồi sinh.
