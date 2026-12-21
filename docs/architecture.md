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
        ├──► PlayerCombat (Attack, cooldown, OverlapBox layer Enemy)
        │          └──► IDamageable.TakeDamage(1, playerPos)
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

### 3.2 PlayerCombat (`Gameplay/Player/PlayerCombat.cs`)

- **Input**: `Attack` (J), `Dash` (K), `Ultimate` (L) qua `PlayerInput.actions.FindAction(...)`; subscribe `performed` trong `OnEnable`, unsubscribe trong `OnDisable`.
- **Đánh tay (`J`)**: `TryAttack()` kiểm tra cooldown `0.35s`; `CombatDamageQuery.DamageInBox` (helper dùng chung ở `Gameplay/Combat/CombatDamageQuery.cs`) quét `Physics2D.OverlapBoxAll` tại tâm attack (vị trí `_attackPoint` mirror theo `PlayerController.IsFacingRight`, mặc định lệch `0.65` về phía trước) với `_attackSize=(1, 0.8)` trên `_enemyLayer` (layer Enemy); mỗi `GetComponentInParent<IDamageable>()` gọi `TakeDamage(1, transform.position)` một lần duy nhất (`HashSet<IDamageable>` chống trùng collider).
- **Dash xuyên quái (`K`)**: `TryDash()` (cooldown `2.5s`) gọi `PlayerController.StartDash(facing, 16, 0.16s)` rồi chạy coroutine: trong suốt cú lướt quét `OverlapBox` (`_dashHitSize=(1.2, 1.2)`, lệch `0.3` theo hướng lướt) mỗi frame, mỗi enemy chỉ nhận damage `1` một lần cho cả cú dash (`HashSet` riêng). Trong lúc dash, `Collider2D.excludeLayers` của Player được OR thêm layer Enemy để xuyên qua quái, khôi phục giá trị gốc khi kết thúc/hủy. `PlayerController.StartDash` đặt gravity 0, khóa điều khiển ngang và giữ vận tốc dash; kết thúc dash trả gravity bình thường và clamp vận tốc ngang về `moveSpeed`.
- **Mưa kiếm (`L`, ultimate)**: `TryUltimate()` (cooldown `8s`) chạy coroutine `6` nhát trong `~0.7s` (`_ultimateInterval=0.12s`), vị trí nhát trải đều từ `-3..3` quanh Player; mỗi nhát gọi `CombatFeedback.PlayUltimateStrike(position, color)` (effect placeholder SpriteRenderer 1x1 dùng chung sprite vuông của `CombatFeedback`, tự hủy sau 0.15s) và `CombatDamageQuery.DamageInCircle` bán kính `1.1`, damage `1` mỗi enemy mỗi nhát (`HashSet` clear từng nhát).
- **Cooldown/UI**: property `AttackCooldownRemaining`, `DashCooldownRemaining`, `UltimateCooldownRemaining` để HUD đọc và hiển thị.
- **Nâng cấp bằng xu (M12)**: level `1..3` cho mỗi kỹ năng (`_maxSkillLevel=3`, giá `_level2Cost=3`, `_level3Cost=6`). `TryUpgradeSkill(slot)` chỉ chạy khi `GameManager.CurrentState == Playing` và `GameManager.SpendScore(cost)` thành công; API cho HUD: `GetSkillInfo(slot)` trả `SkillInfo` (level/maxLevel/damage/strikes/cooldown/cooldownRemaining/cooldownFraction), `GetUpgradeCost`, `MaxSkillLevel`; tên và mô tả hiển thị do `UI/SkillDisplay` format. Hiệu ứng hiệu lực: Đánh tay damage `1 + (lv-1)`, cooldown ×0.7 ở Lv.3; Dash damage `1 + (lv-1)`, cooldown ×0.8 ở Lv.3; Mưa kiếm +2 nhát ở Lv.2, +1 damage/nhát ở Lv.3.
- **Config**: `_attackPoint`, `_attackSize`, `_attackDamage=1`, `_attackCooldown=0.35`; `_dashDamage=1`, `_dashCooldown=2.5`, `_dashSpeed=16`, `_dashDuration=0.16`, `_dashHitSize`, `_dashHitOffset=0.3`; `_ultimateDamage=1`, `_ultimateCooldown=8`, `_ultimateStrikes=6`, `_ultimateInterval=0.12`, `_ultimateRadius=3`, `_ultimateStrikeRadius=1.1`; `_enemyLayer`, `_playerInput`, `_playerController`.
- **Có** dùng animation event; damage xảy ra ngay khi bấm. Có `TryAttack()/TryDash()/TryUltimate()` public, `ResetAttackCooldown()` (gọi từ `PlayerHealth.Respawn`) và gizmo vẽ hitbox/ultimate khi chọn Player.
- **Feedback**: EnemyHealth tự flash màu khi trúng đòn; ultimate có effect placeholder.

