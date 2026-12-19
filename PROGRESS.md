# PROGRESS — Hero Escape

> Đọc file này đầu mỗi session. Cập nhật sau mỗi phase/bước lớn. Giữ tối đa 50 dòng.

## Trạng thái các phase

| Phase | Nội dung | Trạng thái | Ghi chú |
|---|---|---|---|
| M0 | Scaffold project (F01) | Xong | Thư mục, layer, input asset, sprite placeholder, scene Level01, build settings |
| M1 | Player movement & jump feel (F02) | Xong | `PlayerController`; đã test Play mode trong Unity 6000.6.12f1 |
| M2 | Level placeholder + bẫy + kill zone + camera (F03/F04) | Xong | Tilemap 315 tile, Hazard, KillZone, PlayerHealth, camera follow/confiner; smoke test Play mode pass |
| M3 | Player combat + health/respawn (F05/F06) | Xong phần M3 (F06 chờ checkpoint/GameManager ở M5) | `PlayerCombat` + `AttackPoint` trong scene, `EnemyHealth`; compile + smoke test Play mode pass |
| M4 | Enemy Orc FSM + 2 instance (F07) | Chưa làm (tiếp theo) | `EnemyHealth` đã sẵn sàng; cần `EnemyController` + `Enemy.prefab` |
| M5 | Pickups, checkpoint, exit door, GameManager (F08–F10) | Chưa làm | Nối `PlayerHealth.SetRespawnPoint` với Checkpoint (hiện respawn tạm về start) |
| M6 | HUD, Victory/Restart flow (F11) | Chưa làm | — |
| M7 | Playtest, tune, sửa edge case (F12) | Chưa làm | — |

## Phase gần nhất: M3 — F05/F06 (`PlayerCombat`, `AttackPoint`, `EnemyHealth`)

- Trạng thái: Xong phần M3; đã kiểm tra compile + Play mode smoke test bằng Unity batchmode.
- File đã tạo/sửa:
  - `Assets/_Project/Scripts/Gameplay/Player/PlayerCombat.cs` (+ `.meta`) — action `Attack` (J), cooldown 0.35s, `OverlapBoxAll` size (1, 0.8) layer Enemy, mirror theo hướng quay, `HashSet<IDamageable>` chống trúng trùng, `TryAttack()`.
  - `Assets/_Project/Scripts/Gameplay/Enemy/EnemyHealth.cs` (+ `.meta`) — max HP 3, `OnDamaged(int,int)`/`OnDied`, flash đỏ 0.1s, không tự destroy, bỏ qua damage khi chết/≤0.
  - `Assets/_Project/Scenes/Level01.unity` — thêm `PlayerCombat` trên Player và child `AttackPoint` local (0.65, 0, 0).
  - `docs/backlog.md`, `docs/architecture.md`, `docs/decisions.md`, `references/project-state.md`, `PROGRESS.md`.
- Smoke test đã pass: phím J gây 1 damage/đòn, 3 đòn chết Orc (HP 3→2→1→0), cooldown chặn spam, Orc sau lưng không trúng, quay trái đánh trúng bên trái, nhiều collider cùng enemy chỉ trừ 1 HP, flash trả màu gốc, event `OnDamaged`/`OnDied` đúng, EnemyHealth không tự hủy.
- Ghi chú: F06 phần checkpoint/GameManager nằm ở M5; hiện respawn về vị trí start. `EnemyHealth` chưa gắn vào object nào trong scene (M4 mới tạo `Enemy.prefab` + 2 Orc).

## Bước tiếp theo

1. **M4 — F07**: `EnemyController` FSM (Patrol/Chase/Attack/Hurt/Dead) subscribe `EnemyHealth.OnDamaged/OnDied`, `Enemy.prefab`, đặt 2 Orc vào `Level01` (Orc 1 quanh x≈14 nền B; Orc 2 trên plateau).
2. Sau đó: M5 (Coin/HealthPickup/KeyPickup/Checkpoint/ExitDoor/GameManager), M6 (HUD/Victory), M7 (playtest/tune).
