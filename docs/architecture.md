# Architecture — Hero Escape (Vertical Slice MVP)

Tài liệu phân tích hệ thống cho bản MVP. Tham chiếu yêu cầu: `docs/GDD.md`, `docs/backlog.md`.

## 1. Bối cảnh kỹ thuật

- **Unity**: 6000.6.12f1, URP 2D 17.6.0 (đã cấu hình trong `Assets/Settings/`, giữ nguyên).
- **Packages dùng trong MVP**: New Input System 1.20.1, Cinemachine 6.6.0, 2D Tilemap + Tilemap Extras, 2D Sprite, UGUI (HUD); không cần thêm package mới.
- **Scene**: 1 scene `Assets/_Project/Scenes/Level01.unity` (đưa vào Build Settings).
- **C#**: không namespace, không asmdef (giữ đơn giản, script vào `Assembly-CSharp`); script runtime đặt trong `Assets/_Project/Scripts/...`.
- **Domain Reload**: `ProjectSettings/EditorSettings.asset` đã **tắt** `Enter Play Mode Options` từ M0 → domain reload bình thường khi bấm Play. Dù vậy `GameManager` vẫn tự reset static trong `Awake`/`OnDestroy` cho an toàn.
- **Art placeholder**: sprite hình khối màu tạo bằng texture nhỏ/`SpriteRenderer` + `color`; 1 tile = 1 unit; PPU nhất quán (đề xuất 16 hoặc 32 tùy kích thước texture placeholder).
- **Không dùng**: Animator/Animation, Audio, ScriptableObject phức tạp, object pool (số lượng object nhỏ) trong MVP.

## 2. Sơ đồ hệ thống

```text
Keyboard (New Input System, PlayerInput - Invoke C# Events)
        │
        ▼
PlayerController (move/jump/coyote/buffer/variable jump) ──► Rigidbody2D + Ground LayerMask
        │
        ├──► PlayerAnimationController (flip sprite, flash màu khi bất tử) [có Animator]
        │
        ├──► PlayerSkillController (6 skill từ SkillDataSO + prefab)
        │          ├──► SkillHitbox / ProjectileSkill / DotZoneSkill (prefab instantiate)
        │          ├──► DashAttackSkill / ParryShieldSkill (component trên Player)
        │          └──► IDamageable.TakeDamage(damage, skillPos)
        │                   └──► EnemyHealth ──► event OnDamaged/OnDied ──► EnemyController (Hurt/Dead)
        │
        └──► PlayerHealth : IDamageable (5 HP, invulnerability 1s, knockback, Heal)
                   │  OnHealthChanged ──► HUDController
                   │  OnDied ──► GameManager / respawn tại Checkpoint
                   ▲
Hazard (gai) / Enemy attack / KillZone ──► PlayerHealth.TakeDamage(...)

GameManager (singleton, trạng thái Playing/Victory, score, hasKey)
        │  OnScoreChanged/OnKeyChanged/OnGameStateChanged ──► HUDController
        ├──► Checkpoint (cập nhật vị trí hồi sinh)
        ├──► ExitDoor (kiểm tra key → Victory)
        └──► Coin / HealthPickup / KeyPickup (cập nhật score/key/heal)

CinemachineCamera (target Player) + PositionComposer + Confiner2D (bounds level)
```

## 3. Hệ thống chi tiết

### 3.1 PlayerController (`Gameplay/Player/PlayerController.cs`)

- **Mục đích**: di chuyển ngang, nhảy và game feel.
- **Input**: `Move` (Vector2), `Jump` (Button) qua `PlayerInput.actions[...]`, subscribe `performed`/`canceled` trong `OnEnable`, unsubscribe trong `OnDisable`.
- **Xử lý**:
  - `Update`: đọc input, tính `isGrounded` (hoặc trong `FixedUpdate`), xử lý coyote time/jump buffer/variable jump, flip sprite.
  - `FixedUpdate`: set `rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, y)`; áp dụng gravity scale động khi rơi nếu làm.
  - Ground check: `Physics2D.OverlapBox` hoặc `BoxCast` tại `groundCheck` với `groundLayer` (Ground).
  - `Awake` gán `PhysicsMaterial2D` runtime friction 0 / bounciness 0 cho collider Player (hủy trong `OnDestroy`) để khi giữ hướng vào tường/bậc rồi nhảy không bị ma sát giữ lại ở chân tường.
- **State nội bộ**: `isGrounded`, `lastGroundedTime`, `lastJumpPressedTime`, `isJumpHeld`, `isFacingRight`.
- **Output**: vận tốc Rigidbody2D, sự kiện flip; không cần event cho hệ thống khác.
- **Config (Inspector)**: `moveSpeed=6`, `jumpForce=12.5`, `gravityScaleNormal=3`, `gravityScaleFall=4.5`, `coyoteTime=0.1`, `jumpBufferTime=0.1`, `jumpCutMultiplier=0.5`, `groundCheck`, `groundCheckSize`, `groundLayer`.
- **Rủi ro/edge case**: nhả Space trước khi rời đất; bấm Space khi đang ở trên không (buffer); chết khi đang nhảy (respawn phải reset velocity + gravity); ép vào bậc 1 ô rồi nhảy (đã xử lý bằng vật liệu friction 0; không còn dính tường).

### 3.2 Hệ thống kỹ năng Player (`Gameplay/Player/PlayerSkillController.cs` + `Skills/`)

- **Kiến trúc data-driven**: mỗi kỹ năng là 1 `SkillDataSO` (`Skills/Data/SkillDataSO.cs`) gồm `skillName`, `skillType`, `damage`, `cooldown`, `spawnOffset`, `skillPrefab`; asset dữ liệu ở `Assets/_Project/Data/Player/Skills/`, prefab đòn/hiệu ứng ở `Assets/_Project/Prefabs/PlayerSkills/`.
- **`SkillType`** (6 nhóm): `AttachedMelee`, `Projectile`, `AoeBurst`, `DotZone`, `DashAttack`, `ParryShield`.
- **`PlayerSkillController`** trên Player: serialize `_skills[6]`, `_spawnPoint`, các điểm top/center/bottom (dự phòng); đọc action `Skill1..Skill6` từ `PlayerInput` trong `OnEnable`/`OnDisable`; mỗi action gọi `CastSkillByName("<tên skill>")` (J=Basic Slash, K=Dash Attack, L=Aoe Burst, U=Projectile, I=Dot Zone, O=Parry Shield). Cooldown chạy theo index trong `Update`; API cho HUD: `SkillCount`, `GetSkillData(i)`, `GetCooldownRemaining(i)`, `GetCooldownFraction(i)`; event `OnSkillCooldownStarted(int,float)`, `OnSkillCast(int,SkillDataSO)`, `OnBasicSlashPerformed`.
- **Nâng cấp kỹ năng (M29)**: `PlayerSkillController` giữ `_skillLevels[]` runtime (khởi tạo Lv.1 trong `Awake`, reset khi reload màn, giữ khi chết/hồi sinh) và config `_maxSkillLevel=3`, `_upgradeCosts={3,6}`, `_damagePerLevel=1`, `_cooldownReductionPerLevel=0.1`. Không sửa `SkillDataSO` gốc: `GetEffectiveDamage(i)` = base + (Lv−1), `GetEffectiveCooldown(i)` = base × (1 − 0.1×(Lv−1)); `CastSkill` dùng 2 giá trị hiệu dụng này. `TryUpgradeSkill(i)` kiểm tra state `Playing`, trừ xu qua `GameManager.SpendScore(cost)`, tăng cấp và phát `OnSkillUpgraded(i, level)`; API khác: `GetSkillLevel`, `GetUpgradeCost`, `MaxSkillLevel`.
- **`CastSkill(index)`**: bỏ qua khi đang cooldown; xác định hướng mặt từ `PlayerController.IsFacingRight`; `DashAttack` → `DashAttackSkill.Execute(dir, damage)`; `ParryShield` → `ParryShieldSkill.Execute()`; các loại còn lại instantiate `skillPrefab` tại `_spawnPoint + spawnOffset * facing` (AttachedMelee parent vào Player), lật scale theo hướng rồi gọi `Init`/`Launch` cho behavior tương ứng.
- **Behavior components** (`Skills/Behaviors/`):
  - `SkillHitbox`: trigger layer Enemy, `HashSet<IDamageable>` chống trùng, `Init(damage)`, auto-destroy 0.5s; hỗ trợ animation event `EnableHitbox`/`DisableHitbox`/`OnSkillFinished` (Basic Slash, Aoe Burst).
  - `ProjectileSkill`: bay ngang theo hướng, damage 1 lần/enemy (xuyên nếu `_pierceEnemies`), tự hủy khi chạm Ground/enemy hoặc hết `_lifeTime`, có `_impactPrefab` (Kiếm khí).
  - `DotZoneSkill`: vùng trigger gây damage lặp theo `_tickInterval` cho từng `IDamageable`, tồn tại `_duration`, có thể trôi (`_moveSpeed`) (Vùng lửa).
  - `DashAttackSkill`: lướt `_dashSpeed` trong `_dashDuration`, tắt gravity, quét `OverlapCircleAll` layer Enemy mỗi `FixedUpdate`, mỗi enemy nhận damage 1 lần; khôi phục gravity/vận tốc khi hết.
  - `ParryShieldSkill`: bật khiên `_activeDuration` (perfect window `_perfectParryWindow`), quét projectile layer để phản đòn (đảo vận tốc/scale, đổi layer nếu có `PlayerProjectile`); expose `IsBlocking`/`IsPerfectParry`.
