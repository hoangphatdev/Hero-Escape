# Blueprint phát triển 2D platformer (Hero Escape)

> **Lưu ý:** Project đã được dọn sạch để bắt đầu game mới từ đầu. Các tên file/field/binding nhắc trong tài liệu này (PlayerController, `PlayerInput.inputactions`, phím W trùng Jump, `Speed`/`isAttack`…) xuất phát từ prototype học tập cũ và **không còn tồn tại**. Hãy dùng tài liệu như gợi ý thiết kế/triển khai cho game mới; khi tạo code thật, đối chiếu với `docs/GDD.md`, `docs/architecture.md` và `references/project-state.md`.

Tài liệu gợi ý hướng triển khai theo giai đoạn. **Không làm hết một lúc** — mỗi bước phải chạy được và được user kiểm tra trong Unity trước khi sang bước sau. Agent có thể đề xuất điều chỉnh cho phù hợp yêu cầu cụ thể của user.

---

## Phase 1 — Movement feel (ưu tiên cao nhất)

Mục tiêu: điều khiển nhân vật "đã tay" trước khi thêm nội dung.

### 1.1. Sửa input W trùng Jump

Trong `Assets/Input/PlayerInput.inputactions`, action `Jump` đang có binding `<Keyboard>/w`. Bỏ binding này (giữ Space + gamepad South). Nhắc user kiểm tra lại trong Input Actions editor. Không đổi tên action `Jump`/`Move`.

### 1.2. Coyote time + Jump buffer + Variable jump height

Thiết kế trong `PlayerController` (hoặc tách `PlayerJump` nếu file phình to):

- **Coyote time**: sau khi rời mặt đất còn `_coyoteTime` (vd 0.1s) vẫn cho phép nhảy. Đếm bằng timer `Time.deltaTime` trong `Update` hoặc kiểm tra `Time.time - lastGroundedTime <= coyoteTime`. Reset timer khi grounded.
- **Jump buffer**: bấm nhảy trước khi chạm đất trong `_jumpBufferTime` (vd 0.1s) thì khi chạm đất tự nhảy. Lưu `lastJumpPressedTime = Time.time` ở event `performed` của `Jump`; trong `FixedUpdate` nếu grounded + trong buffer → nhảy.
- **Variable jump height**: khi nhả nút nhảy (`jumpAction.canceled`) hoặc vận tốc Y bắt đầu giảm, cắt vận tốc lên (vd `rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f)`) để nhảy thấp; khi đang giữ thì giữ độ cao đầy đủ. Có thể dùng `gravityScale` multiplier khi đang rơi (`rb.linearVelocity.y < 0`) để rơi nhanh hơn.
- Dùng `InputAction` cho `Jump`: subscribe thêm `jumpAction.canceled` trong `OnEnable` và unsubscribe trong `OnDisable`.
- Vẫn giữ `rb.linearVelocity` (Unity 6) và xử lý vật lý trong `FixedUpdate`.

### 1.3. Ground check chắc hơn

- Có thể thay `OverlapCircle` bằng `Physics2D.BoxCast`/`OverlapBox` nhỏ dưới chân (dùng `ContactFilter2D` hoặc `OverlapBox` với `groundLayer`) để ổn định hơn khi đứng mép.
- Kiểm tra `groundCheck == null` và log cảnh báo.
- Vẽ gizmo `OnDrawGizmosSelected` như hiện có.

### 1.4. Animation

- Thêm parameter `IsGrounded`, `VerticalVelocity` (hoặc `IsJumping`/`IsFalling`) vào `PlayerAnimate.controller`, tạo state/clip `Jump`, `Fall`, `Land` (có thể tận dụng frame có sẵn hoặc tạm để trống).
- Cập nhật `PlayerAnimation` bằng `StringToHash`; gọi từ `PlayerController.Update`.
- Lưu ý: `Speed` hiện nhận `Mathf.Abs(moveInput.x)`.

### 1.5. One-way platform & tốc độ rơi

- One-way platform: dùng `PlatformEffector2D` (Surface Arc ~170, Use One Way) + `EdgeCollider2D`/`BoxCollider2D` trên layer `Ground` (hoặc layer `OneWayPlatform` riêng nếu thêm layer — phải xin user cập nhật TagManager). Cho phép rơi xuyên khi bấm Crouch/Down + Jump.
- Chưa cần làm ngay nếu chưa có tilemap.

