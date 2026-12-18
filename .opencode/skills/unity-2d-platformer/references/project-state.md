# Trạng thái project Hero-Escape (snapshot)

Cập nhật lần cuối: 2026-12-19 (sau khi hoàn thành **M1 — F02 Player movement & jump feel**).

## 1. Trạng thái tổng quan

Project đã được dọn sạch (bỏ toàn bộ code/asset học tập cũ) và đã dựng nền **M0 + M1** cho game mới theo `docs/GDD.md`, `docs/architecture.md`, `docs/backlog.md`.

`Assets/` hiện có:

- `Assets/Settings/` (giữ lại): URP 2D assets, Input System settings, project-wide actions, scene template. **Không xoá** `InputSystem.inputsettings.asset` và `InputSystem_Actions.inputactions` vì `EditorBuildSettings.m_configObjects` tham chiếu tới.
- `Assets/_Project/`:
  - `Animations/`, `Audio/`, `Materials/`, `Prefabs/`, `Tilemaps/` — thư mục trống (có `.gitkeep` + `.meta`).
  - `Input/PlayerInput.inputactions` (guid `aad25503fe9c42a084a8878c9466ee20`) — action map `Player`: `Move` (WASD/Arrows, Vector2), `Jump` (Space), `Attack` (J), `RestartLevel` (R); keyboard-only; control scheme `Keyboard&Mouse`.
  - `Scenes/Level01.unity` (guid `3e1b1f90c5d34b91971efd331b9f21dc`) — scene chính (đã thêm vào Build Settings), hiện có:
    - `Main Camera` (ortho size 5, URP Additional Camera Data, CinemachineBrain, AudioListener).
    - `Global Light 2D`.
    - `CameraBounds` (PolygonCollider2D trigger hình chữ nhật x[-8..58], y[-4..12]).
    - `CinemachineCamera` (ortho size 5, `CinemachinePositionComposer` damping 0.6, `CinemachineConfiner2D` dùng `CameraBounds`; **TrackingTarget = Player** transform).
    - `Player` (layer 7, tag `Player`, position (-4, 0.8, 0)): `SpriteRenderer` (Player.png, flipX), `Rigidbody2D` (Dynamic, gravityScale 3, Freeze Rotation Z, Interpolate, Continuous), `BoxCollider2D` (size 0.7x1.4), `PlayerInput` (actions asset trên, Default Map `Player`, Default Scheme `Keyboard&Mouse`, Behavior `Invoke C# Events`), `PlayerController` (groundCheck = child `GroundCheck`, groundLayer = Ground bit 64, tham chiếu PlayerInput + SpriteRenderer).
      - Child `GroundCheck` local (0, -0.72, 0).
    - `TestGround` (layer 6, tag `Ground`, position (25, -0.5, 0), scale (66, 1, 1), GroundTile.png + BoxCollider2D 1x1) — **sàn tạm cho M1**, mặt trên y=0, phủ x[-8..58]; sẽ thay bằng Tilemap ở M2.
    - `TestWall` (layer 6, tag `Ground`, position (2, 0.5, 0), 1x1) — bậc/vật cản tạm để test va chạm tường & nhảy lên.
    - `TestCeiling` (layer 6, tag `Ground`, position (7, 3.5, 0), scale (3, 1, 1)) — trần tạm (đáy y=3) để test đụng đầu khi nhảy.
    - `TestGround`, `TestWall`, `TestCeiling` đều là object tạm, xoá khi dựng Tilemap ở M2.
  - `Scripts/Gameplay/Player/PlayerController.cs` (+ `.cs.meta`, guid `f21d67b515b34ba4bdfbaf719303810e`) — `Move`/`Jump` qua PlayerInput events, move ngang `linearVelocity`, ground check `Physics2D.OverlapBox`, flip `SpriteRenderer.flipX`, coyote 0.1s, jump buffer 0.1s, variable jump (cut 0.5 khi nhả Space lúc đang lên), gravity scale 3 khi lên / 4.5 khi rơi, không double jump. Public: `IsGrounded`, `IsFacingRight`, `FacingDirection`.
  - `Scripts/{Core,Gameplay/{Enemy,Level},UI,Utilities}/` — trống, chưa có script.
  - `Sprites/Placeholder/` — placeholder PNG 16 PPU, spriteMode Single: `Player.png` (16x24), `Enemy.png` (16x24), `Coin.png` (16x16), `Key.png` (16x16), `HealthPickup.png` (16x16), `GroundTile.png` (16x16), `HazardSpikes.png` (16x16), `ExitDoor.png` (16x32), `Checkpoint.png` (16x32). Mỗi file có `.meta` riêng (GUID mới).