- **6 kỹ năng hiện có** (`Data/Player/Skills` → prefab): Basic Slash (J, melee gắn người, damage 1, cd 0.35s); Dash Attack (K, damage 2, cd 1.5s, chạy trên Player); Aoe Burst (L, damage 3, cd 1s); Projectile (U, damage 3, cd 1s); Dot Zone (I, damage 1/tick, cd 1s, `spawnOffset=(5,-0.729)`); Parry Shield (O, damage 5 khai báo, cd 1s).
- **HUD**: `HUDController` đọc `PlayerSkillController` để vẽ 6 ô `SkillSlotUI` (cooldown radial + số giây + viền + `Lv.x`/`MAX`) và panel `Tab` 6 entry (`SkillDisplay` format cấp, sát thương/cooldown hiệu dụng, trạng thái, giá nâng cấp + phím). Panel nâng cấp bằng phím `1–6`; footer báo kết quả (đã nâng / không đủ xu / tối đa) 1.8s rồi trả về hint mặc định.
- **Ghi chú migration**: `PlayerCombat`, `PlayerSkills`, `Skill1Hitbox` đã bị xoá; `PlayerHealth` và `GameManager` đã chuyển sang `PlayerSkillController`; `SkillInfo`/`CombatDamageQuery` còn trong repo nhưng chưa dùng (xem `PROGRESS.md`).

### 3.3 PlayerHealth (`Gameplay/Player/PlayerHealth.cs`, implement `IDamageable`)

- **Config**: `_maxHealth=5`, `_invulnerabilityDuration=1f`, `_knockbackForce` (vd 6 lên + 4 ngang ra xa nguồn), `_respawnInvulnerability=1f`.
- **State**: `CurrentHealth`, `_invulnerableUntil`, `_isDead`, `_spriteRenderer` (flash).
- **Hành vi**:
  - `TakeDamage(int amount, Vector2 sourcePosition)`: bỏ qua nếu game không ở state `Playing` (M26), đang bất tử hoặc đã chết; trừ máu; bật bất tử 1s; knockback từ `sourcePosition`; flash sprite; invoke `OnHealthChanged`; nếu `CurrentHealth <= 0` → invoke `OnDied`.
  - `Heal(int amount)`: cộng máu, cap tại max, invoke `OnHealthChanged`.
  - `Respawn(Vector3 position)`: reset vị trí (`_rigidbody.position` + `transform.position`), `linearVelocity = zero`, `angularVelocity = 0`, `CurrentHealth = max`, bật bất tử ngắn, reset trạng thái movement, reset trạng thái chết, gọi `PlayerSkillController.ResetCooldowns()`.
  - `Kill()` (dùng cho kill zone/fall): nếu chưa chết và game đang `Playing` (M26) → đặt máu về 0 và invoke `OnDied` (không cần knockback).
- **Event**: `event Action<int, int> OnHealthChanged` (current, max), `event Action OnDied`.
- **Ai gọi**: `Hazard`, `EnemyController` (attack), `KillZone` (hoặc PlayerHealth tự check `transform.position.y < killY`), `HealthPickup`.
- **Respawn**: MVP respawn **ngay lập tức** (không chờ) tại `_respawnPosition` (khởi tạo = vị trí start của Player; `GameManager.Start` gọi `SetRespawnPoint` với điểm start, `GameManager.SetCheckpoint` cập nhật khi Checkpoint kích hoạt). `Respawn` reset vị trí, `linearVelocity = 0`, hồi đầy máu, bất tử 1s, reset trạng thái movement. Knockback gọi `PlayerController.ApplyKnockback(velocity, lockDuration)` (khóa điều khiển ngang 0.15s để không bị `FixedUpdate` ghi đè vận tốc ngang).

### 3.4 EnemyController + EnemyHealth (`Gameplay/Enemy/`)

- **EnemyHealth.cs**: implement `IDamageable`; `_maxHealth=3`; bỏ qua damage khi đã chết hoặc `damageAmount <= 0`; `TakeDamage(int, Vector2)` trừ máu, flash sprite (mặc định đỏ 0.1s rồi trả màu gốc), invoke `OnDamaged(int current, int max)` và `OnDied` khi HP về 0; không tự destroy (để `EnemyController` xử lý death). Không có invulnerability.
- **EnemyController.cs** (FSM enum `EnemyState`): `Patrol`, `Chase`, `Attack`, `Hurt`, `Dead`; public `CurrentState`.
  - **Chung**: `Rigidbody2D` Dynamic, gravity 1, Freeze Rotation, Interpolate, Continuous; di chuyển ngang bằng `linearVelocity.x` trong `FixedUpdate`, giữ `linearVelocity.y`; `_groundLayer` = Ground. Kiểm tra `HasWallAhead` (raycast ngang layer Ground, `halfWidth + _wallCheckDistance`) và `HasGroundAhead` (raycast xuống trước mặt `halfWidth + _edgeLookAhead`, dài `halfHeight + _groundCheckDepth`) để không đi vào tường/rơi mép nền.
  - `Patrol`: đi qua lại `_patrolSpeed=2`; khi `IsBlocked` hướng hiện tại thì quay đầu (nếu hướng ngược lại không bị chặn), cập nhật `SpriteRenderer.flipX`.
  - `Chase`: khi Player còn sống, `|Δy| <= _verticalDetectionTolerance=1.5` và khoảng cách ≤ `_detectionRange=5`; đi về phía Player với `_chaseSpeed=3`; gặp tường/mép thì dừng (`velocity.x=0`), không rơi.
  - `Attack`: khi khoảng cách ≤ `_attackRange=1.2`; quay mặt về Player, đứng yên; khi `Time.time >= _nextAttackTime` gọi `PlayerHealth.TakeDamage(_attackDamage=1, transform.position)` và đặt `_nextAttackTime = Time.time + _attackCooldown=1` (PlayerHealth tự xử lý bất tử 1s + knockback).
  - `Hurt`: subscribe `EnemyHealth.OnDamaged`/`OnDied` trong `OnEnable`/`OnDisable`; khi trúng đòn (không lethal) vào Hurt `_hurtDuration=0.2s`, knockback ngang `_hurtKnockbackSpeed=2.5` ra xa Player (raycast chặn ở mép/tường để không văng khỏi nền), không tấn công; hết thời gian quay lại Chase/Attack/Patrol.
  - `Dead`: HP ≤ 0 → `EnemyHealth.IsDead` → tắt `BoxCollider2D`, `linearVelocity = 0`, `Rigidbody2D.simulated = false`, tắt `EnemyController` (`enabled = false`), `Destroy(gameObject, _deadDestroyDelay=0.3s)`.
  - Mất target (Player chết/không còn `IsDead`, ngoài tầm hoặc khác độ cao) → quay về Patrol; `_nextAttackTime` reset trong `OnEnable`.
- **Components trên Enemy prefab**: `SpriteRenderer` nằm ở child `Visual` (Enemy.png, Sprites-Default material như Player), `Rigidbody2D`, `BoxCollider2D` (0.7x1.4), `EnemyHealth`, `EnemyController`, `ActorAnimation`. Layer Enemy, tag Enemy.
- **Config (`EnemyController`)**: `_patrolSpeed=2`, `_chaseSpeed=3`, `_edgeLookAhead=0.15`, `_groundCheckDepth=0.3`, `_wallCheckDistance=0.08`, `_detectionRange=5`, `_verticalDetectionTolerance=1.5`, `_attackRange=1.2`, `_attackDamage=1`, `_attackCooldown=1`, `_hurtDuration=0.2`, `_hurtKnockbackSpeed=2.5`, `_deadDestroyDelay=0.3`, `_player`, `_enemyHealth`, `_rigidbody`, `_bodyCollider`, `_spriteRenderer`, `_groundLayer`.
- **Tìm Player**: ưu tiên `_player` gán trong Inspector; nếu null thì tìm `GameObject.FindGameObjectWithTag("Player")` **một lần** trong `Awake` và cache `PlayerHealth` (không Find mỗi frame).
- **Prefab & scene**: `Assets/_Project/Prefabs/Enemy.prefab` (guid `d87b0f6e8a5189c8e982afd7f5f7f37a`); 3 instance dưới root `Enemies` trong `Level01`: `Orc_1` tại `(14, 0.8, 0)` trên nền B, `Orc_2` tại `(34, 2.8, 0)` trên plateau, `Orc_3` tại `(49, 0.8, 0)` canh cửa thoát. `_player` trong prefab để null (fallback tag).

### 3.4b SlimeController (`Gameplay/Enemy/SlimeController.cs`, nhóm 2b)

