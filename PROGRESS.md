# PROGRESS — Hero Escape

> Đọc file này đầu mỗi session. Cập nhật sau mỗi phase/bước lớn. Giữ tối đa 50 dòng.

## Trạng thái các phase

| Phase | Nội dung | Trạng thái | Ghi chú |
|---|---|---|---|
| M0 | Scaffold project (F01) | Xong | Thư mục, layer, input asset, sprite placeholder, scene Level01, build settings |
| M1 | Player movement & jump feel (F02) | Xong | `PlayerController`; đã test Play mode trong Unity 6000.6.12f1 |
| M2 | Level placeholder + bẫy + kill zone + camera (F03/F04) | Xong | Tilemap 315 tile, Hazard, KillZone, PlayerHealth, camera follow/confiner; smoke test Play mode pass |
| M3 | Player combat + health/respawn (F05/F06) | Xong phần M3 (F06 chờ checkpoint/GameManager ở M5) | `PlayerCombat` + `AttackPoint` trong scene, `EnemyHealth`; compile + smoke test Play mode pass |
| M4 | Enemy Orc FSM + 2 instance (F07) | Xong | `EnemyController` FSM, `Enemy.prefab`, 2 instance trong `Level01`; compile + smoke test Play mode pass |
| M5 | Pickups, checkpoint, exit door, GameManager (F08–F10) | Chưa làm (tiếp theo) | Nối `PlayerHealth.SetRespawnPoint` với Checkpoint (hiện respawn tạm về start) |
| M6 | HUD, Victory/Restart flow (F11) | Chưa làm | — |
| M7 | Playtest, tune, sửa edge case (F12) | Chưa làm | — |

## Phase gần nhất: M4 — F07 (`EnemyController`, `Enemy.prefab`, 2 Orc)

- Trạng thái: Xong; đã compile + Play mode smoke test bằng Unity batchmode.
- File đã tạo/sửa:
  - `Assets/_Project/Scripts/Gameplay/Enemy/EnemyController.cs` (+ `.meta`, guid `bbb7a8d3d6b84b4d9fbbff5a1a5dc999`) — FSM `Patrol/Chase/Attack/Hurt/Dead`; raycast mép nền/tường layer Ground; detect player trong `_detectionRange=5` + `_verticalDetectionTolerance=1.5`; attack 1 damage/`_attackCooldown=1`; Hurt 0.2s + knockback 2.5; Dead tắt collider/rb/script + destroy sau 0.3s.
  - `Assets/_Project/Prefabs/Enemy.prefab` (+ `.meta`, guid `d87b0f6e8a5189c8e982afd7f5f7f37a`) — SpriteRenderer Enemy.png, Rigidbody2D Dynamic (gravity 1, Freeze Rotation, Interpolate, Continuous), BoxCollider2D 0.7x1.4, EnemyHealth 3 HP, EnemyController (groundLayer Ground bit 64; `_player` null → tìm theo tag 1 lần trong Awake).
  - `Assets/_Project/Scenes/Level01.unity` — root `Enemies` chứa 2 prefab instance: `Orc_1` (14, 0.8, 0) trên nền B, `Orc_2` (34, 2.8, 0) trên plateau.
  - `docs/backlog.md`, `docs/architecture.md`, `docs/decisions.md`, `references/project-state.md`, `PROGRESS.md`.
- Smoke test đã pass: 2 Orc tuần tra qua lại 5.5s không rơi (Orc_1 nền B, Orc_2 plateau), quay đầu ở mép; Player vào detectionRange → Chase → Attack; Orc đánh 1 HP/cooldown, không trừ liền tù tội, hết cooldown + bất tử đánh tiếp; J trúng Orc → Hurt + knockback nhẹ rồi hồi; 3 đòn → Dead, tắt collider/script, destroy sau ~0.3s, không cản/sát thương nữa; Player chết hồi sinh xa → Orc_2 về Patrol.
- Ghi chú: Orc chưa bị vô hiệu hóa khi Victory (M6 xử lý). Orc_1 tuần tra cả nền B (đi qua vùng gai vì Hazard chỉ ảnh hưởng Player).

## Bước tiếp theo

1. **M5 — F08–F10**: Coin/HealthPickup/KeyPickup, Checkpoint, ExitDoor, `GameManager` (score/key/checkpoint/state/R restart); nối `PlayerHealth.SetRespawnPoint` và Victory để enemy ngừng hoạt động.
2. Sau đó: M6 (HUD/Victory), M7 (playtest/tune).