### 3.3 PlayerHealth (`Gameplay/Player/PlayerHealth.cs`, implement `IDamageable`)

- **Config**: `_maxHealth=5`, `_invulnerabilityDuration=1f`, `_knockbackForce` (vd 6 lên + 4 ngang ra xa nguồn), `_respawnInvulnerability=1f`.
- **State**: `CurrentHealth`, `_invulnerableUntil`, `_isDead`, `_spriteRenderer` (flash).
- **Hành vi**:
  - `TakeDamage(int amount, Vector2 sourcePosition)`: bỏ qua nếu game không ở state `Playing` (M26), đang bất tử hoặc đã chết; trừ máu; bật bất tử 1s; knockback từ `sourcePosition`; flash sprite; invoke `OnHealthChanged`; nếu `CurrentHealth <= 0` → invoke `OnDied`.
  - `Heal(int amount)`: cộng máu, cap tại max, invoke `OnHealthChanged`.
  - `Respawn(Vector3 position)`: reset vị trí (`_rigidbody.position` + `transform.position`), `linearVelocity = zero`, `angularVelocity = 0`, `CurrentHealth = max`, bật bất tử ngắn, reset trạng thái movement và attack cooldown (`PlayerCombat.ResetAttackCooldown()`), reset trạng thái chết.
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

### 3.6 GameManager (`Core/GameManager.cs`)