- **Mục đích**: loại quái thứ 2 — slime nhảy, khác Orc ở hình dáng và cách di chuyển.
- **Components trên `Slime.prefab`**: `SpriteRenderer` nằm ở child `Visual` (Enemy.png tint xanh lá `(0.4, 0.9, 0.5)`), `Rigidbody2D` Dynamic (gravity 2.5, Freeze Rotation, Interpolate, Continuous), `BoxCollider2D` (0.9x0.6), `EnemyHealth` (`_maxHealth=2`), `SlimeController`, `ActorAnimation`. Root scale `(1, 0.8)`. Layer Enemy, tag Enemy.
- **Hành vi**: `Idle/Hurt/Dead`; mỗi chu kỳ khi đang chạm đất thì hop `linearVelocity = (dir * _hopSpeed=2.2, _hopForce=7)`. Nếu phát hiện Player (≤ `_detectionRange=5`, `|Δy| ≤ 1.5`) thì nhảy về phía Player với `_chaseHopInterval=0.5s` (thường `_hopInterval=0.9s`); kiểm tra tường/mép nền trước khi hop (`_edgeLookAhead=0.15`, `_groundCheckDepth=0.12`, `_wallCheckDistance=0.08`) nên không rơi khỏi platform; contact với Player gây `_contactDamage=1` mỗi `_contactDamageCooldown=1s`.
- **Hurt/Death**: subscribe `EnemyHealth.OnDamaged/OnDied`; Hurt 0.2s + knockback 2; Dead tắt collider, `simulated=false`, destroy sau 0.3s.
- **Scene**: `Slime_1` tại `(6.5, 0.6, 0)`, `Slime_2` tại `(44.5, 0.6, 0)` dưới root `Enemies`.

### 3.4c EnemyHealthBar (`Gameplay/Enemy/EnemyHealthBar.cs`, M20)

- Gắn trên root của `Enemy.prefab` và `Slime.prefab`; yêu cầu `EnemyHealth`.
- `Awake` dựng child `HealthBar` gồm `Background` + `Fill` (2 `SpriteRenderer` dùng sprite trắng 1x1 tạo runtime, sorting order 12/13). Vị trí đặt trên `Collider2D.bounds.max.y + _offsetAboveCollider`, bù theo `lossyScale` của root để thanh máu không bị méo theo scale (Slime scale y 0.8).
- `Fill` co giãn từ trái sang phải: `localScale.x = fraction`, `localPosition.x = -(1 - fraction) / 2`; màu `Color.Lerp(_lowColor, _fullColor, fraction)`.
- Subscribe `EnemyHealth.OnDamaged`/`OnDied` trong `OnEnable`, unsubscribe trong `OnDisable`; khi chết ẩn cả 2 renderer. Texture/sprite tạo runtime được `Destroy` trong `OnDestroy`.
- Config: `_size=(0.9, 0.09)`, `_offsetAboveCollider=0.15`, màu xanh lá/đỏ/nền đen.

### 3.4d OrcThrower + RockProjectile (`Gameplay/Enemy/`, M22)

- **`OrcThrower`** gắn trên `Enemy.prefab` (mọi Orc, không áp dụng cho Slime); yêu cầu `EnemyController` + `EnemyHealth`.
  - Chỉ ném khi: state `Playing`, bản thân còn sống, Player còn sống, `EnemyController.CurrentState == Chase`, khoảng cách `2..6` units, `|Δy| ≤ 2.5`, raycast layer Ground từ vị trí ném tới Player không bị chặn, và hết `_throwCooldown=2.5s`.
  - Windup `0.3s` (gọi `ActorAnimation.PlayAttackPunch()`), sau đó `ThrowRock()`: `RockProjectile.Spawn` với vận tốc ngang về phía Player (`_rockSpeed=6.5`) + lực nâng `_rockArc=2.2` (bù theo độ cao Player), phát SFX attack. Hủy windup nếu pause/Victory/chết/bị Hurt.
  - Public cho test/HUD: `IsWindingUp`, `ThrownRockCount`, `ThrowCooldownRemaining`.
- **`RockProjectile`** tự dựng object runtime: `SpriteRenderer` (sprite trắng 1x1 tạo từ texture, màu xám đá, sorting 8), `CircleCollider2D` trigger, `Rigidbody2D` Dynamic gravity `1.4`, `Continuous`. Bay theo parabol; `OnTriggerEnter2D` gây `_damage=1` cho `PlayerHealth` hoặc tự hủy khi chạm layer Ground; tự hủy sau `_lifetime=5s`/rơi dưới `-10`. `Spawn(position, velocity, damage, groundLayer, lifetime, size, color)` là factory.
- Không dùng object pool (số rock nhỏ); khi có projectile system đầy đủ sẽ thay bằng pool.

### 3.4e BossController + BossHealthBarUI (`Gameplay/Enemy/BossController.cs`, `UI/BossHealthBarUI.cs`, M31)

- **`BossController`** (gắn trên `Boss.prefab`, yêu cầu `Rigidbody2D` + `BoxCollider2D` + `EnemyHealth`): FSM `Idle/Chase/ChargeWindup/Charge/ChargeRecover/ThrowWindup/PhaseTransition/Hurt/Dead`.
  - HP 20 (`EnemyHealth._maxHealth`); phase 2 khi HP ≤ 50%: `_phaseTwoSpeedMultiplier=1.3`, `_phaseTwoCooldownMultiplier=0.6`, khựng 0.6s chuyển phase.
  - **Chase**: `_chaseSpeed=2.2`, kiểm tra tường/mép nền như Orc; `_leashRange=8` quanh vị trí đặt để boss không bị kéo đi hết màn.
  - **Charge**: trong khoảng `0.5..6.5`, windup 0.45s → lao `11` units/s trong 0.45s (gây 2 sát thương khi cách Player ≤ 1.1), hồi 0.7s, cooldown 3.5s; có super armor khi windup/lao.
  - **Throw**: trong khoảng `4.5..9`, windup 0.4s → `RockProjectile.Spawn` (damage 2, cooldown 2.8s).
  - **Hurt/Dead**: khựng 0.18s + knockback 1.5, tối đa mỗi 0.9s (chống stun-lock); chết thì tắt collider/rigidbody và destroy sau 1.2s.
  - Static `IsAnyBossAlive` + event `OnBossDefeated` (reset ở `SubsystemRegistration`) cho `ExitDoor`.
- **`BossHealthBarUI`** (gắn trên boss): tự dựng Canvas Screen Space Overlay riêng (sorting -1, reference 1920x1080), thanh máu 760x28 trên đỉnh màn hình + tên boss; fade theo khoảng cách (`_showRange=14`), đổi hậu tố ở phase 2, ẩn khi boss chết. Không cần setup trong scene.
- **ExitDoor**: nếu `BossController.IsAnyBossAlive` → nháy đỏ, gọi `GameManager.NotifyBossGateAttempt()` (HUD hiện "Hạ boss trước!") và không mở; chỉ thắng khi boss đã chết **và** có chìa khoá.
- **Scene**: `Boss` (instance của `Boss.prefab`) dưới root `Enemies`, tại `(51, 1.3, 0)` trong `Level01`.

### 3.5 Level & interactables (`Gameplay/Level/`)

