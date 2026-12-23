# Backlog — Hero Escape (Vertical Slice MVP)

Cập nhật: 2026-12-23 (M27 refactor kỹ năng Player). Tham chiếu: `docs/GDD.md`, `docs/architecture.md`.

> Vai trò: backlog này là danh sách việc **đã commit** cho đồ án (F-ID). Master plan dài hơi cho bản "professional" nằm ở `docs/roadmap.md` với ID riêng (`PM/CB/EB/WP/SV/UX/AU/AR/CM/IN/TC/QA`); không copy roadmap vào đây để tránh 2 nguồn sự thật.

> **Liên kết chéo F-ID ↔ roadmap ID** (tương đối, nhiều-nhiều; ID roadmap định nghĩa ở `docs/roadmap.md` mục 6):
> - Player/camera: F02→PM-09 · F04→CM-02 · F14→PM-06/CB-04
> - Combat: F05→CB-01 · F06→CB-07 · F17→CB-10 · F18→CB-09/AR-06/CM-05
> - Enemy: F07/F16→EB-01 · F25→EB-08
> - World/level: F03→WP-11 · F08→WP-13 · F09→WP-06 · F10→WP-09 · F15→WP-08/UX-13 · F24→WP-12
> - UI/audio/art: F11/F23→UX-05 · F13→UX-03 · F19→AU-02/AU-05/AU-06 · F20→AR-10/WP-19 · F21→AR-02/AR-03 · F22→AR-07
> - QA: F12→QA-03/QA-04 · Chưa có F-ID: Orc ném đá→EB-02, Victory screen→UX-10

## Tổng quan ưu tiên