- **Vai trò**: trạng thái game, điểm, chìa khóa, checkpoint hiện tại; cầu nối giữa các hệ thống.
- **Singleton** `public static GameManager Instance { get; private set; }`, gán trong `Awake`, `Instance = null` trong `OnDestroy` (và reset static nếu domain reload tắt). `Awake` đặt `Time.timeScale = 1`.
- **State**: `enum GameState { Playing, Paused, Victory }`; `bool IsPaused`; `int Score`; `int DeathCount` (M23, đếm qua `PlayerHealth.OnDied`, subscribe trong `Start`, unsubscribe `OnDestroy`); `bool HasKey`; `Vector3 CurrentRespawnPoint` (khởi tạo = vị trí start của Player lúc `Start`); `float LevelElapsedTime => Time.timeSinceLevelLoad` (M23, dùng cho Victory stats).
- **Event**: `OnScoreChanged(int)`, `OnKeyChanged(bool)`, `OnStateChanged(GameState)`, `OnVictory`, `OnLockedDoorAttempt` (báo chạm ExitDoor khi chưa có key cho HUD).
- **API**: `AddScore(int)`, `SpendScore(int)` (trừ xu khi đủ và state `Playing`, invoke `OnScoreChanged`, trả `bool`), `CollectKey()`, `SetCheckpoint(Vector3)` (cập nhật `CurrentRespawnPoint` + gọi `PlayerHealth.SetRespawnPoint`), `NotifyLockedDoorAttempt()`, `Win()`, `RestartLevel()` (`SceneManager.LoadScene` scene hiện tại). `AddScore/SpendScore/CollectKey/SetCheckpoint` bỏ qua khi state != `Playing`.
- **Victory (M5, mở rộng M26)**: `Win()` chuyển state `Victory`, zero velocity + disable `PlayerController`/`PlayerCombat`, đóng băng `Rigidbody2D` (`simulated = false`) + disable toàn bộ `EnemyController` **và `SlimeController`**, rồi invoke `OnStateChanged`/`OnVictory`. `PlayerHealth`/`RockProjectile`/`Hazard` đều bỏ qua damage khi không còn `Playing`.
- **Pause (M8, mở rộng M26)**: subscribe action `Pause` (Esc) trong `Start` (unsubscribe trong `OnDestroy`). `TogglePause()`: `Playing ↔ Paused` (bỏ qua khi `Victory`). `PauseGame()` đặt `Time.timeScale = 0`, disable `PlayerController`/`PlayerCombat` và mọi `EnemyController` **lẫn `SlimeController`** (lưu list `Behaviour` để bật lại), invoke `OnStateChanged(Paused)`. `ResumeGame()` đặt `Time.timeScale = 1`, bật lại các component đã tắt, invoke `OnStateChanged(Playing)`. `Hazard` bỏ qua quét damage khi state khác `Playing` (M26). `SetPauseInputEnabled(bool)` tạm gỡ/gắn lại handler Esc khi mở modal Settings (M26).
- **Restart**: `GameManager` subscribe action `RestartLevel` (R) từ `PlayerInput` của Player trong `Start` (unsubscribe trong `OnDestroy`); reload scene, luôn cho phép kể cả chưa Victory hoặc đang pause (đặt `Time.timeScale = 1` trước khi load) để tiện test `[ASSUMPTION]`. Reload reset toàn bộ state (HP, score, key, checkpoint, enemy, coin).
- **Về Menu (M25)**: subscribe action `ReturnToMenu` (M); chỉ khi `CurrentState == Victory` mới đặt `Time.timeScale = 1` và gọi `SceneFader.Instance.LoadScene("MainMenu")` (fallback `SceneManager.LoadScene`).

### 3.7 HUDController (`UI/HUDController.cs`)

- **UI** (`HUD Canvas` trong `Level01`, Screen Space - Overlay, `CanvasScaler` Scale With Screen Size 1920x1080 match 0.5): 5 `UnityEngine.UI.Text` (font built-in `LegacyRuntime.ttf`, thêm `Shadow`; không dùng TMP vì project chưa import TMP Essentials):
  - `Health Text` (góc trên trái, M24): `♥♥♥♥♥  5/5` (tim đầy/rỗng theo HP); màu kem bình thường, đỏ + nhấp nháy alpha khi HP ≤ `_lowHealthThreshold=2`.
  - `Score Text`: `Coins: n` (ban đầu `Coins: 0`, màu vàng).
  - `Key Text`: `Key: No/Yes` (xám khi chưa có, xanh lá khi có).
  - `Message Text` (giữa màn): rỗng lúc đầu; hiện "Cần chìa khóa!" trong 2s rồi tự ẩn; hiện `VICTORY!` vĩnh viễn khi Victory (không tự ẩn).
  - `Hint Text` (góc dưới phải): `Nhấn R để chơi lại` (luôn hiển thị).