- **Tilemap**: `Grid` → `Tilemap_Ground` (TilemapRenderer sortingOrder -10 + TilemapCollider2D compositeOperation Merge + CompositeCollider2D Polygons + Rigidbody2D Static), layer Ground, tag Ground. Placeholder tile asset `Assets/_Project/Tilemaps/GroundTile.asset` (Tile, ColliderType Grid) tạo từ `GroundTile.png`.
- **Hazard.cs** (hoặc `SpikeHazard`): trigger/collider layer Hazard; trong `Update` quét `Physics2D.OverlapBox` theo `bounds` của collider (ContactFilter layer `Player`, `useTriggers=true`, list reuse) → với mỗi Player không chết gọi `PlayerHealth.TakeDamage(1, transform.position)` (PlayerHealth tự xử lý invulnerability 1s nên đứng trên gai không mất máu liên tục; quét trong Update để vẫn hoạt động khi Rigidbody2D Player ngủ). Có 2 cụm: nửa đầu `(8.5, 9.5)` và đoạn cuối `(46.5, 47.5)`.
- **KillZone.cs**: `BoxCollider2D` trigger dưới đáy màn (hoặc so sánh `player.position.y < killY` trong `PlayerHealth`/`GameManager`) → `PlayerHealth.Kill()` → respawn. Chọn cách `KillZone` trigger đơn giản, layer mặc định, chỉ check `CompareTag("Player")` hoặc `PlayerHealth` component.
- **MovingPlatform (M19)**: `MovingPlatform` trên object layer Ground với `Rigidbody2D` **Kinematic** + `BoxCollider2D`; ping-pong giữa vị trí đầu và `_travelOffset` (`_speed`, `_waitAtEnds`) bằng `MovePosition` trong `FixedUpdate`. Mỗi bước, platform dò passenger (layer Player) trong `OverlapBox` ngay trên mặt trên (`ContactFilter2D` + mảng NonAlloc) và cộng delta vào `Rigidbody2D.position` của passenger → Player đi cùng platform cả trục ngang lẫn dọc dù collider Player không ma sát; platform là layer Ground nên ground check của Player vẫn nhận. 2 instance trong `Level01`: `MovingPlatform_Pit1` tại `(2.4, 0.4)` travel `+2.2x` và `MovingPlatform_Pit2` tại `(18.5, 0.4)` travel `+2.0x`; scale `(1.8, 0.3)`, speed 1.2, wait 0.35s.
- **OneWayPlatform / SecretLedge (M10)**: `OneWayPlatform_Spikes` tại `(9, 2)`, `OneWayPlatform_Pit2` tại `(19.5, 1.6)`, `OneWayPlatform_Secret` tại `(22, 2.8)` — mỗi object layer Ground, `BoxCollider2D.usedByEffector = true` + `PlatformEffector2D.useOneWay` (nhảy xuyên từ dưới lên). `SecretLedge` tại `(26, 3.8)` (mặt trên y=4) là platform collider thường dẫn tới khu bí mật trên checkpoint.
- **TutorialHint.cs (M10)**: `BoxCollider2D` trigger 1x3; `OnTriggerEnter2D` Player lần đầu → `HUDController.ShowTutorialMessage(_message, _duration)`. 5 zone: `Tutorial_Start` (di chuyển/nhảy), `Tutorial_Jump` (giữ Space), `Tutorial_Combat` (J/K/L), `Tutorial_SkillPanel` (Tab/Esc), `Tutorial_Final` (Orc canh cửa).
- **Checkpoint.cs**: `BoxCollider2D` trigger 1x2; `OnTriggerEnter2D` với Player → `GameManager.SetCheckpoint(transform.position)` và đổi `SpriteRenderer.color` sang `_activatedColor` (0.35, 1, 0.45) + coroutine pulse scale (`_pulseDuration=0.4`, `_pulseScale=0.25`); chỉ kích hoạt lần đầu, chạm lại không lỗi. Đặt tại `(24, 1)` trong `Level01`.
- **Coin.cs**: prefab `Coin.prefab`, layer 10 `Collectible`, `CircleCollider2D` trigger radius 0.35; `OnTriggerEnter2D` Player → `GameManager.AddScore(_scoreValue=1)` → `Destroy`; cờ `_collected` chống cộng 2 lần. Scene có 10 instance dưới root `Pickups` (2 ở khu bí mật).
- **HealthPickup.cs**: prefab `HealthPickup.prefab`, layer 10, trigger radius 0.35; `OnTriggerEnter2D`/`OnTriggerStay2D` Player → nếu `!IsDead && CurrentHealth < MaxHealth` thì `Heal(_healAmount=1)` và `Destroy`; nếu đã đầy máu thì giữ nguyên `[ASSUMPTION]`. 2 instance: `(16, 1)` và `HealthPickup_Secret` `(24.8, 4.8)`.
- **KeyPickup.cs**: prefab `KeyPickup.prefab`, layer 10, trigger radius 0.35; `OnTriggerEnter2D` Player → `GameManager.CollectKey()` → `Destroy`. Đặt tại `(37.2, 2.8)` trên plateau.
- **ExitDoor.cs**: `BoxCollider2D` trigger 1x2 tại `(54, 1)`; đổi màu xanh khi có key (`OnKeyChanged`), `OnTriggerEnter2D` với Player:
  - Nếu `GameManager.HasKey` → pulse mở cửa + `GameManager.Win()`.
  - Nếu chưa có key → nháy đỏ + `GameManager.NotifyLockedDoorAttempt()` (HUD hiện "Cần chìa khóa!"); player vẫn đi qua được, không chặn `[ASSUMPTION]`.
  - Nếu boss trong màn còn sống (`BossController.IsAnyBossAlive`) → nháy đỏ + `GameManager.NotifyBossGateAttempt()` (HUD hiện "Hạ boss trước!"); cửa chỉ mở khi boss chết và có chìa khoá (M31).

### 3.6 GameManager (`Core/GameManager.cs`)

- **Vai trò**: trạng thái game, điểm, chìa khóa, checkpoint hiện tại; cầu nối giữa các hệ thống.
- **Singleton** `public static GameManager Instance { get; private set; }`, gán trong `Awake`, `Instance = null` trong `OnDestroy` (và reset static nếu domain reload tắt). `Awake` đặt `Time.timeScale = 1`.
- **State**: `enum GameState { Playing, Paused, Victory }`; `bool IsPaused`; `int Score`; `int DeathCount` (M23, đếm qua `PlayerHealth.OnDied`, subscribe trong `Start`, unsubscribe `OnDestroy`); `bool HasKey`; `Vector3 CurrentRespawnPoint` (khởi tạo = vị trí start của Player lúc `Start`); `float LevelElapsedTime => Time.timeSinceLevelLoad` (M23, dùng cho Victory stats).
- **Event**: `OnScoreChanged(int)`, `OnKeyChanged(bool)`, `OnStateChanged(GameState)`, `OnVictory`, `OnLockedDoorAttempt` (báo chạm ExitDoor khi chưa có key cho HUD).
- **API**: `AddScore(int)`, `SpendScore(int)` (trừ xu khi đủ và state `Playing`, invoke `OnScoreChanged`, trả `bool`), `CollectKey()`, `SetCheckpoint(Vector3)` (cập nhật `CurrentRespawnPoint` + gọi `PlayerHealth.SetRespawnPoint`), `NotifyLockedDoorAttempt()`, `Win()`, `RestartLevel()` (`SceneManager.LoadScene` scene hiện tại). `AddScore/SpendScore/CollectKey/SetCheckpoint` bỏ qua khi state != `Playing`.
- **Victory (M5, mở rộng M26)**: `Win()` chuyển state `Victory`, zero velocity + disable `PlayerController`/`PlayerSkillController`, đóng băng `Rigidbody2D` (`simulated = false`) + disable toàn bộ `EnemyController` **và `SlimeController`**, rồi invoke `OnStateChanged`/`OnVictory`. `PlayerHealth`/`RockProjectile`/`Hazard` đều bỏ qua damage khi không còn `Playing`.
- **Pause (M8, mở rộng M26)**: subscribe action `Pause` (Esc) trong `Start` (unsubscribe trong `OnDestroy`). `TogglePause()`: `Playing ↔ Paused` (bỏ qua khi `Victory`). `PauseGame()` đặt `Time.timeScale = 0`, disable `PlayerController`/`PlayerSkillController` và mọi `EnemyController` **lẫn `SlimeController`** (lưu list `Behaviour` để bật lại), invoke `OnStateChanged(Paused)`. `ResumeGame()` đặt `Time.timeScale = 1`, bật lại các component đã tắt, invoke `OnStateChanged(Playing)`. `Hazard` bỏ qua quét damage khi state khác `Playing` (M26). `SetPauseInputEnabled(bool)` tạm gỡ/gắn lại handler Esc khi mở modal Settings (M26).
- **Restart**: `GameManager` subscribe action `RestartLevel` (R) từ `PlayerInput` của Player trong `Start` (unsubscribe trong `OnDestroy`); reload scene, luôn cho phép kể cả chưa Victory hoặc đang pause (đặt `Time.timeScale = 1` trước khi load) để tiện test `[ASSUMPTION]`. Reload reset toàn bộ state (HP, score, key, checkpoint, enemy, coin).
- **Về Menu (M25)**: subscribe action `ReturnToMenu` (M); chỉ khi `CurrentState == Victory` mới đặt `Time.timeScale = 1` và gọi `SceneFader.Instance.LoadScene("MainMenu")` (fallback `SceneManager.LoadScene`).

### 3.7 HUDController (`UI/HUDController.cs`)

- **UI (M27 → M28)**: `HUD Canvas` dựng runtime (Screen Space - Overlay, `CanvasScaler` 1920x1080 match 0.5, font built-in `LegacyRuntime.ttf`, không TMP). Tách 3 lớp code:
  - `UI/HudTheme.cs`: palette dark-fantasy + sprite/icon procedural (`RoundedRect`, `Circle`, `Ring`, `Vignette`, `VerticalFade`, icon 6 skill, coin/key/heart/helmet).
  - `UI/RpgHUDBuilder.cs`: dựng cây widget và trả `UI/HudWidgets.cs` (tham chiếu `Image`/`Text`/`SkillSlotUI`/panel).
  - `UI/HUDController.cs`: logic, event và animation.
- **Widget chính**:
  - `Hero Frame` (góc trên trái): portrait samurai, tên `HERO`, HP bar 252x20 (fill mượt + chip damage trễ 0.35s + shine), `Health Text` `5 / 5`; viền/vignette đỏ pulse khi HP ≤ `_lowHealthThreshold=2`.
  - `Coin Pill`/`Key Pill` (góc trên phải): icon + số xu (pop scale khi tăng), trạng thái chìa khoá đổi màu; `Timer Text` mm:ss.
  - `Message Toast` (trên giữa): fade in/out bằng `CanvasGroup`; "Cần chìa khóa!" 2s, tutorial 2.5s, `VICTORY!` vĩnh viễn nếu thiếu Victory Panel.
  - `Hint Text` (dưới phải): `Tab: kỹ năng · Esc: tạm dừng`.