| ID | Tính năng | Ưu tiên | Milestone | Trạng thái |
|---|---|---|---|---|
| F01 | Scaffold project & cấu hình nền | P0 | M0 | Xong — đã kiểm tra trong Unity 6000.6.12f1 |
| F02 | Player movement & jump feel | P0 | M1 | Xong — đã test di chuyển/nhảy trong Play mode |
| F03 | Level placeholder + bẫy + kill zone | P0 | M2 | Xong — Tilemap + Hazard + KillZone đã test Play mode |
| F04 | Camera follow & confiner | P0 | M2 | Xong — follow + confiner đã test Play mode |
| F05 | Player combat (cận chiến) | P0 | M3 | Xong, refactor M27 — `PlayerSkillController` + `SkillDataSO` + prefab kỹ năng (J); cần Play test lại |
| F06 | Player health, damage & respawn | P0 | M3/M5 | Xong — `PlayerHealth` + `EnemyHealth`; M5 nối checkpoint/GameManager; smoke test Play mode pass |
| F07 | Enemy Orc (FSM) | P0 | M4 | Xong — `EnemyController` + `Enemy.prefab` + 2 Orc; đã test Play mode |
| F08 | Coin, Health Pickup, Key Pickup | P0 | M5 | Xong — `Coin`/`HealthPickup`/`KeyPickup` + prefab + 10 Coin/1 Health/1 Key; smoke test Play mode pass |
| F09 | Checkpoint | P0 | M5 | Xong — `Checkpoint` đổi màu, respawn start/checkpoint; smoke test Play mode pass |
| F10 | Exit Door & điều kiện thắng | P0 | M5 | Xong logic — `ExitDoor` + `GameManager.Win()`/`OnLockedDoorAttempt`; HUD thông báo làm ở M6 |
| F11 | HUD & Victory/Restart flow | P0 | M6 | Xong — `HUDController` + `HUD Canvas`; smoke test Play mode pass |
| F12 | Playtest, tune số liệu, sửa edge case | P0 | M7 | Xong — bot full màn + 68 check edge case pass (Unity 6000.6.12f1 batchmode); giữ nguyên số liệu, sửa dính tường khi nhảy / trượt cooldown sau respawn / Hazard khi rb ngủ |
| F13 | Pause game (`Esc`) + UI pause/resume | P1 | M8 | Xong — `GameManager` state `Paused`, `Time.timeScale = 0`, khóa Player/Enemy, `Pause Panel` trên HUD; smoke test 27 pass / 0 fail |
| F14 | Bộ 3 kỹ năng combat + cây kỹ năng | P1 | M9 | Xong → mở rộng M27/M29 — 6 kỹ năng data-driven `J/K/L/U/I/O`, panel `Tab` nâng cấp bằng `1–6`; cần Play test lại |
| F15 | Polish màn 1 (nhóm 2a): nhịp độ, địa hình, tutorial, feedback | P1 | M10 | Xong 2a — thêm Orc_3, one-way platform, khu bí mật, tutorial hint, checkpoint/cửa phản hồi; 18 check pass + bot full màn 18.3s |
| F16 | Loại quái thứ 2: Slime nhảy (nhóm 2b) | P1 | M11 | Xong 2b — `SlimeController` (hop/chase, không rơi mép, contact damage), `Slime.prefab` + 2 instance; smoke test 11 pass / 0 fail |
| F17 | Nâng cấp kỹ năng bằng xu (nhóm 2c) | P1 | M12 → M29 | Xong (M29) — nâng từng kỹ năng Lv.1→3, giá 3/6 xu, mỗi cấp +1 damage & -10% cooldown; panel `Tab` dùng phím `1–6`; smoke test 35 pass / 0 fail |
| F18 | Game feel/juice: hit stop, screen shake, particle, damage number (nhóm 1a) | P1 | M13 | Xong 1a — `CameraShake` + `CombatFeedback`, hook vào hit/attack/dash/landing; smoke test 16 pass / 0 fail |
| F19 | SFX + nhạc nền (nhóm 1b) | P1 | M14 | Xong 1b — `AudioManager` tổng hợp 13 SFX + nhạc loop bằng code, hook toàn bộ sự kiện; smoke test 21 pass / 0 fail |
| F20 | Art/parallax/ánh sáng (nhóm 1c) | P1 | M15 | Xong 1c — terrain shading, 3 lớp parallax, decor + đuốc flicker, camera dusk; smoke test 14 pass / 0 fail |
| F21 | Animation procedural cho actor | P1 | M16 | Xong — `ActorAnimation` (squash/stretch/bob/attack punch) trên child `Visual` cho Player/Orc/Slime; smoke test 16 pass / 0 fail |
| F22 | 2D lighting thật cho Level 1 | P2 | M17 | Xong — `Sprite-Lit-Default` cho tilemap/decor, 4 point light ở đuốc, flicker cường độ; smoke test 11 pass / 0 fail |
| F23 | Skill HUD kiểu LoL (ô kỹ năng + cooldown radial) | P1 | M18 | Xong, mở rộng M27 — Skill Bar 6 slot (icon, viền, overlay radial, phím J/K/L/U/I/O) dựng runtime; cần Play test lại |
| F24 | Moving platform cho Level 1 | P2 | M19 | Xong — `MovingPlatform` ping-pong, mang Player cả 2 trục; 2 instance ở hố 1/hố 2; smoke test 18 pass / 0 fail |
| F25 | Thanh máu trên đầu enemy | P1 | M20 | Xong — `EnemyHealthBar` world-space cho Orc/Slime, fill + màu theo HP, ẩn khi chết; smoke test 83 pass / 0 fail (gộp M19+M20) |
| F26 | Orc ném đá (quái tầm xa) | P2 | M22 | Xong — `OrcThrower` windup + `RockProjectile` parabol gây 1 damage; cooldown 2.5s; smoke test 20 pass / 0 fail (gộp M22+M23) |
| F27 | Victory screen (stats + replay) | P1 | M23 | Xong — `Victory Panel` với tiêu đề, xu/số lần chết/thời gian, hint R; `GameManager.DeathCount` |
| F28 | HUD polish (tim máu, màu trạng thái, pulse HP thấp) + bot playtest Level 1 | P1 | M24 | Xong — 12 check pass; bot full màn 13.7s, 0 deaths, maxX 53.19, 7 xu → giữ nguyên số liệu tune |
| F29 | Main Menu + scene flow + fade + settings + pause menu nút | P0/P1 | M25 | Xong — `MainMenu.unity`, `SceneFader`, `GameSettings` (PlayerPrefs), pause 4 nút, Victory `M` về Menu; smoke test 29 pass / 0 fail |
| F30 | Bug bash toàn game + sửa bug | P0 | M26 | Xong — harness Play mode 62 check pass / 0 fail; sửa 4 bug (Slime sau Victory, damage sau Victory, Hazard sau Victory, Esc trong Settings); báo cáo `docs/bugbash-report.md` |