---

## Phase 2 — Combat, health & enemy

### 2.1. Player health

- Tạo `PlayerHealth : MonoBehaviour, IDamageable` trong `Gameplay/Player/`:
  - `[SerializeField] private int _maxHealth = 100; int CurrentHealth { get; }`
  - `TakeDamage(int damage)` → trừ máu, bật invulnerability timer (vd 0.8s), knockback nhẹ, flash sprite (đổi màu/alpha), phát event `OnHealthChanged`/`OnDamaged`/`OnDied`.
  - Bất tử tạm thời bằng timer, tránh nhận damage liên tục mỗi frame.
  - Khi chết: gọi event cho `GameManager`/respawn (chưa cần tự reload scene nếu chưa có flow).
- Có thể thêm `IDamageable` với `TakeDamage(int, Vector2 knockbackDir)` hoặc method mở rộng — nhưng nếu đổi interface phải sửa tất cả implement (`EnemyHealth`) trong cùng thay đổi.

### 2.2. Cải thiện đánh & nhận

- `PlayerCombat`: bỏ log debug; đổi sang `GetComponentInParent<IDamageable>()`; cân nhắc kiểm tra null `_attackPoint`.
- Gắn damage theo **animation event** (hoặc delay ngắn) để khớp clip Attack thay vì trừ máu ngay khi bấm (tùy yêu cầu).
- Thêm gamepad binding cho `Attack` (vd `<Gamepad>/buttonWest`) trong `PlayerInput.inputactions`.
- Hit feedback: flash trắng/đỏ bằng coroutine đổi `SpriteRenderer.color`, knockback nhẹ bằng `Rigidbody2D`, Camera Shake (Cinemachine Impulse) là optional.

### 2.3. Enemy AI (`EnemyController`)

Thiết kế FSM đơn giản (enum state) trong `Gameplay/Enemy/`:

- States: `Idle`, `Patrol`, `Chase`, `Attack`, `Hurt`, `Dead`.
- Thành phần cần có trên Enemy: `Rigidbody2D` (Dynamic/Freeze Rotation hoặc Kinematic tùy cách di chuyển), `BoxCollider2D`, `SpriteRenderer`, `Animator` (dùng `EnemyAnimate`), `EnemyHealth`, `EnemyController`.
- Patrol: đi qua lại giữa 2 điểm (serialize `Transform _leftPoint/_rightPoint`) hoặc phát hiện mép/vật cản bằng `Physics2D.Raycast`/`BoxCast` layer Ground.
- Chase/Attack: phát hiện player trong bán kính `_detectionRange`/khoảng cách `_attackRange`; tấn công theo cooldown, gọi `IDamageable` trên Player.
- Hurt/Dead: `EnemyHealth` phát event hoặc gọi `EnemyController.OnDamaged()` để chuyển state; chết thì tắt collider, chạy anim chết rồi destroy sau delay (không destroy ngay lập tức).
- Tách logic "tìm player" ra khỏi update mỗi frame: có thể cache `Transform` player tìm bằng `GameObject.FindGameObjectWithTag("Player")` một lần trong `Awake`/`Start` (hoặc kéo tham chiếu trong Inspector).
- Tạo prefab Enemy sau khi hoàn thiện để tái sử dụng; xoá/để user quyết định object `Enemy2` nháp.

### 2.4. Dọn cấu trúc

- Cân nhắc chuyển `EnemyHealth.cs` (+ `.meta`) sang `Gameplay/Enemy/Health/` hoặc tương tự và `IDamageable.cs` sang `Core/`/`Gameplay/Common/` — chỉ làm khi user đồng ý hoặc khi đang sửa các file đó; di chuyển **cả `.meta`** để giữ GUID (scene tham chiếu GUID script).
- Có thể tách `EnemyAnimation` tương tự `PlayerAnimation` để đồng nhất.

---

## Phase 3 — Level, Tilemap & camera