- **Skill Bar (`SkillSlotUI`, M18 → M29)**: 6 ô 64x64 trong thanh 470x92 ở giữa dưới màn (`Skill Slot J/K/L/U/I/O`). Mỗi ô: icon procedural theo loại, `Cooldown Overlay` (`Image` Filled Radial360, đen alpha 0.78), `Cooldown Text`, `Key Badge` (J/K/L/U/I/O), `Level Text` (`Lv.x`, vàng khi `MAX`); viền pulse khi sẵn sàng, xám khi cooldown. HUD cập nhật mỗi frame từ `PlayerSkillController` (`GetCooldownRemaining/GetCooldownFraction/GetSkillLevel`).
- **Skill Codex (Tab, M9 → M29)**: panel 1180x780, title `KỸ NĂNG`, 6 card 2 cột × 3 hàng (icon, tên, key, text `Lv.x/3 · Sát thương · Cooldown` + trạng thái + giá nâng cấp/phím qua `SkillDisplay.GetCardText`), footer động (`1–6: nâng cấp · Tab để đóng`); mặc định ẩn, toggle action `SkillPanel` khi `Playing`, tự ẩn khi Paused/Victory. Trong panel, `HUDController` subscribe `UpgradeSkill1..6` (phím `1–6`) → `PlayerSkillController.TryUpgradeSkill(i)`; bỏ qua khi panel đóng hoặc state khác `Playing`.
- **Khởi tạo UI (M27 → M28)**: `[RuntimeInitializeOnLoadMethod(AfterSceneLoad)] Bootstrap` tạo `HUD Canvas` nếu scene có `GameManager` và chưa có `HUDController`; `Awake` fallback tìm reference rồi gọi `RpgHUDBuilder.Build(transform)` (scene `Level01` không chứa HUD Canvas).
- **Pause Panel (M8 → M33)**: GameObject con phủ toàn màn (`Image` tối alpha 0.80, chặn raycast) + glow + card khung vàng 720x660 chứa `Pause Title` ("TẠM DỪNG" 60pt), subtitle, divider, key hints (`W/S`, `Enter`, `Chuột`) và `PauseMenuController`: dựng 4 nút `MenuOptionBuilder` (Tiếp tục/Chơi lại/Cài đặt/Về Menu, icon + khung + glow + highlight animation theo unscaled time), hover chuột để chọn, tự tạo `EventSystem` + `InputSystemUIInputModule`. Mặc định ẩn; HUD bật/tắt theo state.
- **Victory Panel (M23 → M28)**: phủ toàn màn (`Image` đen alpha 0.84), mặc định ẩn. Chứa `Victory Title` ("CHIẾN THẮNG", 84pt, vàng), subtitle, card thống kê (`Victory Stats` 32pt: `Xu`, `Số lần chết`, `Thời gian mm:ss` từ `GameManager.Score/DeathCount/LevelElapsedTime`) và hint ("R: chơi lại · M: về Menu"). `HUDController.HandleVictory` bật panel, xoá message và ẩn hint góc; state khác Victory thì tắt panel.
- **Reference serialize**: `_playerHealth`, `_playerSkillController`, `_playerInput`, `_gameManager`; `_lockedDoorMessage`, `_victoryMessage`, `_controlsHint` (`Tab: kỹ năng · Esc: tạm dừng`), `_messageDuration=2`; `_lowHealthThreshold` + màu HP/key. Toàn bộ widget UI nằm trong `HudWidgets` do `RpgHUDBuilder` tạo.
- **Vòng đời**: `Awake` fallback tìm `PlayerHealth`/`PlayerSkillController`/`PlayerInput`/`GameManager.Instance` rồi `RpgHUDBuilder.Build(transform)`; `OnEnable` subscribe event + action `SkillPanel` (cờ `_subscribed` chống trùng); `Start` subscribe lại nếu cần + `RefreshAll()` + hint; `OnDisable` unsubscribe toàn bộ; `Update` animation HP (fill/chip/pulse/vignette), fade message, timer, score pop, skill bar và codex.
- **Event**: `PlayerHealth.OnHealthChanged`; `GameManager.OnScoreChanged/OnKeyChanged/OnStateChanged/OnVictory/OnLockedDoorAttempt`. `OnStateChanged(Victory)`/`OnVictory` đều gọi hiển thị `VICTORY!` (idempotent); `OnStateChanged(Paused)` bật `Pause Panel`, `OnStateChanged(Playing)` tắt panel và xoá message; `OnLockedDoorAttempt` hiện thông báo khóa 2s.
- **Tutorial (M10)**: `TutorialHint` gọi `ShowTutorialMessage(message, duration)` (public) → hiện trong `Message Text` 2.5s, bỏ qua khi đã Victory.
- **Button/click**: Pause Menu và Main Menu dùng `EventSystem` + `InputSystemUIInputModule` (tạo runtime bởi `MenuTheme.EnsureEventSystem`); SettingsPanel hỗ trợ hover + click nửa trái/phải để chỉnh.

### 3.8 Camera

- Object `CinemachineCamera` target = Player; `CinemachinePositionComposer` (Damping 0.6, tắt DeadZone/HardLimits/Lookahead để camera bám tâm Player) + `CinemachineConfiner2D` dùng PolygonCollider2D bao quanh level (object `CameraBounds`, layer mặc định, hiện `x[-8..58], y[-5..8]`).
- Ortho size = 5 `[ASSUMPTION]`; `Main Camera` có `CinemachineBrain`.

### 3.9 Input Asset

- File mới: `Assets/_Project/Input/PlayerInput.inputactions` (không sửa `Assets/Settings/InputSystem_Actions.inputactions`).
- Action map `Player`:
  - `Move` (Value, Vector2): composite WASD (chỉ A/D) + Arrow Left/Right.
  - `Jump` (Button): Space.
  - `RestartLevel` (Button): R.
  - `Pause` (Button): Esc.
  - `SkillPanel` (Button): Tab.
  - `ReturnToMenu` (Button): M — chỉ xử lý khi Victory.
  - `Skill1..Skill6` (Button): J / K / L / U / I / O — 6 kỹ năng Player (M27, thay cho `Attack`/`Dash`/`Ultimate` cũ).
  - `UpgradeSkill1..6` (Button): 1/2/3/4/5/6 — nâng cấp 6 kỹ năng khi panel Tab đang mở (M29).
- `PlayerInput` trên Player: Actions = asset trên, Default Map = `Player`, Behavior = **Invoke C# Events**.

### 3.10 Game feel & feedback (`Utilities/`, M13)

- **`CameraShake.cs`** (Main Camera, `[DefaultExecutionOrder(1000)]`): trauma-based shake, `Shake(amount)` cộng dồn clamp 0..1; `LateUpdate` giảm trauma theo `Time.unscaledDeltaTime` và cộng offset ngẫu nhiên vào transform sau khi CinemachineBrain cập nhật. `Instance` reset trong `Awake`/`OnDestroy`.
- **`CombatFeedback.cs`** (trên `GameManager` object): singleton, tạo sprite vuông trắng runtime; API:
  - `PlayEnemyHit(position, color, damage)`: `GameManager.TriggerHitStop(0.04s)` + shake 0.35 + particle + damage number.
  - `PlayPlayerHit(position)`: hit stop 0.06s + shake 0.7 + particle đỏ.
  - `PlaySlash(center, size)`, `PlayDashTrail(position, flipX)`, `PlayLandingDust(position)`.
  - Effect dùng `Time.unscaledDeltaTime` nên vẫn chạy trong hit stop; tự destroy sau lifetime (particle 0.35s, damage text 0.6s, slash 0.12s, trail 0.2s).
- **`GameManager.TriggerHitStop(duration)`**: coroutine `Time.timeScale = 0` trong `duration` realtime rồi trả `1` (trừ khi đang Paused); bỏ qua khi không ở state `Playing`.
- **Hook hiện tại**: `EnemyHealth.TakeDamage` → `PlayEnemyHit`; `PlayerHealth.TakeDamage` → `PlayPlayerHit`. `PlaySlash`/`PlayDashTrail`/`PlayLandingDust`/`PlayUltimateStrike` còn API nhưng chưa được nối lại sau refactor kỹ năng (M27).

### 3.11 Audio (`Core/AudioManager.cs`, M14)