Quy ước: **Must** = bắt buộc cho vertical slice; **Should** = làm sau khi xong MVP nếu còn thời gian; **Could** = nice-to-have; **Won't** = không làm trong đợt này.

---

## Must — Vertical slice

### F01 — Scaffold project & cấu hình nền

- Tạo cấu trúc `Assets/_Project/{Animations,Audio,Input,Materials,Prefabs,Scenes,Scripts/{Core,Gameplay/{Player,Enemy,Level},UI,Utilities},Sprites/Placeholder,Tilemaps}`.
- Thêm layer `Player` (7), `Hazard` (9), `Collectible` (10); giữ `Enemy` (3), `UI` (5), `Ground` (6).
- Tạo `Assets/_Project/Input/PlayerInput.inputactions` với map `Player`: `Move` (A/D, ←/→), `Jump` (Space), `Attack` (J), `RestartLevel` (R).
- Tạo placeholder sprites (hình vuông/chữ nhật màu) cho Player, Enemy, Coin, Key, Health, Ground/Tile, Hazard, ExitDoor, Checkpoint.
- Tạo scene `Assets/_Project/Scenes/Level01.unity`, thêm vào Build Settings; cấu hình Main Camera + CinemachineCamera + Global Light 2D (nếu dùng).
- (Đề xuất) tắt Enter Play Mode Options / Disable Domain Reload.

**Acceptance criteria**
- Given mở project trong Unity, When kiểm tra Project Settings, Then có đủ layer mới và không có lỗi compile.
- Given mở scene `Level01`, When bấm Play, Then scene chạy không lỗi và có Main Camera hiển thị nền.
- Given mở `PlayerInput.inputactions`, When xem map `Player`, Then có đúng 4 action với binding keyboard như trên.

### F02 — Player movement & jump feel

- `PlayerController`: di chuyển ngang bằng `Rigidbody2D.linearVelocity`, giới hạn trong `moveSpeed`.
- Ground check với `groundLayer`; flip sprite theo hướng di chuyển.
- Jump bằng `Space`: chỉ nhảy khi grounded; coyote time 0.1s; jump buffer 0.1s; variable jump height (nhả Space cắt vận tốc lên); gravity rơi nhanh hơn; không double jump.
- Không dùng `Input.GetKey` cũ; dùng action `Move`, `Jump` từ `PlayerInput`.

**Acceptance criteria**
- **Given** Player đứng trên Ground, **When** giữ `D` (hoặc `→`), **Then** Player di chuyển sang phải với tốc độ ~6 units/s và sprite quay phải; tương tự sang trái với `A`/`←` và sprite quay trái.
- **Given** Player đứng trên Ground, **When** bấm `Space`, **Then** Player nhảy lên và không nhảy lần 2 khi đang ở trên không.
- **Given** Player vừa rời mép nền (trong 0.1s), **When** bấm `Space`, **Then** Player vẫn nhảy được (coyote time).
- **Given** Player đang rơi gần chạm đất (trong 0.1s trước khi chạm), **When** bấm `Space` trước khi chạm đất, **Then** khi chạm đất Player tự nhảy (jump buffer).
- **Given** Player nhảy và nhả `Space` ngay lập tức, **When** so sánh với giữ `Space` đến đỉnh, **Then** cú nhảy nhả sớm thấp hơn rõ rệt (variable jump height).
- **Given** Player đang ở trên không, **When** chạm tường/trần, **Then** không bị kẹt hoặc xuyên qua địa hình.

