# Trạng thái project Hero-Escape (snapshot)

Cập nhật lần cuối: 2026-12-19 (sau khi hoàn thành **M6 — F11**: `HUDController` + `HUD Canvas` trong `Level01`, smoke test Play mode pass).

## 1. Trạng thái tổng quan

Project đã dựng nền **M0 + M1 + M2 + M3 + M4 + M5 + M6** theo `docs/GDD.md`, `docs/architecture.md`, `docs/backlog.md`. Đã compile và **Play mode smoke test** thành công bằng Unity `6000.6.12f1` batchmode (di chuyển/nhảy, hazard, kill zone respawn, camera follow + confiner, đánh J, cooldown, hướng đánh, dedup collider, EnemyHealth + flash/event, Orc patrol không rơi mép, Chase/Attack theo cooldown, Hurt/knockback, Dead + destroy, mất target về Patrol, M5: coin/health/key pickup, checkpoint đổi màu + respawn, ExitDoor khóa/cần key, Victory khóa player + enemy, R reload reset toàn bộ state, M6: HUD ban đầu HP 5/5/Coins 0/Key No, cập nhật score/key/HP khi có event, thông báo "Cần chìa khóa!" tự ẩn sau 2s, Victory hiện "VICTORY!" vĩnh viễn, hint R, reload HUD reset đúng).

`Assets/` hiện có:

- `Assets/Settings/` (giữ lại): URP 2D assets, Input System settings, project-wide actions, scene template. **Không xoá** `InputSystem.inputsettings.asset` và `InputSystem_Actions.inputactions` vì `EditorBuildSettings.m_configObjects` tham chiếu tới.
- `Assets/_Project/`:
  - `Animations/`, `Audio/`, `Materials/` — thư mục trống (có `.gitkeep` + `.meta`). `Prefabs/`:
    - `Enemy.prefab` (guid `d87b0f6e8a5189c8e982afd7f5f7f37a`): layer 3 Enemy, tag Enemy; `SpriteRenderer` (Enemy.png, material mặc định như Player), `Rigidbody2D` Dynamic (gravity 1, Freeze Rotation, Interpolate, Continuous), `BoxCollider2D` 0.7x1.4, `EnemyHealth` (3 HP, `_spriteRenderer` gán), `EnemyController` (`_enemyHealth`, `_rigidbody`, `_bodyCollider`, `_spriteRenderer` gán; `_player` để null fallback tag; `_groundLayer` = Ground bit 64).
    - `Coin.prefab` (guid `7daa85534a29273baa034b03ceabce93`): layer 10 Collectible, `SpriteRenderer` Coin.png, `CircleCollider2D` trigger radius 0.35, `Coin` (`_scoreValue=1`).
    - `HealthPickup.prefab` (guid `abd7d95043831605083d58340d97ec8c`): layer 10, `SpriteRenderer` HealthPickup.png, `CircleCollider2D` trigger radius 0.35, `HealthPickup` (`_healAmount=1`).
    - `KeyPickup.prefab` (guid `0a8d67f4298417c1faa8f9093d79055f`): layer 10, `SpriteRenderer` Key.png, `CircleCollider2D` trigger radius 0.35, `KeyPickup`.
  - `Input/PlayerInput.inputactions` (guid `aad25503fe9c42a084a8878c9466ee20`) — action map `Player`: `Move` (WASD/Arrows, Vector2), `Jump` (Space), `Attack` (J), `RestartLevel` (R); keyboard-only; control scheme `Keyboard&Mouse`.
  - `Tilemaps/GroundTile.asset` (+ `.meta`, guid `f80cb0d7744cc5c2fba614e622447dc8`) — `Tile` asset dùng sprite `GroundTile.png`, color trắng, `colliderType = Grid`.
  - `Scenes/Level01.unity` (guid `3e1b1f90c5d34b91971efd331b9f21dc`) — scene chính (đã có trong Build Settings), hiện có:
    - `Main Camera` (ortho size 5, URP Additional Camera Data, CinemachineBrain, AudioListener).
    - `Global Light 2D`.
    - `CameraBounds` (PolygonCollider2D trigger, path `(-8,-5) (58,-5) (58,8) (-8,8)`).
    - `CinemachineCamera` (ortho size 5, target = Player; `CinemachinePositionComposer` Damping 0.6, DeadZone/HardLimits/Lookahead **tắt**; `CinemachineConfiner2D` dùng `CameraBounds`).
    - `Grid` (cellSize 1x1x0) → child `Tilemap_Ground` (layer 6, tag `Ground`): `Tilemap` (315 tile), `TilemapRenderer` (sortingOrder -10), `TilemapCollider2D` (`compositeOperation = Merge`), `CompositeCollider2D` (geometryType Polygons, generationType Synchronous, 4 paths), `Rigidbody2D` (Static).
      - Layout (cell x phủ world `[x, x+1]`, cell y phủ `[y, y+1]`; terrain đặc từ y=-5 lên mặt trên):
        - Start: cols -8..1, mặt trên y=0 (tường trái col -8 cao tới y=5).
        - Hố 1: cols 2..4 (world x[2..5]), rộng 3.
        - Nền B: cols 5..17, mặt trên y=0 (gai ở world x[8..10]; Orc_1 đặt tại (14, 0.8)).
        - Hố 2: cols 18..20 (x[18..21]), rộng 3.
        - Nền C: cols 21..27 mặt trên y=0 (chỗ checkpoint giữa màn sau này quanh x≈24); bậc cols 28..29 mặt trên y=1; plateau cols 30..38 mặt trên y=2 (khu chìa khóa + Orc_2 tại (34, 2.8)).
        - Hố 3: cols 39..41 (x[39..42]), rộng 3 (rơi từ plateau xuống nền D).
        - Nền D: cols 42..57 mặt trên y=0 (tường phải col 57 cao tới y=5; chỗ Exit Door sau này quanh x≈50–52).
    - `Hazards` (root) → `Spike_1` world (8.5, 0.25), `Spike_2` world (9.5, 0.25): layer 9 Hazard, scale (1, 0.5, 1), `SpriteRenderer` HazardSpikes.png sortingOrder 1, `BoxCollider2D` size 1x1 **trigger**, `Hazard` (`_damage = 1`). Phủ world x[8..10], y[0..0.5].
    - `KillZone` world (25, -6.5), layer 0: `BoxCollider2D` size (70, 2) **trigger** (world x[-10..60], y[-7.5..-5.5]), script `KillZone`.
    - `Player` (layer 7, tag `Player`, position (-4, 0.8, 0)): `SpriteRenderer` (Player.png, flipX), `Rigidbody2D` (Dynamic, gravityScale 3, Freeze Rotation Z, Interpolate, Continuous), `BoxCollider2D` (0.7x1.4), `PlayerInput` (Invoke C# Events, Default Map `Player`, Default Scheme `Keyboard&Mouse`), `PlayerController` (groundCheck = `GroundCheck`, groundLayer = Ground bit 64, tham chiếu PlayerInput + SpriteRenderer), `PlayerHealth` (`_maxHealth=5`, invuln 1s, respawn invuln 1s, flash 0.1s, knockback ngang 6/dọc 4, control lock 0.15s, `_spriteRenderer` đã gán), `PlayerCombat` (`_attackPoint` = child `AttackPoint`, `_attackSize=(1, 0.8)`, `_attackDamage=1`, `_attackCooldown=0.35`, `_enemyLayer` = Enemy bit 8, `_playerInput`, `_playerController` đã gán). Children: `GroundCheck` local (0,-0.72,0), `AttackPoint` local (0.65, 0, 0).
    - `Enemies` (root) chứa 2 prefab instance `Enemy.prefab`: `Orc_1` tại world (14, 0.8, 0) trên nền B, `Orc_2` tại world (34, 2.8, 0) trên plateau.
    - `GameManager` (root, (0,0,0)): `GameManager`, đã gán `_playerHealth`, `_playerController`, `_playerCombat`, `_playerInput`.
    - `Checkpoint` (root, (24, 1, 0)): `SpriteRenderer` Checkpoint.png, `BoxCollider2D` size 1x2 trigger, `Checkpoint` (`_spriteRenderer` gán, `_activatedColor` 0.35/1/0.45).
    - `ExitDoor` (root, (50, 1, 0)): `SpriteRenderer` ExitDoor.png, `BoxCollider2D` size 1x2 trigger, `ExitDoor`.
    - `Pickups` (root, (0,0,0)) chứa 12 prefab instance: `Coin_1..Coin_10` (Coin.prefab) tại (-1,1), (3.5,2.2), (6.8,1), (11.2,1), (19.5,2.2), (22.2,1), (28.5,1.8), (31.8,2.8), (35.8,2.8), (45,1); `HealthPickup` tại (16,1); `KeyPickup` tại (37.2,2.8).
    - `HUD Canvas` (root, (0,0,0)): `Canvas` Screen Space Overlay, `CanvasScaler` Scale With Screen Size 1920x1080 match 0.5, `GraphicRaycaster`, `HUDController` (đã gán `_playerHealth` → Player, `_gameManager` → GameManager, đủ 5 Text; message "Cần chìa khóa!"/`VICTORY!`, hint "Nhấn R để chơi lại", `_messageDuration=2`). 5 child `Text` (legacy `UnityEngine.UI.Text`, font built-in `LegacyRuntime.ttf`, `Shadow`, raycastTarget off): `Health Text` (góc trên trái, `HP: 5/5`), `Score Text` (`Coins: 0`), `Key Text` (`Key: No`), `Message Text` (giữa, rỗng), `Hint Text` (dưới cùng).
    - Không còn object tạm `TestGround`/`TestWall`/`TestCeiling`.
  - `Scripts/`:
    - `Core/IDamageable.cs` (guid `353e86ffc49b42b2b3b360b66566768a`): `void TakeDamage(int damageAmount, Vector2 sourcePosition)`.
    - `Gameplay/Player/PlayerController.cs` (guid `f21d67b515b34ba4bdfbaf719303810e`): `Move`/`Jump` qua PlayerInput events, move ngang `linearVelocity`, ground check `OverlapBox`, flip, coyote 0.1s, jump buffer 0.1s, variable jump (cut 0.5), gravity 3 lên / 4.5 rơi, không double jump; public `IsGrounded`, `IsFacingRight`, `FacingDirection`, `ResetMovementState()`, `ApplyKnockback(Vector2 velocity, float horizontalControlLockDuration)` (khóa điều khiển ngang tạm thời).
    - `Gameplay/Player/PlayerHealth.cs` (guid `24724ddf15d0409cb6b75d2d0ad34042`): `IDamageable`, event `OnHealthChanged(int current, int max)` / `OnDied`, `CurrentHealth`, `MaxHealth`, `IsDead`, `IsInvulnerable`, `TakeDamage` (invuln 1s, blink sprite mỗi 0.1s, knockback), `Heal`, `Kill`, `SetRespawnPoint(Vector3)`, `Respawn(Vector3)` (hiện respawn ngay lập tức, reset velocity + movement state + đầy máu + invuln 1s). Hiện `_respawnPosition` khởi tạo = vị trí start Player; checkpoint/GameManager sẽ nối ở M5.
    - `Gameplay/Player/PlayerCombat.cs` (guid `99211863fc9b4c5e89c78c83bd7b83f1`): subscribe action `Attack` (J) trong `OnEnable`/`OnDisable`; `TryAttack()` public, cooldown 0.35s, `OverlapBoxAll` size (1, 0.8) tại `AttackPoint` mirror theo `PlayerController.FacingDirection` trên layer Enemy, `GetComponentInParent<IDamageable>()` + `HashSet<IDamageable>` chống trúng trùng, gọi `TakeDamage(1, playerPos)`.
    - `Gameplay/Enemy/EnemyHealth.cs` (guid `909b1ded7f3c4e2eaf4b44d157767ccf`): `IDamageable`, `_maxHealth=3`, `CurrentHealth`, `MaxHealth`, `IsDead`, events `OnDamaged(int current, int max)` / `OnDied`; `TakeDamage` bỏ qua khi chết/≤0, flash màu đỏ 0.1s rồi trả màu gốc, không tự destroy.
    - `Gameplay/Enemy/EnemyController.cs` (guid `bbb7a8d3d6b84b4d9fbbff5a1a5dc999`): FSM enum `EnemyState` (`Patrol`, `Chase`, `Attack`, `Hurt`, `Dead`), public `CurrentState`; `_patrolSpeed=2`, `_chaseSpeed=3`, `_detectionRange=5`, `_verticalDetectionTolerance=1.5`, `_attackRange=1.2`, `_attackDamage=1`, `_attackCooldown=1`, `_hurtDuration=0.2`, `_hurtKnockbackSpeed=2.5`, `_deadDestroyDelay=0.3`, `_edgeLookAhead=0.15`, `_groundCheckDepth=0.3`, `_wallCheckDistance=0.08`; raycast ngang/xuống layer Ground để tránh tường/mép; subscribe `EnemyHealth.OnDamaged/OnDied` trong `OnEnable`/`OnDisable`; Attack gọi `PlayerHealth.TakeDamage(1, transform.position)`; Dead tắt collider/rb (`simulated=false`)/script + `Destroy(gameObject, 0.3s)`; tìm Player 1 lần trong `Awake` theo tag nếu `_player` null.
    - `Gameplay/Level/Hazard.cs` (guid `6d3b12f9a2be490a8642f5a14f5406a4`): `OnTriggerStay2D` với collider tag `Player` → `PlayerHealth.TakeDamage(_damage, transform.position)`.
    - `Gameplay/Level/KillZone.cs` (guid `85585ff10c924dccb9b74d0d19cc2c0c`): `OnTriggerEnter2D` với Player → `PlayerHealth.Kill()`.
    - `Core/GameManager.cs` (guid `0e8869586b0e4cc0b207cdccb61929f8`): singleton reset trong `OnDestroy`; enum `GameState { Playing, Victory }`; `CurrentState`, `Score`, `HasKey`, `CurrentRespawnPoint`; events `OnScoreChanged(int)`, `OnKeyChanged(bool)`, `OnStateChanged(GameState)`, `OnVictory`, `OnLockedDoorAttempt`; API `AddScore(int)`, `CollectKey()`, `SetCheckpoint(Vector3)` (cập nhật `PlayerHealth.SetRespawnPoint`), `NotifyLockedDoorAttempt()`, `Win()` (khóa velocity + disable `PlayerController`/`PlayerCombat`; zero velocity ngang + disable mọi `EnemyController`), `RestartLevel()`; `Start` set respawn về vị trí start Player, subscribe action `RestartLevel` (R) từ `PlayerInput` (unsubscribe trong `OnDestroy`), R reload luôn được phép.
    - `Gameplay/Level/Coin.cs` (guid `09abd667218540e191e8991329a1411b`): `OnTriggerEnter2D` Player, cờ `_collected`, `GameManager.AddScore(_scoreValue)`, destroy.
    - `Gameplay/Level/HealthPickup.cs` (guid `6d8abf32c267479e871246a2a4d0368d`): `OnTriggerEnter2D`/`OnTriggerStay2D` Player, chỉ hồi `_healAmount=1` và destroy khi `CurrentHealth < MaxHealth`, giữ nguyên khi HP đầy.
    - `Gameplay/Level/KeyPickup.cs` (guid `a83a56cd5c6d467ea3c90b23750e667c`): `OnTriggerEnter2D` Player → `GameManager.CollectKey()`, destroy.
    - `Gameplay/Level/Checkpoint.cs` (guid `eb3b9d2b2912415e9f25a9ac53cc8262`): `OnTriggerEnter2D` Player lần đầu → `GameManager.SetCheckpoint(transform.position)`, đổi màu sprite sang `_activatedColor`.
    - `Gameplay/Level/ExitDoor.cs` (guid `7a31e67c40944cc185210c85d665eb16`): `OnTriggerEnter2D` Player → nếu `HasKey` gọi `Win()`, nếu không gọi `NotifyLockedDoorAttempt()`.
    - `UI/HUDController.cs` (guid `5c1e7a9b3d4f46a2b8c0d1e2f3a4b5c6`): refs `_playerHealth`, `_gameManager`, 5 `Text` (`_healthText`, `_scoreText`, `_keyText`, `_messageText`, `_hintText`), cấu hình message/hint/duration; subscribe/unsubscribe trong `OnEnable`/`OnDisable` (cờ `_subscribed`), `Start` refresh toàn bộ + set hint; `Update` tự ẩn message hết hạn; `OnLockedDoorAttempt` hiện "Cần chìa khóa!" 2s; `OnVictory`/`OnStateChanged(Victory)` hiện "VICTORY!" vĩnh viễn.
    - `Utilities/` — trống.
  - `Sprites/Placeholder/` — placeholder PNG 16 PPU, spriteMode Single: `Player.png` (16x24), `Enemy.png` (16x24), `Coin.png`, `Key.png`, `HealthPickup.png`, `GroundTile.png`, `HazardSpikes.png` (16x16), `ExitDoor.png`, `Checkpoint.png` (16x32).
- `EditorBuildSettings.asset`: `m_Scenes` chứa `Assets/_Project/Scenes/Level01.unity`.

Chưa có: `Player.prefab`, audio, tests cố định trong repo. Project chưa import TMP Essentials (HUD dùng legacy Text).

## 2. Project settings hiện tại

- Unity: `6000.6.12f1` (Unity local nâng `ProjectVersion.txt` từ 6000.6.11f1 khi mở/verify); packages: URP 2D 17.6.0, Input System 1.20.1, Cinemachine 6.6.0, 2D Tilemap + Extras, 2D Animation/Aseprite, UGUI 2.6.0, Test Framework 1.8.0, Timeline, Visual Scripting…
- `TagManager.asset` layers: 0 Default, 1 TransparentFX, 2 Ignore Raycast, **3 Enemy**, 4 Water, **5 UI**, **6 Ground**, **7 Player**, 8 trống, **9 Hazard**, **10 Collectible**; còn lại trống. Tags: `Enemy`, `Ground` (tag `Player` built-in). Sorting layer chỉ có `Default`.
- `Physics2DSettings.asset`: gravity `(0, -9.81)`, Simulation Mode FixedUpdate, `QueriesHitTriggers = 1`, `QueriesStartInColliders = 1`, `AutoSyncTransforms = 0`.
- `EditorSettings.asset`: `m_SerializationMode: 2` (Force Text); **Enter Play Mode Options đã tắt** (`m_EnterPlayModeOptionsEnabled: 0`) → domain reload bình thường khi bấm Play.
- `InputSystem.inputsettings.asset`: `m_UpdateMode: 1`, `m_EditorInputBehaviorInPlayMode: 0` (PointersAndKeyboardsRespectGameViewFocus — bình thường khi chơi trong Editor có focus Game view; khi test batchmode phải tạm override trong bộ test rồi khôi phục).
- C#: không namespace, **không có asmdef** → script runtime vào `Assembly-CSharp`; script dùng `UnityEditor` phải đặt trong thư mục `Editor/` (không để lại script tạm).
- Git: nhánh `main`, remote `origin`. `.gitattributes` có Git LFS cho file nhị phân (trong đó `*.png`); môi trường agent không có `git-lfs`. Không tự commit/push khi user chưa yêu cầu.
- Máy local có Unity Editor tại `/home/phatlatruong/Unity/Hub/Editor/6000.6.12f1/Editor/Unity`; có thể chạy batchmode `-executeMethod` để compile/validate/playmode smoke test (nhớ xoá script tạm sau khi dùng).

## 3. Việc cần làm tiếp theo (theo `docs/backlog.md`)

1. **M7 — F12**: playtest & tune (movement, combat, enemy, level), rà edge case (spam Space/J/R, chết khi đang nhảy/đánh, chết sát mép, nhiều enemy, pickup khi HP đầy, cửa khóa), dọn log; cập nhật số liệu nếu cần.

Lưu ý khi làm tiếp:

- HUD dùng `UnityEngine.UI.Text` (legacy) + font built-in `LegacyRuntime.ttf`, `HUD Canvas` Screen Space Overlay; nếu đổi sang TMP/TextMeshPro phải import TMP Essentials trước. Không có EventSystem/UI input module vì HUD không có button; thêm click UI sau này phải dùng `InputSystemUIInputModule`.

- `Player` chưa có prefab; `PlayerCombat` đã có trong scene (không phải prefab). Khi tạo `Player.prefab` sau này nhớ giữ `AttackPoint` + các reference `PlayerCombat`.
- Victory (M5) đã khóa Player/Enemy trong `GameManager.Win()`; Orc_1 vẫn tuần tra cả nền B (đi qua vùng gai vì Hazard chỉ ảnh hưởng Player).
- Smoke test M5 xác nhận: Coin +1 đúng 1 lần & biến mất; HealthPickup giữ nguyên khi HP đầy, hồi +1 & biến mất khi mất HP; Checkpoint đổi màu, respawn trước checkpoint = start, sau checkpoint = checkpoint, giữ score/key, velocity=0; ExitDoor chưa key không thắng + `OnLockedDoorAttempt`, có key → Victory + khóa player/enemy; phím R (keyboard test device) reload scene reset HP 5/score 0/key false/12 pickup/checkpoint màu gốc/enemy active. Khi test input batchmode phải tạm đặt `editorInputBehaviorInPlayMode = AllDeviceInputAlwaysGoesToGameView` + `backgroundBehavior = IgnoreFocus` và dùng keyboard thiết bị test riêng (đã xoá harness tạm, nhớ khôi phục settings sau khi test).
- Camera đã target Player + confiner khít `CameraBounds` `x[-8..58], y[-5..8]`; nếu thay đổi kích thước level phải cập nhật cả tilemap và `CameraBounds` + `KillZone`.
- `PlayerController` khóa ghi đè vận tốc ngang khi `ApplyKnockback`; knockback từ enemy cũng nên gọi `PlayerHealth.TakeDamage` (tự gọi `ApplyKnockback`).
- `PlayerHealth.Respawn` về `_respawnPosition`; `GameManager.Start` set điểm start, `GameManager.SetCheckpoint` gọi `SetRespawnPoint` khi Player chạm Checkpoint. Nếu thêm checkpoint khác trong tương lai cần xử lý chỉ checkpoint gần nhất/mới nhất (hiện MVP chỉ 1 checkpoint, mỗi Checkpoint chỉ kích hoạt 1 lần).
- `GameManager` lấy `PlayerInput` từ Player để nghe action `RestartLevel`; nếu đổi cấu trúc Player/Input nhớ giữ reference `_playerInput` trong scene.
- `Hazard` dùng trigger + `OnTriggerStay2D`; đứng trên gai liên tục sẽ mất 1 HP mỗi lần hết bất tử 1s (đúng acceptance F03).
- Các sprite placeholder dùng PPU 16, pivot center (0.5, 0.5), filter Point.
- `references/platformer-blueprint.md` chỉ là gợi ý thiết kế; nguồn sự thật cho yêu cầu là `docs/GDD.md`, `docs/architecture.md`, `docs/backlog.md`.