- **`AudioManager`** singleton trên object `GameManager`; 3 `AudioSource` serialize (SFX, Music, loop SFX) + pool 8 `AudioSource` SFX tạo runtime để chồng tiếng/đổi pitch; volume (`_sfxVolume=0.7`, `_musicVolume=0.18`, `_loopSfxVolumeScale=0.8`); 13 clip gán trong `GameManager.prefab` (nhạc fallback, `run`, `hit.mp3` + 10 wav trong `Audio/sfx`).
- **API**: `PlayJump/PlayLanding/PlayAttack/PlayDash/PlayHurt/PlayPlayerDeath/PlayHit/PlayUltimate/PlaySkillDenied`, skill `PlayFireball/PlayFrostNova/PlayDotZone/PlayShield/PlayParry/PlayExplosion`, quái `PlayEnemyAttack/PlayEnemyCharge/PlayEnemyThrow/PlayEnemyDeath/PlaySlimeHop/PlayRockImpact/PlayBossWindup/PlayBossPhase`, pickup `PlayCoin/PlayHealth/PlayKey/PlayCheckpoint/PlayLocked/PlayVictory/PlayLevelUp/PlayDoorOpen`, UI `PlayUiClick/PlayUiHover/PlayUiDenied/PlayUiWhoosh`, `PlayRun` (loop); `LastPlayedSfx`, `MusicClip`, `MusicPaused`, `MusicTrackCount`, `CurrentMusicTrackIndex`, `CurrentMusicTrackName`, `GetMusicDisplayName(index)`, `ApplyMusicSelection(index)`.
- **Nhạc nền động (M37)**: `MusicLibrary` (ScriptableObject trong `Resources/MusicLibrary.asset`, sinh tự động bởi `Assets/Editor/MusicLibraryGenerator.cs` từ `Audio/BackgroundMusic/mp3`, import Streaming) giữ `MusicTrack[]` (`id`, `displayName`, `clip`) + `sceneDefaults` (`MainMenu → Peaceful Village`, `Level01 → Spirits Forest (loop)`, `Level02 → Dangerous Cave`, `Level03 → Demon King Castle (loop)`). `AudioManager` phát nhạc mặc định theo scene khi `GameSettings.MusicTrackIndex = -1` ("Theo màn"); nếu người chơi chọn bài cụ thể thì ưu tiên bài đó và lưu PlayerPrefs `settings.musicTrackIndex`. Playlist tự chuyển bài khi hết (trừ khi pause/Victory/đang ở fallback), phím `N`/`B` chuyển bài kế/trước (lưu lựa chọn), `SettingsPanel` có thêm dòng "Nhạc nền" (A/D hoặc click để chọn "Theo màn" / từng bài). HUD hint thêm `N/B: đổi nhạc`.
- **Vòng đời**: `Start` phát nhạc theo lựa chọn/save hoặc mặc định scene; subscribe `GameManager.OnStateChanged` (pause/resume/stop nhạc + loop theo `Paused`/`Playing`/`Victory`) và `OnVictory` (fanfare); unsubscribe trong `OnDestroy`.
- **Hook**: skill qua `PlayerSkillController.OnSkillCast` (theo `SkillType`) + `PlaySkillDenied` khi hồi chiêu, `ProjectileSkill` impact, `ParryShieldSkill` deflect; quái `EnemyController`/`SlimeController`/`OrcThrower` (windup + ném)/`BossController` (windup + lao + ném + phase)/`EnemyHealth`/`RockProjectile`; `PlayerController` (`PlayJump`, `PlayLanding`, move), `PlayerHealth` (hurt/chết/respawn), `Coin`/`HealthPickup`/`KeyPickup`/`Checkpoint`/`ExitDoor` (khóa/mở); UI `HUDController` (nâng skill, panel, tutorial), `PauseMenuController`, `SettingsPanel` (mở/hover/click), `SceneFader`, `GameManager` restart, `MainMenuController` (tự spawn `Resources/AudioManager.prefab` nếu scene chưa có để có nhạc/UI click).

### 3.12 Visual presentation (`Utilities/ParallaxLayer.cs`, `Utilities/TorchFlicker.cs`, M15)

- **Terrain shading**: `Tilemap.SetColor` từng ô — ô có mặt trên trống = cỏ xanh `(0.42, 0.75, 0.38)`, ô bên dưới = nâu nhạt → nâu tối theo độ sâu. `GroundTile.asset` đặt `m_Flags = 0` (bỏ `LockColor`) để per-cell color có hiệu lực; đánh dấu dirty Tilemap trước khi lưu scene.
- **Background parallax**: root `Background` với 3 layer `Background_Far/Mid/Near` (`ParallaxLayer` factor 0.15/0.3/0.5, camera = Main Camera). Mỗi layer gồm các segment lặp sprite PNG procedural (`BG_Far` 64x32, `BG_Mid` 64x24, `BG_Near` 64x12; PPU 16, Point, Repeat) trải x[-48..128], sorting order -40/-35/-30. Main Camera dùng `SolidColor` nền dusk `(0.07, 0.09, 0.16)`.
- **Decor**: root `Decor` với cây (trunk + 2 canopy), đá, cỏ, đuốc (pole + glow + flame) sorting -7..-4. `TorchFlicker` dùng `Mathf.PerlinNoise` để nhấp nháy scale/alpha của flame + glow theo `Time.time`.
- 2D lighting thật được bổ sung ở M17 (xem 3.14).

### 3.13 Actor animation (`Utilities/ActorAnimation.cs`, M16)

- Mỗi actor (Player, Orc, Slime) có child `Visual` giữ `SpriteRenderer`; root giữ collider/script. Các field `_spriteRenderer` của `PlayerController`, `PlayerHealth`, `EnemyHealth`, `EnemyController`, `SlimeController` được trỏ sang child này.
- `ActorAnimation` gắn ở root, tham chiếu `_visual` + `_rigidbody`; chạy procedural:
  - Trên không: stretch theo `linearVelocity.y`.
  - Chạy: bob dọc + squash nhẹ theo `Time.time`.
  - Tiếp đất: phát hiện `vy` từ < -3 về ~0 → squash ngắn.
  - `PlayAttackPunch()` (hiện gọi từ `OrcThrower` khi windup ném đá) → punch ngang.
- Scale/position chỉ tác động `Visual`, không ảnh hưởng `BoxCollider2D` hay hitbox. Khi pause (`timeScale = 0`) animation đứng yên.

### 3.14 2D lighting (`TorchFlicker`, scene lighting, M17)

- Material `Universal Render Pipeline/2D/Sprite-Lit-Default` (từ package URP) gán cho `TilemapRenderer` của `Tilemap_Ground` và toàn bộ `SpriteRenderer` trong `Decor` (36 object). Flame/glow của đuốc, actor và background giữ unlit.
- 4 đuốc có `Light2D` point trên `Torch_Flame`: màu ấm `(1, 0.72, 0.35)`, intensity `1.3`, inner `0.3`, outer `5`, falloff `0.5`, `blendStyleIndex = 0`. `TorchFlicker._light` điều chỉnh intensity bằng Perlin noise.
- `Global Light 2D` vẫn giữ để tilemap/decor không bị tối; actor unlit luôn sáng rõ.

### 3.15 Menu, settings & scene flow (M24/M25 → M33)

