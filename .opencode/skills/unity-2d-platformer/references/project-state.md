# Trạng thái project Hero-Escape (snapshot)

Cập nhật lần cuối: 2026-12-19. Kiểm tra lại nếu code/scene đã thay đổi.

## 1. Scene hiện tại — `Assets/Scenes/SampleScene.unity`

Scene duy nhất, có trong Build Settings. Các object chính:

| Object | Layer / Tag | Components / Ghi chú |
|---|---|---|
| `Player` | 0 / `Player` | `Rigidbody2D` (Dynamic, gravity 1, interpolate, freeze rotation Z), `BoxCollider2D`, `SpriteRenderer`, `Animator` (`PlayerAnimate`), `PlayerInput` (asset `PlayerInput.inputactions`, Invoke C# Events), `PlayerController`, `PlayerCombat`, `PlayerAnimation`. Children: `GroundCheck`, `AttackPoint`. |
| `Enemy` | 3 / Untagged | `SpriteRenderer`, `BoxCollider2D`, `EnemyHealth` (`_maxHealth = 100`), `EnemyController`, Animator dùng `EnemyAnimate` (controller đang **rỗng**, chưa có state). |
| `Enemy2` | 0 / `Enemy` tag | Chỉ có `BoxCollider2D`, chưa có sprite/script — bản nháp chưa hoàn thiện. |
| `Ground` | 6 / Untagged | `SpriteRenderer` + `BoxCollider2D` (không có Rigidbody2D). |
| `Main Camera` | 0 / `MainCamera` | Camera + URP 2D camera data (+ âm thanh). |
| `Global Light 2D` | 0 / Untagged | Light 2D toàn cục. |
| `CinemachineCamera` | 0 / Untagged | Cinemachine 3: follow Player, orthographic size 2.8, dead zone/hard limits, confiner dùng collider `CameraBounding`. |
| `CameraBounding` | 0 / Untagged | PolygonCollider2D (shape cho Cinemachine Confiner). |

Giá trị serialize hiện tại trên Player:

- `PlayerController`: `moveSpeed = 4.7`, `jumpForce = 6.38`, `groundCheck = GroundCheck`, `groundCheckRadius = 0.2`, `groundLayer` = layer 6 (`m_Bits: 64`).
- `PlayerCombat`: `_attackPoint = AttackPoint`, `_attackRange = 0.65`, `_attackDamage = 25`, `_attackCooldown = 0.4`, `_enemyLayer` = layer 3 (`m_Bits: 8`).
- Rigidbody2D của Player: `m_BodyType: 0` (Dynamic), `m_GravityScale: 1`, `m_Interpolate: 1`, `m_Constraints: 4` (Freeze Rotation).

Chưa có trong scene: Tilemap, UI/Canvas/EventSystem, checkpoint, collectible, audio, prefab.

## 2. Scene settings & layers

`ProjectSettings/TagManager.asset`:

- Tags: `Enemy`, `Ground`.
- Layers: 0 Default, 1 TransparentFX, 2 Ignore Raycast, **3 Enemy**, 4 Water, **5 UI**, **6 Ground**.
- Sorting layer: chỉ `Default`. Render pipeline: `Default`.

`ProjectSettings/Physics2DSettings.asset`:

- Gravity `(0, -9.81)`, Simulation Mode = FixedUpdate (0).
- `QueriesHitTriggers = 1`, `QueriesStartInColliders = 1`, `AutoSyncTransforms = 0`.

`ProjectSettings/EditorSettings.asset`:

- `m_SerializationMode: 2` (Force Text) — YAML scene/asset đọc/sửa được nhưng vẫn phải cẩn thận GUID/fileID.
- `m_LineEndingsForNewScripts: 0` (OS native? file hiện tại dùng LF).
- `m_EnterPlayModeOptionsEnabled: 1`, `m_EnterPlayModeOptions: 1` → **Disable Domain Reload**.

## 3. Script hiện có (toàn bộ trong `Assembly-CSharp`, không namespace)

| File | Vai trò / ghi chú |
|---|---|
| `Assets/Scripts/Gameplay/Player/PlayerController.cs` | Di chuyển ngang bằng `rb.linearVelocity` trong `FixedUpdate`, ground check vòng tròn `OverlapCircle`, nhảy trong event `performed` của action `Jump` (chỉ khi grounded), flip bằng `localScale.x *= -1`. Field style không prefix (`moveSpeed`…). |
| `Assets/Scripts/Gameplay/Player/PlayerCombat.cs` | Event `Attack`: cooldown `Time.time`, trigger anim `isAttack`, `Physics2D.OverlapCircleAll` trên `_enemyLayer`, gọi `IDamageable.TakeDamage`. Còn `Debug.Log`/`Debug.LogWarning` debug. |
| `Assets/Scripts/Gameplay/Player/PlayerAnimation.cs` | Wrapper Animator: `SetFloat("Speed", ...)`, `SetTrigger("isAttack")`. |
| `Assets/Scripts/Gameplay/Player/IDamageable.cs` | Interface `void TakeDamage(int damageAmount)` (chưa có namespace, file đặt trong thư mục Player). |
| `Assets/Scripts/Gameplay/Player/EnemyHealth.cs` | Implement `IDamageable`; `_maxHealth = 100`; trừ máu, `Destroy(gameObject)` khi ≤ 0; còn `Debug.Log`. (Đặt nhầm thư mục Player dù là của Enemy.) |
| `Assets/Scripts/Gameplay/Enemy/EnemyController.cs` | Stub: chỉ log trong `Awake` và method `Destroy()` (lưu ý: `Destroy` trùng tên với `Object.Destroy` nếu gọi trong class? hiện chỉ là method thường). |

Thư mục trống (chỉ có `.meta`): `Scripts/Core`, `Scripts/UI`, `Scripts/Utilities`, `Prefabs/*`, `Audio/*`, `Materials`.

## 4. Input — `Assets/Input/PlayerInput.inputactions` (GUID `d094888b4d287504ab82d23343336bd4`)

- Action map `Player` (dùng bởi `PlayerInput` trên Player; behavior `Invoke C# Events`).
- Các action đang có:

| Action | Type | Bindings chính |
|---|---|---|
| `Move` | Value (Vector2) | WASD (composite 2D), Arrow keys, gamepad left stick, joystick, XR |
| `Look` | Value (Vector2) | right stick, pointer delta, joystick hat |
| `Jump` | Button | Space, gamepad South, **và phím W** |
| `Attack` | Button | **chỉ phím J** (chưa có gamepad) |
| `Sprint` | Button | Left Shift, gamepad left stick press, XR trigger |
| `Crouch` | Button | C, gamepad East |
| `Interact` | Button (Hold) | E, gamepad North |
| `Previous` / `Next` | Button | 1 / 2, dpad left/right |

- Action map `UI` có sẵn các action chuẩn.
- Asset khác: `Assets/Settings/InputSystem_Actions.inputactions` (GUID `2bcd2660ca9b64942af0de543d8d7100`) là project-wide input actions (tham chiếu trong `EditorBuildSettings.m_configObjects`), `Assets/Settings/Test.inputactions` chưa dùng.

## 5. Animation

- Player controller `Assets/Animations/Player/PlayerAnimate.controller`:
  - Parameters: `isRunning` (bool — chưa được code sử dụng), `Speed` (float), `isAttack` (Trigger).
  - States: `Idle` (default), `Run`, `Attack`. Transition dựa trên `Speed` (so sánh >/< ngưỡng) và `isAttack`.
- Enemy controller `Assets/Animations/Enemy/EnemyAnimate.controller`: **rỗng** — chưa có parameter, chưa có state, `m_DefaultState = 0`. Clips `Idle/Run/Attack` có sẵn.
- Sprite sheet nhân vật `human_base.png`, `orc_base.png`: import `spriteMode: 2` (Multiple), PPU 16, filter Point, textureType Sprite (2D). Các sprite con được cắt sẵn trong `.meta` và Animator/clips tham chiếu tới.

## 6. Art & Tilemap

- `Assets/Tilemaps/`: 6 PNG của bộ Mossy (`TileSet`, `BackgroundDecoration`, `FloatingPlatforms`, `MossyHills`, `Hanging Plants`, `Decorations&Hazards`) — **chỉ mới có ảnh**, chưa có Tile asset, Tile Palette hay Tilemap object.
- PNG được track bằng **Git LFS**; nếu môi trường không có `git-lfs` thì file chỉ là text con trỏ (`version https://git-lfs.github.com/spec/v1`). Không sửa tay.

## 7. Vấn đề/tech debt đã biết

1. `Jump` đang bind cả phím **W**, trùng với `Move` lên trên → bấm W vừa đi lên vừa nhảy. Nên bỏ binding W của Jump (chỉ giữ Space + gamepad South).
2. `PlayerController`:
   - Nhảy kích hoạt ngay trong `OnJump` khi `performed`, chưa có coyote time, jump buffer, variable jump height, gravity fall multiplier.
   - Ground check chỉ `OverlapCircle` mỗi `FixedUpdate`; `QueriesStartInColliders = true` có thể tự bắt collider của Player nếu layer mask sai (hiện mask chỉ layer Ground nên tạm ổn).
   - Chưa có kiểm tra `groundCheck == null` khi chạy (chỉ có trong gizmo).
   - Flip bằng `localScale.x *= -1` làm đảo cả `AttackPoint` (đúng ý) nhưng nên cẩn thận nếu sau này thêm child không muốn đảo.
   - Chưa có animation cho trạng thái nhảy/rơi/land.
3. `PlayerCombat`:
   - `OverlapCircleAll` + `GetComponent<IDamageable>()` trên chính collider hit → nếu hitbox nằm ở child object sẽ không tìm thấy; nên dùng `GetComponentInParent<IDamageable>()`.
   - Còn log debug `"2. Số mục tiêu..."`, `"3. Đánh trúng..."`.
   - Chưa có gamepad binding cho `Attack`; attack chưa gắn với animation event (damage xảy ra ngay khi bấm).
4. `EnemyHealth`/`IDamageable` nằm trong thư mục `Gameplay/Player` (đặt nhầm chỗ); `EnemyHealth` destroy ngay lập tức, chưa có animation chết/hit feedback/knockback; Player chưa có health/`IDamageable`.
5. `EnemyController` mới là stub, chưa có AI, chưa có `Rigidbody2D`; `Enemy2` là object nháp (layer 0, tag Enemy, không sprite/script).
6. Enemy Animator controller rỗng dù clip đã có.
7. Chưa có prefab cho Player/Enemy (đang là object trực tiếp trong scene), chưa có tilemap/level, UI, audio, game flow.
8. Không có asmdef/test; Enter Play Mode Option tắt domain reload → cẩn thận static state.