- **Skill Bar (`SkillSlotUI`, M18)**: thanh 3 ô ở giữa dưới màn (`Skill Slot J/K/L`, mỗi ô 84x84, viền `Outline` vàng). Mỗi slot gồm: `Icon` (màu theo kỹ năng + số 1/2/3), `Cooldown Overlay` (`Image` Filled Radial360, đen alpha 0.72), `Cooldown Text` (số giây), `Key Label` (J/K/L), `Level Text` (`Lv.n` hoặc `MAX`), `Name Text`. `HUDController._skillSlots[3]` cập nhật mỗi frame từ `PlayerCombat.GetSkillInfo(i)`; viền chuyển xám khi đang cooldown, vàng khi sẵn sàng.
- **Skill Panel (M9, nâng cấp M12)**: (giữa màn, 1100x640, nền tối) là "cây kỹ năng": title `CÂY KỸ NĂNG`, 3 entry (`_skillEntryTexts`) hiển thị tên, `Lv.n/3`, hiệu ứng hiện tại và giá nâng cấp; hint `Nhấn 1/2/3 để nâng cấp · Tab để đóng`; mặc định ẩn, toggle bằng action `SkillPanel` (Tab) khi state = `Playing`; tự ẩn khi Paused/Victory. Trong panel, action `UpgradeSkill1/2/3` (phím 1/2/3) gọi `PlayerCombat.TryUpgradeSkill(0/1/2)`; entry cập nhật mỗi frame khi panel mở.
- **Pause Panel (M8)**: GameObject con phủ toàn màn (RectTransform stretch, `Image` đen alpha 0.7, raycastTarget off) chứa `Pause Title` ("TẠM DỪNG", 80pt, vàng) và `Pause Hint` ("Nhấn Esc để tiếp tục", 40pt, trắng). Mặc định ẩn; HUD bật/tắt theo state; luôn là sibling cuối để đè lên Skill Panel.
- **Victory Panel (M23)**: GameObject con phủ toàn màn (RectTransform stretch, `Image` đen alpha 0.78, raycastTarget off), mặc định ẩn. Chứa `Victory Title` ("CHIẾN THẮNG!", 96pt, vàng), `Victory Stats` (44pt, trắng; HUD điền `Xu`, `Số lần chết`, `Thời gian mm:ss` từ `GameManager.Score/DeathCount/LevelElapsedTime`) và `Victory Hint` ("Nhấn R để chơi lại", 36pt). `HUDController.HandleVictory` bật panel (fallback sang `Message Text` nếu chưa gán panel), xoá message và ẩn hint góc; state khác Victory thì tắt panel.
- **Reference serialize**: `_playerHealth`, `_playerCombat`, `_playerInput`, `_gameManager`, các text trên, `_skillSlots`, `_skillEntryTexts`, `_skillPanel`, `_pausePanel`; `_lockedDoorMessage`, `_victoryMessage`, `_restartHint`, `_messageDuration=2`.
- **Vòng đời**: `Awake` fallback tìm `PlayerHealth`/`PlayerCombat`/`PlayerInput`/`GameManager.Instance`; `OnEnable` subscribe event + action `SkillPanel` (cờ `_subscribed` chống trùng); `Start` subscribe lại nếu cần + `RefreshAll()` + set hint; `OnDisable` unsubscribe toàn bộ; `Update` tự ẩn message hết hạn + cập nhật skill bar/panel.
- **Event**: `PlayerHealth.OnHealthChanged`; `GameManager.OnScoreChanged/OnKeyChanged/OnStateChanged/OnVictory/OnLockedDoorAttempt`. `OnStateChanged(Victory)`/`OnVictory` đều gọi hiển thị `VICTORY!` (idempotent); `OnStateChanged(Paused)` bật `Pause Panel`, `OnStateChanged(Playing)` tắt panel và xoá message; `OnLockedDoorAttempt` hiện thông báo khóa 2s.
- **Tutorial (M10)**: `TutorialHint` gọi `ShowTutorialMessage(message, duration)` (public) → hiện trong `Message Text` 2.5s, bỏ qua khi đã Victory.
- **Không** dùng button/click trong MVP → chưa cần EventSystem; nếu thêm UI click sau này phải dùng `InputSystemUIInputModule`.

### 3.8 Camera

- Object `CinemachineCamera` target = Player; `CinemachinePositionComposer` (Damping 0.6, tắt DeadZone/HardLimits/Lookahead để camera bám tâm Player) + `CinemachineConfiner2D` dùng PolygonCollider2D bao quanh level (object `CameraBounds`, layer mặc định, hiện `x[-8..58], y[-5..8]`).
- Ortho size = 5 `[ASSUMPTION]`; `Main Camera` có `CinemachineBrain`.

### 3.9 Input Asset