### F03 — Level placeholder + bẫy + kill zone

- Dựng màn `Level01` tuyến tính dài ~60 units bằng Tilemap placeholder (Grid + Tilemap_Ground + TilemapCollider2D + CompositeCollider2D + Rigidbody2D Static) trên layer Ground.
- Bố trí theo thứ tự: start → hố (pit) → gai (Hazard) → Orc 1 → checkpoint giữa màn → khu vực chìa khóa (Orc 2) → Exit Door. Có 8–10 Coin, 1 Health Pickup, 1 Key.
- `Hazard`: chạm Player → gây 1 sát thương (qua `IDamageable`/`PlayerHealth`).
- `KillZone`: trigger dưới đáy màn (hoặc ngưỡng `y`) → Player chết → hồi sinh (kết hợp F06).
- Tile/sàn không có lỗ hổng ngoài ý muốn; camera bounds bao trọn màn.

**Acceptance criteria**
- **Given** bấm Play, **When** di chuyển hết màn từ start tới cửa thoát, **Then** không rơi xuyên nền và không bị kẹt ở các khối Tilemap.
- **Given** Player đứng/chạm vào gai lần đầu, **When** kiểm tra HUD, **Then** HP giảm 1; đứng yên trên gai ≥1s chỉ mất thêm 1 HP mỗi lần hết bất tử (không trừ liên tục mỗi frame).
- **Given** Player rơi xuống hố/kill zone, **When** rơi qua ngưỡng, **Then** Player chết và hồi sinh tại checkpoint gần nhất (hoặc start nếu chưa có).

### F04 — Camera follow & confiner

- Main Camera có `CinemachineBrain`; `CinemachineCamera` target Player với `CinemachineFollow` và `CinemachineConfiner2D` dùng collider `CameraBounds` bao quanh level.
- Ortho size ~5; không rung/parallax trong MVP.

**Acceptance criteria**
- **Given** Player di chuyển trong màn, **When** quan sát Scene/Game view, **Then** camera đi theo Player mượt, Player luôn trong khung hình.
- **Given** Player đi tới sát mép trái/phải/trên/dưới của level, **When** quan sát camera, **Then** camera dừng tại biên confiner, không lộ vùng trống bên ngoài màn.

### F05 — Player combat (cận chiến)

- `PlayerSkillController` (M27): action `Skill1` (J) → `Basic Slash`; `SkillDataSO` cấu hình damage/cooldown/prefab; prefab `BasicSlashSkill` chứa `SkillHitbox` (trigger layer Enemy) gây sát thương qua `IDamageable.TakeDamage(damage, skillPos)`; `HashSet` chống trùng mỗi enemy trong 1 đòn.
- Có flash/feedback đơn giản khi đánh (tùy chọn) và khi trúng enemy (đổi màu sprite enemy ngắn).

**Acceptance criteria**
- **Given** Player đứng cạnh Orc và quay mặt về phía Orc, **When** bấm `J`, **Then** Orc mất 1 HP (sau 3 lần bấm cách nhau ≥0.35s thì Orc chết).
- **Given** Player bấm `J` liên tục trong 0.35s, **When** kiểm tra HP của Orc, **Then** chỉ có 1 đòn gây sát thương (cooldown hoạt động).
- **Given** Player quay mặt ra xa Orc (Orc ở sau lưng ngoài tầm), **When** bấm `J`, **Then** Orc không mất máu.

### F06 — Player health, damage & respawn

