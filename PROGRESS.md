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
| M7 | Playtest, tune, sửa edge case (F12) | Chưa làm (tiếp theo) | — |

## Phase gần nhất: M6 — F11

- Trạng thái: Xong; đã compile + Play mode smoke test bằng Unity batchmode (pass toàn bộ HUD flow).
- File đã tạo/sửa:
  - `Assets/_Project/Scripts/UI/HUDController.cs` (guid `5c1e7a9b3d4f46a2b8c0d1e2f3a4b5c6`) — refs `_playerHealth`, `_gameManager`, 5 `Text` (`_healthText`, `_scoreText`, `_keyText`, `_messageText`, `_hintText`), config message/hint/duration; subscribe trong `OnEnable`, unsubscribe trong `OnDisable` (cờ `_subscribed`), `Start` refresh toàn bộ + set hint; `Update` tự ẩn message hết hạn; hiển thị `HP: current/max`, `Coins: n`, `Key: Yes/No`; `OnLockedDoorAttempt` → "Cần chìa khóa!" 2s; `OnVictory`/`OnStateChanged(Victory)` → "VICTORY!" vĩnh viễn; hint "Nhấn R để chơi lại".
  - `Assets/_Project/Scenes/Level01.unity` — root `HUD Canvas` (Canvas Screen Space Overlay, CanvasScaler 1920x1080 match 0.5, GraphicRaycaster, `HUDController` đã gán refs) + 5 child Text legacy (`Health Text`, `Score Text`, `Key Text`, `Message Text`, `Hint Text`), font built-in `LegacyRuntime.ttf`, Shadow.
  - `docs/architecture.md`, `docs/backlog.md`, `docs/decisions.md`, `references/project-state.md`, `PROGRESS.md`.
- Smoke test đã pass: HUD ban đầu `HP: 5/5`/`Coins: 0`/`Key: No`/message rỗng/hint R; `AddScore(3)` → `Coins: 3`; `CollectKey()` → `Key: Yes`; `NotifyLockedDoorAttempt()` → "Cần chìa khóa!" rồi tự ẩn sau ~2s; `TakeDamage(1)` → `HP: 4/5`; `Heal(1)` → `HP: 5/5`; `Win()` → state Victory + "VICTORY!" không tự ẩn + PlayerController/PlayerCombat disabled; `RestartLevel()` → reload, HUD reset `HP: 5/5`/`Coins: 0`/`Key: No`/message rỗng, state Playing.
- Ghi chú: HUD dùng legacy `UnityEngine.UI.Text` (project chưa import TMP Essentials), chưa có EventSystem/UI input module vì không có button. Text thông báo/hint dùng tiếng Việt + tiếng Anh đơn giản; có thể chỉnh lại trong Inspector.

## Bước tiếp theo

1. **M7 — F12**: playtest/tune số liệu (movement, combat, enemy, level), rà edge case (spam Space/J/R, chết khi nhảy/đánh, chết sát mép, nhiều enemy, pickup khi HP đầy, cửa khóa), dọn log; không còn blocker.
2. Sau M7: cân nhắc các mục Should/Could trong `docs/backlog.md`.