- File mới: `Assets/_Project/Input/PlayerInput.inputactions` (không sửa `Assets/Settings/InputSystem_Actions.inputactions`).
- Action map `Player`:
  - `Move` (Value, Vector2): composite WASD (chỉ A/D) + Arrow Left/Right.
  - `Jump` (Button): Space.
  - `Attack` (Button): J.
  - `RestartLevel` (Button): R.
  - `Pause` (Button): Esc (M8).
  - `Dash` (Button): K, `Ultimate` (Button): L, `SkillPanel` (Button): Tab (M9).
  - `UpgradeSkill1/2/3` (Button): 1/2/3 — chỉ dùng khi `Skill Panel` đang mở (M12).
  - `ReturnToMenu` (Button): M — chỉ xử lý khi Victory (M25).
- `PlayerInput` trên Player: Actions = asset trên, Default Map = `Player`, Behavior = **Invoke C# Events**.

### 3.10 Game feel & feedback (`Utilities/`, M13)

- **`CameraShake.cs`** (Main Camera, `[DefaultExecutionOrder(1000)]`): trauma-based shake, `Shake(amount)` cộng dồn clamp 0..1; `LateUpdate` giảm trauma theo `Time.unscaledDeltaTime` và cộng offset ngẫu nhiên vào transform sau khi CinemachineBrain cập nhật. `Instance` reset trong `Awake`/`OnDestroy`.
- **`CombatFeedback.cs`** (trên `GameManager` object): singleton, tạo sprite vuông trắng runtime; API:
  - `PlayEnemyHit(position, color, damage)`: `GameManager.TriggerHitStop(0.04s)` + shake 0.35 + particle + damage number.
  - `PlayPlayerHit(position)`: hit stop 0.06s + shake 0.7 + particle đỏ.
  - `PlaySlash(center, size)`, `PlayDashTrail(position, flipX)`, `PlayLandingDust(position)`.
  - Effect dùng `Time.unscaledDeltaTime` nên vẫn chạy trong hit stop; tự destroy sau lifetime (particle 0.35s, damage text 0.6s, slash 0.12s, trail 0.2s).
- **`GameManager.TriggerHitStop(duration)`**: coroutine `Time.timeScale = 0` trong `duration` realtime rồi trả `1` (trừ khi đang Paused); bỏ qua khi không ở state `Playing`.
- **Hook**: `EnemyHealth.TakeDamage` → `PlayEnemyHit`; `PlayerHealth.TakeDamage` → `PlayPlayerHit`; `PlayerCombat.TryAttack` → `PlaySlash`; `PlayerCombat` dash coroutine → `PlayDashTrail`; `PlayerController` khi tiếp đất → `PlayLandingDust`.

### 3.11 Audio (`Core/AudioManager.cs`, M14)

- **`AudioManager`** singleton trên object `GameManager`; 2 `AudioSource` (SFX, Music) tự tạo trong `Awake` nếu chưa gán; volume serialize (`_sfxVolume=0.7`, `_musicVolume=0.18`).
- **Tổng hợp clip bằng code** (44.1kHz mono, không cần file ngoài): 13 SFX (`Jump`, `Attack`, `Hit`, `Hurt`, `Dash`, `Ultimate`, `Coin`, `Health`, `Key`, `Checkpoint`, `Locked`, `Victory`, `Landing`) bằng sóng vuông/sine/tam giác/saw/noise + envelope; nhạc nền loop ~17s (8 bar, 112 BPM, bass triangle + lead square + hat noise + kick).
- **API**: `PlayJump/PlayAttack/.../PlayVictory`; `LastPlayedSfx`, `GetPlayCount(name)` (phục vụ test); `MusicClip`, `SfxClipCount`, `MusicPaused`.
- **Vòng đời**: `Start` phát nhạc; subscribe `GameManager.OnStateChanged` (Pause/UnPause/Stop theo `Paused`/`Playing`/`Victory`) và `OnVictory` (fanfare); hủy toàn bộ `AudioClip` trong `OnDestroy`.
- **Hook**: `PlayerController` (jump/landing), `PlayerCombat` (attack/dash/ultimate), `EnemyHealth` (hit), `PlayerHealth` (hurt/kill), `Coin`/`HealthPickup`/`KeyPickup`/`Checkpoint`/`ExitDoor`.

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
  - `PlayAttackPunch()` (gọi từ `PlayerCombat.TryAttack`) → punch ngang.