- **`MenuTheme` / `MenuOptionBuilder`** (`UI/MenuTheme.cs`, M33): theme + sprite procedural (khung ornate, soft glow, diamond, huy hiệu kiếm chéo, sky gradient, trăng, 3 lớp núi có lâu đài/đèn cửa sổ, sương, fade, 11 icon menu) cache theo key, reset qua `RuntimeInitializeOnLoadMethod(SubsystemRegistration)`; helper dựng rect/image/text/panel/divider/keycap/key-hint, `EnsureEventSystem`, `AddTrigger`/`AddHoverTrigger`. `MenuOptionBuilder.CreateOption` tạo nút RPG (Glow, Body, Frame, Indicator, RightMark, Icon, Label, Button, CanvasGroup) và `ApplyOptionVisual` animate highlight theo unscaled time; dùng chung cho Main Menu, Pause và các dòng Settings.
- **`MainMenuController`** (`UI/`, trên object `Main Menu` trong `MainMenu.unity`): dựng Canvas overlay 1920x1080 + CanvasGroup fade-in; nền động (sky gradient, 44 sao nhấp nháy, trăng + glow, 3 lớp núi trôi nhẹ, sương, bottom fade, vignette, 18 tro bay); tiêu đề "HERO ESCAPE" có glow/huy hiệu/outline; cột 3–4 nút RPG (`Chơi` hoặc `Chơi tiếp/Chơi mới` khi có save, `Cài đặt`, `Thoát`) + mô tả lựa chọn; thẻ "HỒ SƠ HÀNH TRÌNH" đọc `SaveSystem.Data` (màn hiện tại/trạng thái hoàn thành, xu, thời gian, số lần chết, hoặc trạng thái chưa có save); footer key hints + version. Điều hướng `Keyboard.current` W/S/↑/↓, xác nhận Enter/Space; chuột hover chọn + click kích hoạt (`MenuTheme.EnsureEventSystem`). `Chơi`/`Chơi tiếp` → `SceneFader.LoadScene(LevelFlow.GetScene(...))`; `Chơi mới` xoá save rồi vào màn; `Cài đặt` → mở `SettingsPanel`; `Thoát` → `Application.Quit` (trong Editor dừng Play). Tự tạo Camera nếu scene chưa có.
- **`SettingsPanel`** (`UI/`): overlay tối + glow + card khung vàng 800x660 (fade-in) với 5 dòng RPG `Âm lượng SFX / Âm lượng nhạc / Nhạc nền / Toàn màn hình / Quay lại` (icon, value, highlight animation; dòng Nhạc nền được nhân bản runtime từ prefab 4 dòng cũ). `SettingsPanel.Show(parent, onClosed)` tạo panel dưới Canvas truyền vào và đặt lên trên cùng. Phím W/S chọn dòng, A/D chỉnh (âm lượng ±0.1, fullscreen bật/tắt), Enter xác nhận, Esc đóng; chuột hover chọn, click nửa trái/phải giảm/tăng (fullscreen toggle, Quay lại đóng). Dùng chung cho Main Menu và Pause menu. Nếu `GameManager` tồn tại và không còn `Paused` thì panel tự đóng.
- **`PauseMenuController`** (`UI/`, gắn trên `Pause Panel`): dựng 4 nút `MenuOptionBuilder` `Tiếp tục / Chơi lại / Cài đặt / Về Menu` trong card khung vàng (do `RpgHUDBuilder` tạo), tạo `EventSystem` + `InputSystemUIInputModule` (gọi `AssignDefaultActions`) nếu chưa có. Điều hướng W/S + Enter (highlight animation unscaled time), hover chuột để chọn; các nút gọi `ResumeGame`, `RestartLevel`, mở `SettingsPanel`, hoặc `SceneFader.LoadScene("MainMenu")`. Khi mở Settings, controller gọi `GameManager.SetPauseInputEnabled(false)` để Esc chỉ đóng modal, bật lại khi đóng (M26).
- **`SceneFader`** (`Core/`): singleton `DontDestroyOnLoad`, tự bootstrap bằng `[RuntimeInitializeOnLoadMethod(BeforeSceneLoad)]`; dựng Canvas sorting 1000 + Image đen phủ màn. `LoadScene(name)`: fade đen `0.35s` (unscaled time) → `Time.timeScale = 1` → `SceneManager.LoadScene` → fade trong. `FadeIn()` cho đầu scene.
- **`GameSettings`** (`Core/`, static): PlayerPrefs keys `settings.sfxVolume`, `settings.musicVolume`, `settings.musicTrackIndex` (-1 = theo màn, >=0 = bài cụ thể), `settings.fullscreen` (mặc định 0.7 / 0.18 / -1 / trạng thái hiện tại). Setter áp dụng ngay (`AudioManager.SetSfxVolume/SetMusicVolume/ApplyMusicSelection`, `Screen.fullScreen`) và `Save()`. `Apply()` gọi khi `AudioManager` khởi tạo.
- **Build Settings**: `MainMenu` index 0, `Level01` index 1.

### 3.16 Save system (`Core/SaveSystem.cs`, `Core/SaveData.cs`, M30)

- **File**: JSON (`JsonUtility`, pretty print) tại `Application.persistentDataPath/savegame.json`; ghi qua file tạm rồi thay thế. Settings vẫn ở `PlayerPrefs` (`GameSettings`), không gộp vào save.
- **`SaveData`** (`[Serializable]`): `version`, `completed`, `score`, `deathCount`, `hasKey`, `elapsedTime`, `checkpoint` (Vector3), `currentHealth`, `maxHealth`, `skillLevels[]`, `collectedPickups` (List<string>), `savedAtUtc`.
- **`SaveSystem`** (static): `SavePath`, `Data`, `HasContinuableSave` (có save và chưa `completed`), `ReloadFromDisk()` (bỏ cache khi đổi scene), `IsPickupCollected(id)`/`MarkPickupCollected(id)`, `Save(SaveData)`, `Delete()`, `GetObjectId(GameObject)` (ID pickup = đường dẫn hierarchy, ví dụ `Pickups/Coin_1`).
- **Auto-save** (`GameManager.SaveProgress`): khi chạm `Checkpoint` (`SetCheckpoint`), khi `Win()` (`completed=true`) và khi thoát game (`OnApplicationQuit`, trừ Victory); pause menu "Về Menu" cũng gọi save.
- **Load**: `GameManager.Start` → `LoadSavedProgress()` nếu save chưa `completed`: khôi phục score/deathCount/hasKey/thời gian (offset)/checkpoint, `PlayerSkillController.RestoreSkillLevels`, `PlayerHealth.Respawn(checkpoint)` + máu đã lưu, bật hiển thị `Checkpoint` tương ứng và phát event cho HUD.
- **Pickup**: `Coin`/`HealthPickup`/`KeyPickup` tự huỷ khi vào màn nếu ID đã nằm trong save (không cộng lại xu); mark ID khi nhặt.
- **Main Menu**: có save dở → `Chơi tiếp / Chơi mới / Cài đặt / Thoát`; `Chơi mới` xoá save. Save `completed` (đã thắng) không hiện "Chơi tiếp".
- **Chưa lưu**: trạng thái enemy, vị trí player tức thời (load về checkpoint), cooldown kỹ năng.

## 4. Entity & state

| Entity            | States                                                            | Chuyển state chính                                                         | Ghi chú                                                                                                     |
| ----------------- | ----------------------------------------------------------------- | ---------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------ |
| Player (movement) | đứng/chạy, bay lên, rơi                                      | input Move; grounded; Space; hết coyote/buffer                              | Có Animator cho sprite samurai (Idle/Run/Attack) qua `PlayerAnimationController`                            |
| Player (health)   | Sống, Bất tử tạm thời, Chết→Respawn                        | nhận damage; hết invuln; HP=0/kill                                         | Invuln 1s sau hit                                                                                            |
| Player (skills)   | Sẵn sàng / cooldown từng kỹ năng, đang dash, đang parry | J/K/L/U/I/O; hết cooldown; dash/parry kết thúc; 1–6 nâng cấp trong panel Tab | 6 kỹ năng data-driven (`SkillDataSO`) + cấp nâng runtime Lv.1–3                                         |
| Enemy Orc         | Patrol, Chase, Attack, Hurt, Dead                                 | thấy player trong range; ở gần; nhận damage; HP=0                        | 3 instance trong màn                                                                                        |
| Enemy Slime       | Idle/hop, Hurt, Dead                                              | hop theo nhịp; thấy player → nhảy về phía player; contact damage; HP=0 | 2 instance; HP 2; không rơi mép nền                                                                      |
| Boss              | Idle, Chase, ChargeWindup, Charge, ChargeRecover, ThrowWindup, PhaseTransition, Hurt, Dead | thấy player trong 9 units; gần → lao húc, xa → ném đá; HP ≤ 50% → phase 2; HP=0 | 1 instance dưới `Enemies`, HP 20, thanh máu lớn trên HUD |
| GameManager       | Playing, Paused, Victory                                          | Esc toggle pause; ExitDoor + có key; R reload                               | Victory khóa player + enemy; Pause đặt timeScale 0 và khóa player + enemy; R reload luôn được phép |

## 5. Layer / Tag / Physics

Giữ layer hiện có: 3 `Enemy`, 5 `UI`, 6 `Ground`. **Thêm layer mới** trong TagManager: 7 `Player`, 9 `Hazard`, 10 `Collectible` (8 có thể để trống hoặc `OneWayPlatform` dự phòng).

| Layer            | Dùng cho              | Quan hệ va chạm / query                                                 |
| ---------------- | ---------------------- | ------------------------------------------------------------------------- |
| Ground (6)       | Tilemap sàn, platform | Player ground check; enemy mép nền; va chạm vật lý với Player/Enemy |
| Player (7)       | Player collider        | Hazard/Collectible/Checkpoint/ExitDoor trigger; Enemy attack range        |
| Enemy (3)        | Enemy collider         | Skill hitbox/OverlapCircle; Player/Enemy va chạm                         |
| Hazard (9)       | Gai/bẫy               | Trigger damage Player                                                     |
| Collectible (10) | Coin/Potion/Key        | Trigger với Player                                                       |
| UI (5)           | Canvas                 | Không va chạm physics                                                   |

- Tag dùng: `Player` (và `Enemy`, `Ground` đã có) khi cần `CompareTag`; ưu tiên layer mask cho physics query.
- Physics2D giữ cấu hình hiện tại (`QueriesHitTriggers = 1`, `QueriesStartInColliders = 1`) → query của skill/ground check phải lọc layer chính xác để không tự trúng mình.
- Rigidbody2D Player: Dynamic, gravityScale 3, Freeze Rotation Z, Interpolate, collision detection Continuous (tùy chọn). Enemy: Dynamic, Freeze Rotation Z, gravity 1, Interpolate.

## 6. Cấu trúc scene & prefab