- `PlayerHealth` implement `IDamageable`: max HP 5, `TakeDamage(int, Vector2 sourcePosition)`, bất tử 1s + nhấp nháy sprite sau khi trúng đòn, knockback nhẹ ra xa nguồn, `Heal(int)`, event `OnHealthChanged`/`OnDied`.
- Khi HP ≤ 0 hoặc chết do kill zone: hồi sinh tại checkpoint hiện tại (hoặc start), reset vị trí + `linearVelocity = zero`, hồi đầy máu, bất tử 1s; điểm/chìa khóa/checkpoint giữ nguyên.
- `EnemyHealth` implement `IDamageable`: max HP 3, event `OnDamaged`/`OnDied`; không tự destroy (EnemyController xử lý).

**Acceptance criteria**
- **Given** Player đầy máu đứng cạnh Orc, **When** Orc tấn công trúng, **Then** HP giảm 1 và Player bất tử ~1s (các đòn trong thời gian này không trừ máu), sprite nhấp nháy, Player bị đẩy nhẹ ra xa.
- **Given** Player còn 1 HP, **When** nhận thêm 1 sát thương (hoặc rơi xuống kill zone), **Then** Player hồi sinh tại checkpoint gần nhất với HP đầy, vận tốc = 0.
- **Given** Player đã kích hoạt checkpoint và nhặt 2 xu, **When** chết rồi hồi sinh, **Then** vẫn ở checkpoint đó và điểm vẫn là 2.
- **Given** Player chết giữa không trung khi đang bay lên, **When** hồi sinh, **Then** Player đứng yên tại checkpoint, không tiếp tục bay theo vận tốc cũ.

### F07 — Enemy Orc (FSM)

- `EnemyController` với state `Patrol`, `Chase`, `Attack`, `Hurt`, `Dead`; config: `patrolSpeed=2`, `chaseSpeed=3`, `detectionRange=5`, `attackRange=1.2`, `attackDamage=1`, `attackCooldown=1`, layer Ground/Player.
- Patrol qua lại, quay đầu ở mép nền/tường (không rơi khỏi nền).
- Chase khi phát hiện Player còn sống trong `detectionRange`; trở về Patrol khi mất target (Player chết hoặc quá xa).
- Attack khi trong `attackRange`, gây 1 sát thương lên `PlayerHealth` theo cooldown; Hurt khi trúng đòn (dừng ngắn + knockback nhẹ); Dead khi HP = 0 (tắt collider/script, destroy ngay hoặc sau 0.3s).
- Tạo `Enemy.prefab`; đặt 2 instance trong `Level01`.

**Acceptance criteria**
- **Given** Player ở xa ngoài `detectionRange`, **When** quan sát Orc, **Then** Orc đi tuần tra qua lại và không rơi khỏi mép nền.
- **Given** Player đi vào trong `detectionRange` của Orc (cùng khu vực), **When** quan sát, **Then** Orc chuyển sang đuổi theo Player.
- **Given** Orc ở trong `attackRange` của Player, **When** hết cooldown tấn công, **Then** Player mất 1 HP (nếu không bất tử) và Orc không gây sát thương liên tục mỗi frame.
- **Given** Orc bị đánh 3 lần, **When** HP về 0, **Then** Orc chết/biến mất, không còn gây sát thương hay cản Player.
- **Given** Player chết và hồi sinh xa Orc, **When** Orc không còn thấy Player, **Then** Orc quay về Patrol.

### F08 — Coin, Health Pickup, Key Pickup

- `Coin`: trigger với Player → `GameManager.AddScore(1)`, biến mất; mỗi xu chỉ cộng 1 lần.
- `HealthPickup`: trigger với Player → nếu HP < max thì hồi +1 HP (không vượt max) và biến mất; nếu HP đầy thì giữ nguyên, không biến mất `[ASSUMPTION]`.
- `KeyPickup`: trigger với Player → `GameManager.CollectKey()`, biến mất.
- Tạo prefab cho 3 loại; đặt 8–10 Coin, 1 Health Pickup, 1 Key trong màn.