- Scale/position chỉ tác động `Visual`, không ảnh hưởng `BoxCollider2D` hay hitbox. Khi pause (`timeScale = 0`) animation đứng yên.

### 3.14 2D lighting (`TorchFlicker`, scene lighting, M17)

- Material `Universal Render Pipeline/2D/Sprite-Lit-Default` (từ package URP) gán cho `TilemapRenderer` của `Tilemap_Ground` và toàn bộ `SpriteRenderer` trong `Decor` (36 object). Flame/glow của đuốc, actor và background giữ unlit.
- 4 đuốc có `Light2D` point trên `Torch_Flame`: màu ấm `(1, 0.72, 0.35)`, intensity `1.3`, inner `0.3`, outer `5`, falloff `0.5`, `blendStyleIndex = 0`. `TorchFlicker._light` điều chỉnh intensity bằng Perlin noise.
- `Global Light 2D` vẫn giữ để tilemap/decor không bị tối; actor unlit luôn sáng rõ.

### 3.15 Menu, settings & scene flow (M24/M25)

- **`MainMenuController`** (`UI/`, trên object `Main Menu` trong `MainMenu.unity`): dựng Canvas overlay + background + title "HERO ESCAPE" + 3 option text (`Chơi/Cài đặt/Thoát`) + hint bằng code trong `Awake`; tự tạo thêm Camera nếu scene chưa có. Điều hướng `Keyboard.current` W/S/↑/↓, xác nhận Enter/Space. `Chơi` → `SceneFader.LoadScene("Level01")`; `Cài đặt` → mở `SettingsPanel`; `Thoát` → `Application.Quit` (trong Editor dừng Play).
- **`SettingsPanel`** (`UI/`): UI dựng runtime (Image phủ màn, title, 4 dòng `Âm lượng SFX / Âm lượng nhạc / Toàn màn hình / Quay lại`, hint). `SettingsPanel.Show(parent, onClosed)` tạo panel dưới Canvas truyền vào và đặt lên trên cùng. Phím W/S chọn dòng, A/D chỉnh (âm lượng ±0.1, fullscreen bật/tắt), Enter xác nhận, Esc đóng. Dùng chung cho Main Menu và Pause menu. Nếu `GameManager` tồn tại và không còn `Paused` thì panel tự đóng.
- **`PauseMenuController`** (`UI/`, gắn trên `Pause Panel`): khi panel được bật lần đầu, dời `Pause Hint` xuống `y=-330`, dựng 4 nút `Tiếp tục / Chơi lại / Cài đặt / Về Menu` (Button + Text runtime), tạo `EventSystem` + `InputSystemUIInputModule` (gọi `AssignDefaultActions`) nếu chưa có. Điều hướng W/S + Enter; các nút gọi `ResumeGame`, `RestartLevel`, mở `SettingsPanel`, hoặc `SceneFader.LoadScene("MainMenu")`. Khi mở Settings, controller gọi `GameManager.SetPauseInputEnabled(false)` để Esc chỉ đóng modal, bật lại khi đóng (M26).
- **`SceneFader`** (`Core/`): singleton `DontDestroyOnLoad`, tự bootstrap bằng `[RuntimeInitializeOnLoadMethod(BeforeSceneLoad)]`; dựng Canvas sorting 1000 + Image đen phủ màn. `LoadScene(name)`: fade đen `0.35s` (unscaled time) → `Time.timeScale = 1` → `SceneManager.LoadScene` → fade trong. `FadeIn()` cho đầu scene.
- **`GameSettings`** (`Core/`, static): PlayerPrefs keys `settings.sfxVolume`, `settings.musicVolume`, `settings.fullscreen` (mặc định 0.7 / 0.18 / trạng thái hiện tại). Setter áp dụng ngay (`AudioManager.SetSfxVolume/SetMusicVolume`, `Screen.fullScreen`) và `Save()`. `Apply()` gọi khi `AudioManager` khởi tạo.
- **Build Settings**: `MainMenu` index 0, `Level01` index 1.