```text
Level01.unity
├── --- SYSTEMS ---
│   ├── GameManager                (GameManager + CombatFeedback + AudioManager, refs Player/PlayerInput)
│   ├── Main Camera                (Camera + CinemachineBrain + CameraShake)
│   ├── CinemachineCamera          (target Player, PositionComposer, Confiner2D)
│   └── CameraBounds               (BoxCollider2D/PolygonCollider2D)
│   (HUD Canvas không nằm trong scene từ M27: HUDController tự dựng UI runtime nếu thiếu)
├── --- LEVEL ---
│   ├── Background                (3 parallax layer Far/Mid/Near, sorting -40..-30)
│   ├── Decor                     (cây/đá/cỏ/đuốc, sorting -7..-4)
│   ├── Grid
│   │   ├── Tilemap_Ground         (TilemapRenderer, TilemapCollider2D, CompositeCollider2D, Rigidbody2D Static; ô địa hình tô màu cỏ/đất)
│   │   └── (tùy chọn) Tilemap_Decor
│   ├── Hazards                    (Spike_1..4 - Hazard)
│   ├── KillZone                   (BoxCollider2D trigger dưới map - KillZone)
│   ├── MovingPlatform_Pit1/Pit2   (MovingPlatform + Rigidbody2D Kinematic + BoxCollider2D, M19)
│   ├── OneWayPlatform_*           (3 platform + PlatformEffector2D)
│   ├── SecretLedge                (platform collider thường, mặt trên y=4)
│   ├── Tutorial_*                 (5 trigger zone + TutorialHint)
│   ├── Checkpoint                 (Checkpoint + SpriteRenderer + BoxCollider2D trigger 1x2, tại 24,1)
│   └── ExitDoor                   (ExitDoor + SpriteRenderer + BoxCollider2D trigger 1x2, tại 54,1)
├── --- ACTORS ---c
│   ├── Player  (Rigidbody2D, BoxCollider2D, SpriteRenderer, Animator, PlayerInput, PlayerController, PlayerHealth, PlayerAnimationController, PlayerSkillController, DashAttackSkill, ParryShieldSkill)
│   │   ├── GroundCheck
│   │   ├── SpawnPoint
│   │   ├── PlayerTopPosition / PlayerCenterPosition / PlayerBottomPosition
│   │   └── ShieldVfx
│   └── Enemies (3 Orc + 2 Slime + 1 Boss prefab instances)
└── Pickups                      (root chứa 13 prefab instance)
    ├── Coin_1..Coin_10          (Coin.prefab; 2 coin ở khu bí mật)
    ├── HealthPickup             (HealthPickup.prefab, tại 16,1)
    ├── HealthPickup_Secret      (HealthPickup.prefab, tại 24.8,4.8)
    └── KeyPickup                (KeyPickup.prefab, tại 37.2,2.8)
```

- **Prefab**: `Enemy.prefab`, `Boss.prefab`, `Coin.prefab`, `HealthPickup.prefab`, `KeyPickup.prefab` (Player, Checkpoint, ExitDoor, Hazard để trực tiếp trong scene; `Player.prefab` làm sau nếu cần).
- **Assets**: `Assets/_Project/Sprites/Placeholder/` (sprite vuông màu, tile), `Assets/_Project/Prefabs/` (+ `PlayerSkills/` chứa 6 prefab kỹ năng), `Assets/_Project/Data/Player/Skills/` (6 `SkillDataSO`), `Assets/_Project/Scenes/Level01.unity`, `Assets/_Project/Input/PlayerInput.inputactions`.

## 7. Giao tiếp & dữ liệu

- **ScriptableObject**: `SkillDataSO` cho dữ liệu 6 kỹ năng Player (M27, asset ở `Assets/_Project/Data/Player/Skills/`); các thông số khác vẫn để `[SerializeField] private` trên component, tune trong Inspector.
- **Event C#** cho HUD và GameManager; subscribe/unsubscribe đúng vòng đời.
- **Singleton**: `GameManager`, `AudioManager`, `CombatFeedback`, `SceneFader`, `PlayerAnimationController` (đều reset an toàn với domain reload).
- **Không** `FindObjectOfType`/`Find` trong Update; reference serialize trong Inspector hoặc lấy một lần lúc `Start`.
- **Dữ liệu runtime**: HP, score, key, checkpoint nằm ở `PlayerHealth`/`GameManager`; M30 lưu/khôi phục qua `SaveSystem` (JSON), reload scene (R) đọc lại save gần nhất.

## 8. Rủi ro, giả định, quyết định

| Rủi ro                                                                                                                           | Giảm thiểu                                                                                                                                                                |
| --------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Domain reload tắt gây lỗi static `GameManager.Instance`                                                                      | Đề nghị user tắt Enter Play Mode Options khi học; code reset `Instance` trong `Awake`/`OnDestroy`                                                                |
| Input action mới không hoạt động do PlayerInput chưa gán asset/map                                                         | Ghi rõ checklist setup Inspector trong báo cáo; test log tạm khi cần                                                                                                   |
| Ground check/attack trúng nhầm collider của chính mình                                                                       | Dùng layer mask riêng (Ground/Enemy); đặt `AttackPoint`/`GroundCheck` đúng vị trí; tránh OverlapCircleAll trên layer Default                                  |
| Enemy rơi khỏi nền khi đuổi/tuần tra                                                                                        | Raycast mép nền trước khi di chuyển; giới hạn patrol point                                                                                                           |
| Player chết giữa không trung/khi đang attack                                                                                  | Respawn reset `linearVelocity`, `position`, gravity, input state, attack cooldown                                                                                       |
| Player ép vào bậc/tường rồi nhảy bị dính, không đủ độ cao                                                           | Collider Player dùng `PhysicsMaterial2D` friction 0 (tạo runtime trong `PlayerController.Awake`)                                                                      |
| HUD subscribe trễ/không cập nhật                                                                                              | Gọi cập nhật ban đầu trong `Start`; subscribe trước khi event phát; unsubscribe trong `OnDisable`                                                               |
| Rò rỉ event khi reload scene                                                                                                    | Unsubscribe trong `OnDisable`/`OnDestroy`; GameManager reset static                                                                                                     |
| Đứng trên gai mà Rigidbody2D ngủ làm `OnTriggerStay2D` không bắn lại                                                   | `Hazard` quét `OverlapBox` chủ động trong `Update`                                                                                                                |
| Pause bằng `Time.timeScale = 0` nhưng `Update` vẫn chạy (Hazard, EnemyController, skill) gây damage/đổi state khi đang pause | `GameManager` disable `PlayerController`/`EnemyController` khi pause; `Hazard` kiểm tra `IsPaused` trước khi quét; `PlayerSkillController` đã được disable khi pause |
| Dash bị chặn bởi collider quái, không xuyên được                                                                         | `DashAttackSkill` hiện chỉ tăng tốc + quét damage, **chưa** đổi `excludeLayers`; nếu cần xuyên quái phải bổ sung lại logic cũ |
| Skill/prefab tiếp tục chạy sau pause/victory                                                                                   | `PlayerSkillController` chưa chặn theo `GameState`; cần guard `Playing` + dọn instance khi pause/victory (tương tự bug M26)                              |

Các quyết định lớn được ghi trong `docs/decisions.md`.

## 9. Thứ tự triển khai đề xuất (vertical slice)

1. **M0 — Scaffold**: dựng thư mục `Assets/_Project`, layers/tags mới, input asset, placeholder sprites, scene `Level01` + URP 2D camera, tắt domain reload nếu user đồng ý.
2. **M1 — Player movement**: `PlayerController` (move, jump, coyote, buffer, variable jump), ground check, flip sprite, test trong phòng đơn giản.
3. **M2 — Level & camera**: Tilemap placeholder, bẫy/kill zone, camera follow + confiner.
4. **M3 — Combat & health**: `IDamageable`, hệ thống combat/kỹ năng Player (`PlayerSkillController` + `SkillDataSO`), `PlayerHealth`, `EnemyHealth`, knockback/invulnerability/flash.
5. **M4 — Enemy AI**: `EnemyController` FSM, prefab Orc, đặt 2 con vào màn.
6. **M5 — Interactables**: Coin, HealthPickup, KeyPickup, Checkpoint, ExitDoor, GameManager score/key/checkpoint/respawn.
7. **M6 — Game flow & HUD**: HUDController, Victory state, R restart, hoàn thiện luồng thắng/thua/hồi sinh.
8. **M7 — Playtest & polish nhẹ**: tune thông số, sửa edge case, (tùy chọn) build thử PC.

Sau khi hoàn thành MVP mới xem xét các mục Should/Could trong `docs/backlog.md`.

## 10. Hướng phát triển (chưa triển khai)

> Mục này là *to-be*, không phải as-built. Chi tiết & ưu tiên: `docs/roadmap.md` (mốc R1–R5). Các mục 1–9 phía trên chỉ mô tả hệ thống đã có code.

Các hướng kiến trúc lớn sẽ cần khi mở rộng:

- **Room-based world**: nhiều room/additive scene, camera confiner theo room, pan chuyển room (thay 1 confiner cho cả level).
- **Save & persistent state**: save đa slot JSON, persistent ID cho pickup/boss/door/NPC, save tại bench.
- **Data-driven config**: ScriptableObject cho Item/Enemy/Dialogue/Level (thay `[SerializeField]` rải rác khi dữ liệu tăng).
- **Tách cấu trúc code**: namespace + assembly definition, `Enemy` base FSM dùng chung, boss framework.
- **Hiệu năng & ổn định**: object pooling (projectile/VFX/damage number), async scene loading, automated EditMode/PlayMode tests, debug tools.