**Acceptance criteria**
- **Given** Player chạm Coin, **When** quan sát HUD, **Then** điểm tăng 1 và Coin biến mất; đi qua lại không cộng thêm.
- **Given** Player mất 1 HP, **When** chạm Health Pickup, **Then** HP tăng 1 và pickup biến mất; **Given** HP đang đầy, **When** chạm pickup, **Then** pickup vẫn còn và HP không đổi.
- **Given** Player chưa có chìa khóa, **When** chạm Key Pickup, **Then** Key biến mất và HUD báo đã có chìa khóa.

### F09 — Checkpoint

- `Checkpoint`: trigger với Player → cập nhật `GameManager.CurrentRespawnPoint = transform.position`; đổi màu sprite để báo đã kích hoạt.
- Trước khi chạm checkpoint nào, điểm hồi sinh là vị trí start của Player.

**Acceptance criteria**
- **Given** Player bắt đầu màn và chưa chạm checkpoint, **When** Player chết, **Then** hồi sinh ở vị trí start.
- **Given** Player chạm Checkpoint, **When** quan sát, **Then** checkpoint đổi màu; sau đó chết, **Then** hồi sinh tại checkpoint đó.
- **Given** Player đã kích hoạt checkpoint, **When** đi qua lại checkpoint lần nữa, **Then** không có lỗi và điểm hồi sinh vẫn đúng.

### F10 — Exit Door & điều kiện thắng

- `ExitDoor`: trigger/collider với Player:
  - Chưa có chìa khóa → hiện thông báo "Cần chìa khóa!" trên HUD, không thắng.
  - Đã có chìa khóa → gọi `GameManager.Win()` → chuyển state `Victory`.
- Đặt Exit Door ở cuối màn sau khu vực chìa khóa.

**Acceptance criteria**
- **Given** Player chưa nhặt chìa khóa, **When** chạm Exit Door, **Then** game không thắng và HUD hiện thông báo cần chìa khóa.
- **Given** Player đã nhặt chìa khóa, **When** chạm Exit Door, **Then** game chuyển sang Victory và HUD hiện thông báo thắng + hướng dẫn `R` để chơi lại.

### F11 — HUD & Victory/Restart flow

- Canvas (Screen Space - Overlay) với `HUDController`: hiển thị HP (`HP: current/max` hoặc trái tim), Score (`Coins: n`), trạng thái Key; text thông báo (Victory / cần chìa khóa / hướng dẫn `R`).
- Subscribe event của `PlayerHealth` và `GameManager`; unsubscribe đúng vòng đời; cập nhật giá trị ban đầu khi `Start`.
- State `Victory`: Player không di chuyển/đánh được nữa; enemy ngừng hoạt động; bấm `R` → reload scene `Level01` và mọi state reset (HP, score, key, checkpoint, enemy, coin).

**Acceptance criteria**
- **Given** bắt đầu màn, **When** quan sát HUD, **Then** hiển thị HP 5/5, Coins 0, Key chưa có.
- **Given** HP/điểm/key thay đổi, **When** nhặt đồ/nhận damage/hồi máu, **Then** HUD cập nhật ngay lập tức.
- **Given** game đang ở Victory, **When** bấm `R`, **Then** scene reload về trạng thái ban đầu (HP đầy, Coins 0, Key chưa có, enemy và coin xuất hiện lại), chơi lại được ngay.
- **Given** game đang ở Victory, **When** bấm `A/D/Space/J`, **Then** Player không di chuyển, không nhảy, không đánh.

### F12 — Playtest, tune số liệu, sửa edge case

- Chơi thử toàn màn nhiều lần: điều chỉnh `moveSpeed`, `jumpForce`, gravity, coyote/buffer, knockback, tầm đánh, detection/attack range, số lượng/máu quái cho đến khi cảm giác chơi ổn và màn hoàn thành được trong ~1–3 phút.
- Kiểm tra các edge case: spam Space/J/R, chết khi đang tấn công/nhảy, pause không có, chết sát mép, nhiều enemy cùng lúc, nhặt pickup khi HP đầy, chạm cửa không có key.
- Sửa hết lỗi phát hiện; không còn `Debug.Log` rác (hoặc bọc `#if UNITY_EDITOR`).