## 4. Entity & state

| Entity            | States                                                            | Chuyển state chính                                                         | Ghi chú                                                                                                     |
| ----------------- | ----------------------------------------------------------------- | ---------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------ |
| Player (movement) | đứng/chạy, bay lên, rơi                                      | input Move; grounded; Space; hết coyote/buffer                              | Không Animator trong MVP                                                                                    |
| Player (health)   | Sống, Bất tử tạm thời, Chết→Respawn                        | nhận damage; hết invuln; HP=0/kill                                         | Invuln 1s sau hit                                                                                            |
| Player (combat)   | Sẵn sàng / cooldown từng kỹ năng, đang dash, đang ultimate | J/K/L; hết cooldown; dash/ultimate kết thúc                               | 3 kỹ năng; panel cây kỹ năng Tab                                                                        |
| Enemy Orc         | Patrol, Chase, Attack, Hurt, Dead                                 | thấy player trong range; ở gần; nhận damage; HP=0                        | 3 instance trong màn                                                                                        |
| Enemy Slime       | Idle/hop, Hurt, Dead                                              | hop theo nhịp; thấy player → nhảy về phía player; contact damage; HP=0 | 2 instance; HP 2; không rơi mép nền                                                                      |
| GameManager       | Playing, Paused, Victory                                          | Esc toggle pause; ExitDoor + có key; R reload                               | Victory khóa player + enemy; Pause đặt timeScale 0 và khóa player + enemy; R reload luôn được phép |

## 5. Layer / Tag / Physics

Giữ layer hiện có: 3 `Enemy`, 5 `UI`, 6 `Ground`. **Thêm layer mới** trong TagManager: 7 `Player`, 9 `Hazard`, 10 `Collectible` (8 có thể để trống hoặc `OneWayPlatform` dự phòng).

| Layer            | Dùng cho              | Quan hệ va chạm / query                                                 |
| ---------------- | ---------------------- | ------------------------------------------------------------------------- |
| Ground (6)       | Tilemap sàn, platform | Player ground check; enemy mép nền; va chạm vật lý với Player/Enemy |
| Player (7)       | Player collider        | Hazard/Collectible/Checkpoint/ExitDoor trigger; Enemy attack range        |
| Enemy (3)        | Enemy collider         | PlayerCombat OverlapBox; Player/Enemy va chạm                            |
| Hazard (9)       | Gai/bẫy               | Trigger damage Player                                                     |
| Collectible (10) | Coin/Potion/Key        | Trigger với Player                                                       |
| UI (5)           | Canvas                 | Không va chạm physics                                                   |

- Tag dùng: `Player` (và `Enemy`, `Ground` đã có) khi cần `CompareTag`; ưu tiên layer mask cho physics query.
- Physics2D giữ cấu hình hiện tại (`QueriesHitTriggers = 1`, `QueriesStartInColliders = 1`) → query của PlayerCombat/ground check phải lọc layer chính xác để không tự trúng mình.
- Rigidbody2D Player: Dynamic, gravityScale 3, Freeze Rotation Z, Interpolate, collision detection Continuous (tùy chọn). Enemy: Dynamic, Freeze Rotation Z, gravity 1, Interpolate.

## 6. Cấu trúc scene & prefab

