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
| M6 | HUD, Victory/Restart flow (F11) | Chưa làm (tiếp theo) | Nối `HUDController` với event của `GameManager`/`PlayerHealth` |
| M7 | Playtest, tune, sửa edge case (F12) | Chưa làm | — |

## Phase gần nhất: M5 — F08–F10

- Trạng thái: Xong; đã compile + Play mode smoke test bằng Unity batchmode (pass toàn bộ luồng M5).
- File đã tạo/sửa:
  - `Assets/_Project/Scripts/Core/GameManager.cs` (guid `0e8869586b0e4cc0b207cdccb61929f8`) — singleton; state `Playing/Victory`, `Score`, `HasKey`, `CurrentRespawnPoint`; events `OnScoreChanged/OnKeyChanged/OnStateChanged/OnVictory/OnLockedDoorAttempt`; `AddScore/CollectKey/SetCheckpoint/NotifyLockedDoorAttempt/Win/RestartLevel`; `Start` gán respawn start cho `PlayerHealth` và subscribe action `RestartLevel` (R); `Win()` khóa `PlayerController`/`PlayerCombat` và disable toàn bộ `EnemyController`.
  - `Assets/_Project/Scripts/Gameplay/Level/Coin.cs` (`09abd667218540e191e8991329a1411b`), `HealthPickup.cs` (`6d8abf32c267479e871246a2a4d0368d`), `KeyPickup.cs` (`a83a56cd5c6d467ea3c90b23750e667c`), `Checkpoint.cs` (`eb3b9d2b2912415e9f25a9ac53cc8262`), `ExitDoor.cs` (`7a31e67c40944cc185210c85d665eb16`).
  - `Assets/_Project/Prefabs/Coin.prefab` (`7daa85534a29273baa034b03ceabce93`), `HealthPickup.prefab` (`abd7d95043831605083d58340d97ec8c`), `KeyPickup.prefab` (`0a8d67f4298417c1faa8f9093d79055f`) — layer 10 Collectible, CircleCollider2D trigger radius 0.35, sprite placeholder.
  - `Assets/_Project/Scenes/Level01.unity` — root `GameManager` (refs Player), `Checkpoint` (24,1) trigger 1x2, `ExitDoor` (50,1) trigger 1x2, `Pickups` gồm 10 Coin tại (-1,1), (3.5,2.2), (6.8,1), (11.2,1), (19.5,2.2), (22.2,1), (28.5,1.8), (31.8,2.8), (35.8,2.8), (45,1); `HealthPickup` (16,1); `KeyPickup` (37.2,2.8).
  - `docs/backlog.md`, `docs/architecture.md`, `docs/decisions.md`, `references/project-state.md`, `PROGRESS.md`.
- Smoke test đã pass: Coin cộng đúng 1 lần + biến mất; HealthPickup giữ nguyên khi HP đầy, hồi +1 và biến mất khi thiếu máu; Checkpoint đổi màu + cập nhật respawn, chết trước/sau checkpoint respawn đúng chỗ, giữ score/key, velocity = 0; ExitDoor không key không thắng + event `OnLockedDoorAttempt`, có key → Victory khóa player/enemy; phím R reload scene reset toàn bộ state (HP 5, score 0, key false, 12 pickup, checkpoint màu gốc, enemy active).
- Ghi chú: HUD hiển thị "Cần chìa khóa!"/Victory sẽ dùng `GameManager.OnLockedDoorAttempt`/`OnVictory` (M6). Player vẫn chưa có prefab (đang nằm trực tiếp trong scene).

## Bước tiếp theo

1. **M6 — F11**: HUD Canvas + `HUDController`; subscribe `PlayerHealth.OnHealthChanged` và `GameManager.OnScoreChanged/OnKeyChanged/OnStateChanged/OnVictory/OnLockedDoorAttempt`; hiển thị HP/Coins/Key + thông báo cần chìa khóa/Victory + hướng dẫn `R`.
2. Sau đó: M7 (playtest/tune/edge case).