- Tạo Tile assets từ `Assets/Tilemaps/Mossy - TileSet.png` (Project → Create → 2D → Tiles → Rule Tile/Tile, hoặc Tile Palette). Việc cắt tile/ghép palette nên làm trong Unity Editor; agent có thể hướng dẫn từng bước.
- Grid/Tilemap hierarchy gợi ý:
  - `Grid`
    - `Tilemap_Ground` (layer 6) — `TilemapRenderer`, `TilemapCollider2D`, `CompositeCollider2D`, `Rigidbody2D` (Static)
    - `Tilemap_Decor` (không collider, sorting order cao hơn ground)
    - `Tilemap_Background` (parallax / background decoration)
- Đảm bảo `groundLayer` của Player trỏ layer Ground (6) và tag/layer nhất quán.
- One-way platform: layer riêng hoặc `PlatformEffector2D` cấu hình.
- Camera: đã có Cinemachine follow + confiner; cập nhật `CameraBounding` polygon theo level. Có thể thêm Cinemachine Impulse Source/Listener cho rung camera khi hit/land.
- Parallax: script nhỏ `ParallaxLayer : MonoBehaviour` (dùng `Camera.main.transform.position` * factor, chỉ chạy trong `LateUpdate`) hoặc `SpriteRenderer`/background tiles; lưu ý `Camera.main` nên cache.
- Kill zone/respawn khi rơi khỏi map (`BoxCollider2D` trigger dưới map + layer/tag phù hợp hoặc so sánh `transform.position.y < threshold` trong `PlayerController`/`PlayerRespawn`).

---

## Phase 4 — Game flow

- `Core/GameManager` (singleton đơn giản hoặc serialized reference): trạng thái `Playing`, `Paused`, `GameOver`, `Victory`; event `OnGameStateChanged`. Nhớ reset static/instance an toàn với domain reload tắt.
- Checkpoint: trigger ghi vị trí hồi sinh (`PlayerRespawn` giữ `Transform` checkpoint; khi chết dịch chuyển player về đó, reset vận tốc).
- Scene/level: `LevelManager` hoặc `SceneLoader` dùng `UnityEngine.SceneManagement.SceneManager` (thêm scene vào Build Settings — có thể chỉ cần 1 scene với nhiều level hoặc nhiều scene).
- Pause: `Time.timeScale = 0` + UI pause; nhớ pause AudioListener nếu cần.
- Game Over / Victory UI.

---

## Phase 5 — UI, audio, save, polish

- UI: `Canvas` (Screen Space - Overlay) + `EventSystem` + `InputSystemUIInputModule`; HUD máu (thanh hoặc icon trái tim), số tiền/collectible, nút pause. Dùng `TMP_Text` (TextMeshPro) hoặc legacy Text tùy tiện ích có sẵn; TMP cần import TMP Essentials lần đầu (nhắc user).
- Collectible/coin: `Coin : MonoBehaviour` + trigger với Player (hoặc LayerMask), event tăng điểm, destroy/disable.
- Audio: `AudioManager` + `AudioSource`; SFX gắn với event (jump, attack, hit, hurt), nhạc nền loop.
- Save: JSON bằng `JsonUtility` ghi vào `Application.persistentDataPath` hoặc `PlayerPrefs` cho dữ liệu đơn giản (level mở khoá, điểm cao). Có version field để nâng cấp sau.
- Polish: hit stop ngắn (`Time.timeScale`), particle (dùng `ParticleSystem`), screen flash, sound variation.

---

## Ghi chú khi triển khai

- Luôn tôn trọng các tham chiếu GUID đang có trong `SampleScene.unity`; nếu thêm component/script vào scene object bằng tay YAML phải chắc chắn `m_Script` GUID + `fileID: 11500000` đúng với `.cs.meta` của script (với MonoBehaviour thường).
- Format `.cs.meta` tối thiểu:

```yaml
fileFormatVersion: 2
guid: <32 hex ký tự mới>
MonoImporter:
  externalObjects: {}
  serializedVersion: 2
  defaultReferences: []
  executionOrder: 0
  icon: {instanceID: 0}
  userData: 
  assetBundleName: 
  assetBundleVariant: 
```

- Khi user hỏi "làm tính năng X", hãy chọn phạm vi nhỏ nhất tạo giá trị, code + `.meta` nếu có, rồi ghi rõ bước setup Inspector/Editor còn lại.