```text
Level01.unity
├── --- SYSTEMS ---
│   ├── GameManager                (GameManager + CombatFeedback + AudioManager, refs Player/PlayerInput)
│   ├── Main Camera                (Camera + CinemachineBrain + CameraShake)
│   ├── CinemachineCamera          (target Player, PositionComposer, Confiner2D)
│   ├── CameraBounds               (BoxCollider2D/PolygonCollider2D)
│   └── HUD Canvas                 (Canvas Overlay + CanvasScaler + GraphicRaycaster + HUDController; 6 Text con: Health/Score/Key/Message/Hint/Skill; Skill Panel; Pause Panel)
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
├── --- ACTORS ---
│   ├── Player  (prefab instance)  (Rigidbody2D, BoxCollider2D, PlayerInput, PlayerController, PlayerCombat, PlayerHealth, ActorAnimation)
│   │   ├── Visual            (SpriteRenderer)
│   │   ├── GroundCheck
│   │   └── AttackPoint
│   └── Enemies (3 Orc + 2 Slime prefab instances)
└── Pickups                      (root chứa 13 prefab instance)
    ├── Coin_1..Coin_10          (Coin.prefab; 2 coin ở khu bí mật)
    ├── HealthPickup             (HealthPickup.prefab, tại 16,1)
    ├── HealthPickup_Secret      (HealthPickup.prefab, tại 24.8,4.8)
    └── KeyPickup                (KeyPickup.prefab, tại 37.2,2.8)
```

- **Prefab**: `Enemy.prefab`, `Coin.prefab`, `HealthPickup.prefab`, `KeyPickup.prefab` (Player, Checkpoint, ExitDoor, Hazard để trực tiếp trong scene; `Player.prefab` làm sau nếu cần).
- **Assets**: `Assets/_Project/Sprites/Placeholder/` (sprite vuông màu, tile), `Assets/_Project/Prefabs/`, `Assets/_Project/Scenes/Level01.unity`, `Assets/_Project/Input/PlayerInput.inputactions`.

## 7. Giao tiếp & dữ liệu

- **Không dùng ScriptableObject trong MVP** để giữ đơn giản; mọi thông số để `[SerializeField] private` trên component, tune trong Inspector.
- **Event C#** cho HUD và GameManager; subscribe/unsubscribe đúng vòng đời.
- **Singleton duy nhất**: `GameManager` (reset an toàn với domain reload).
- **Không** `FindObjectOfType`/`Find` trong Update; reference serialize trong Inspector hoặc lấy một lần lúc `Start`.
- **Dữ liệu runtime**: HP, score, key, checkpoint nằm ở `PlayerHealth`/`GameManager`, reset khi reload scene (R).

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
| Pause bằng `Time.timeScale = 0` nhưng `Update` vẫn chạy (Hazard, EnemyController) gây damage/đổi state khi đang pause | `GameManager` disable `PlayerController`/`PlayerCombat`/`EnemyController` khi pause; `Hazard` kiểm tra `IsPaused` trước khi quét                            |
| Dash bị chặn bởi collider quái, không xuyên được                                                                         | `PlayerCombat` tạm OR layer Enemy vào `Collider2D.excludeLayers` của Player trong lúc dash và khôi phục sau; damage dùng `OverlapBox` riêng nên vẫn trúng |
| Ultimate/dash coroutine tiếp tục chạy sau pause/victory                                                                        | `PlayerCombat.OnDisable` stop toàn bộ coroutine kỹ năng và khôi phục collision layers; `PlayerController.OnDisable` kết thúc dash                              |

Các quyết định lớn được ghi trong `docs/decisions.md`.

## 9. Thứ tự triển khai đề xuất (vertical slice)

1. **M0 — Scaffold**: dựng thư mục `Assets/_Project`, layers/tags mới, input asset, placeholder sprites, scene `Level01` + URP 2D camera, tắt domain reload nếu user đồng ý.
2. **M1 — Player movement**: `PlayerController` (move, jump, coyote, buffer, variable jump), ground check, flip sprite, test trong phòng đơn giản.
3. **M2 — Level & camera**: Tilemap placeholder, bẫy/kill zone, camera follow + confiner.
4. **M3 — Combat & health**: `IDamageable`, `PlayerCombat`, `PlayerHealth`, `EnemyHealth`, knockback/invulnerability/flash.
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
