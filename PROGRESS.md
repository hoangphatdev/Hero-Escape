# PROGRESS — Hero Escape

> Đọc file này đầu mỗi session. Cập nhật sau mỗi phase/bước lớn. Giữ tối đa 50 dòng.

## Trạng thái các phase

| Phase | Nội dung | Trạng thái | Ghi chú |
|---|---|---|---|
| M0 | Scaffold project (F01) | Xong | Thư mục, layer, input asset, sprite placeholder, scene Level01, build settings |
| M1 | Player movement & jump feel (F02) | Xong | `PlayerController`; đã test Play mode trong Unity 6000.6.12f1 |
| M2 | Level placeholder + bẫy + kill zone + camera (F03/F04) | Xong | Tilemap 315 tile, Hazard, KillZone, PlayerHealth, camera follow/confiner; smoke test Play mode pass |
| M3 | Player combat + health/respawn (F05/F06) | Chưa làm (tiếp theo) | F06 đã xong phần `PlayerHealth` ở M2; còn `PlayerCombat`, `EnemyHealth`, nối checkpoint/GameManager |
| M4 | Enemy Orc FSM + 2 instance (F07) | Chưa làm | — |
| M5 | Pickups, checkpoint, exit door, GameManager (F08–F10) | Chưa làm | — |
| M6 | HUD, Victory/Restart flow (F11) | Chưa làm | — |
| M7 | Playtest, tune, sửa edge case (F12) | Chưa làm | — |

## Phase gần nhất: M2 — F03/F04 (+ F06 một phần)

- Trạng thái: Xong, đã kiểm tra compile + Play mode smoke test bằng Unity batchmode.
- File đã tạo/sửa:
  - `Assets/_Project/Scripts/Gameplay/Level/Hazard.cs`, `KillZone.cs` (+ `.meta`)
  - `Assets/_Project/Scripts/Core/IDamageable.cs`, `Assets/_Project/Scripts/Gameplay/Player/PlayerHealth.cs` (+ `.meta`)
  - `Assets/_Project/Scripts/Gameplay/Player/PlayerController.cs` (thêm `ResetMovementState`, `ApplyKnockback`)
  - `Assets/_Project/Tilemaps/GroundTile.asset` (+ `.meta`)
  - `Assets/_Project/Scenes/Level01.unity` (Tilemap_Ground, Hazards, KillZone, PlayerHealth, camera bounds/composer)
  - `AGENTS.md`, `PROGRESS.md`, `docs/backlog.md`, `docs/architecture.md`, `docs/decisions.md`, `references/project-state.md`
- Ghi chú: `ProjectVersion.txt` được Unity local nâng lên `6000.6.12f1`. Respawn tạm về vị trí start; checkpoint thật sẽ nối ở M5.
- Đã xoá object tạm M1 (`TestGround`, `TestWall`, `TestCeiling`).

## Bước tiếp theo

1. **M3 — F05/F06**: `PlayerCombat` (AttackPoint + action `Attack`), `PlayerHealth` đã có; thêm `EnemyHealth` và chuẩn bị nối checkpoint/GameManager.
2. Sau đó: M4 (Enemy Orc FSM, prefab, 2 instance), M5, M6, M7.