- `EditorBuildSettings.asset`: `m_Scenes` chứa `Assets/_Project/Scenes/Level01.unity`.

Chưa có: Enemy, prefab (Player.prefab chưa tạo), Tilemap/Tile asset, Hazard/KillZone/Checkpoint/ExitDoor, pickup, HUD/Canvas, audio, tests.

## 2. Project settings hiện tại

- Unity: `6000.6.11f1`; packages: URP 2D 17.6.0, Input System 1.20.1, Cinemachine 6.6.0, 2D Tilemap + Extras, 2D Animation/Aseprite, UGUI 2.6.0, Test Framework 1.8.0, Timeline, Visual Scripting…
- `TagManager.asset` layers: 0 Default, 1 TransparentFX, 2 Ignore Raycast, **3 Enemy**, 4 Water, **5 UI**, **6 Ground**, **7 Player**, 8 trống, **9 Hazard**, **10 Collectible**; còn lại trống. Tags: `Enemy`, `Ground` (tag `Player` là built-in). Sorting layer chỉ có `Default`.
- `Physics2DSettings.asset`: gravity `(0, -9.81)`, Simulation Mode FixedUpdate, `QueriesHitTriggers = 1`, `QueriesStartInColliders = 1`, `AutoSyncTransforms = 0`.
- `EditorSettings.asset`: `m_SerializationMode: 2` (Force Text); **Enter Play Mode Options đã tắt** (`m_EnterPlayModeOptionsEnabled: 0`, `m_EnterPlayModeOptions: 0`) → domain reload bình thường khi bấm Play.
- C#: không namespace, **không có asmdef** → script runtime vào `Assembly-CSharp`; script dùng `UnityEditor` phải đặt trong `Assets/Editor/` hoặc bọc `#if UNITY_EDITOR`.
- Git: nhánh `main`, remote `origin` (`hoangphatdev/Hero-Escape`). `.gitattributes` có cấu hình Git LFS cho file nhị phân (trong đó có `*.png`); môi trường agent không có `git-lfs`. Không tự commit/push khi user chưa yêu cầu.

## 3. Việc cần làm tiếp theo (theo `docs/backlog.md`)

1. **M2 — F03/F04**: thay `TestGround` bằng Tilemap placeholder (GroundTile.png) + Hazard/KillZone; kiểm tra camera follow + confiner với level thật. Có thể tạo hazard/KillZone object; F06 (health/respawn) chưa có nên KillZone/Hazard chưa gây chết được cho tới M3 — cân nhắc thứ tự.
2. **M3 — F05/F06**: `IDamageable`, `PlayerCombat` (AttackPoint child + J), `PlayerHealth` + respawn, `EnemyHealth`.
3. **M4 — F07**: `EnemyController` FSM, `Enemy.prefab`, 2 Orc trong `Level01`.
4. **M5–M6**: pickups/checkpoint/door, GameManager, HUD/Victory flow.
5. **M7**: playtest & tune.

Lưu ý khi làm tiếp:

- Scene `Level01` hiện có `TestGround`, `TestWall`, `TestCeiling` — dùng để test M1; nhớ xoá cả ba khi dựng Tilemap ở M2.
- Camera đã target Player; khi thay đổi level nhớ cập nhật `CameraBounds`.
- `PlayerController` lấy input qua `_playerInput.actions.FindAction("Move"/"Jump", false)`; không gọi Enable/Disable trùng với PlayerInput. Nếu đổi tên action phải sửa cả code.
- PlayerController đọc `Move.x` (bỏ qua trục Y), nên binding W/S trong composite hiện không ảnh hưởng gameplay.
- Các sprite placeholder dùng PPU 16, pivot center (0.5, 0.5), filter Point; scene tham chiếu sprite single bằng `fileID: 21300000`.
- `references/platformer-blueprint.md` chỉ là gợi ý thiết kế; nguồn sự thật cho yêu cầu là `docs/GDD.md`, `docs/architecture.md`, `docs/backlog.md`.