**Acceptance criteria**
- **Given** người chơi mới chưa biết game, **When** chơi màn `Level01`, **Then** có thể hoàn thành màn mà không gặp blocker/kẹt/xuyên tường.
- **Given** các edge case ở trên, **When** thao tác, **Then** không có NullReferenceException, không có lỗi logic nghiêm trọng (Player kẹt bất động, enemy bất tử, HUD sai).
- **Given** hoàn thành F01–F11, **When** kiểm tra, **Then** `Console` không có lỗi đỏ khi chạy hết luồng thắng và luồng chết/hồi sinh.

---

## Should — sau khi xong vertical slice

- ~~Pause game (`Esc`) + UI pause/resume.~~ **Xong (F13/M8)** — `GameManager.TogglePause()`, `Pause Panel` hiện "TẠM DỪNG / Nhấn Esc để tiếp tục"; `R` trong lúc pause vẫn reload và reset `Time.timeScale`.
- ~~Bộ 3 kỹ năng combat + cây kỹ năng.~~ **Xong (F14/M9), mở rộng (M27)** — 6 kỹ năng data-driven `J/K/L/U/I/O`; `Skill Panel` mở bằng `Tab`, HUD hiện cooldown 6 ô.
- ~~Animation đơn giản (squash/stretch hoặc Animator Idle/Run/Jump/Fall/Attack).~~ **Xong (F21/M16)** — `ActorAnimation` procedural: squash/stretch, run bob, attack punch, landing squash trên child `Visual`. Animator/sprite sheet vẫn là hướng nâng cấp sau.
- ~~Âm thanh: SFX nhảy, đánh, trúng đòn, nhặt xu, chìa khóa, thắng/thua; nhạc nền.~~ **Xong (F19/M14)** — `AudioManager` tổng hợp procedural 13 SFX + nhạc loop; pause/resume theo game state.
- Gamepad support (bind thêm trong `PlayerInput.inputactions`).
- One-way platform (**đã làm ở F15**) + moving platform (**đã làm ở F24/M19**).
- ~~Loại quái thứ 2~~ **Xong 2b (F16/M11): Slime nhảy**; ~~nâng cấp kỹ năng bằng xu~~ **Xong 2c (F17/M12), nối lại M29** cho 6 kỹ năng data-driven: panel Tab nâng bằng phím 1–6. Orc ném đá đã xong (M22).
- ~~Screen shake/hit stop/particle hit feedback.~~ **Xong (F18/M13)** — `CameraShake` + `CombatFeedback` (hit stop, shake, particle, damage number, slash, dash trail, landing dust).
- Main Menu + chuyển scene nhiều màn.
- Quái tầm xa (Orc ném đá) → `EB-02` trong roadmap; Slime nhảy đã xong (F16/M11).
- ~~HUD trực quan~~ **Một phần (F23/M18 → M27)**: skill bar kiểu LoL 6 ô (icon, viền, cooldown radial, phím); icon trái tim/font pixel vẫn để ngỏ.
- Thiết kế màn đẹp hơn với pixel art/tileset thay placeholder.

## Could — nice-to-have

- Save/load tiến trình, high score.
- Nhiều màn chơi, boss đơn giản.
- Settings (âm lượng, phím), remapping.
- ~~Parallax background~~ **Xong (F20/M15)**; ~~2D lighting thực sự~~ **Xong (F22/M17)** — tilemap/decor dùng `Sprite-Lit-Default` + 4 point light ở đuốc.
- Mobile touch controls.
- Object pool cho projectile/particle.

## Won't — không làm trong đợt này

- Nhặt/thay đổi vũ khí.
- Hệ thống RPG, nâng cấp chỉ số (bộ 6 kỹ năng data-driven đã có ở M27).
- Cốt truyện dài, hội thoại, cắt cảnh.
- Multiplayer, online leaderboard, analytics.
- Build phát hành chính thức/multi-platform (chỉ cân nhắc sau khi xong đồ án).
