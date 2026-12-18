# Trạng thái project Hero-Escape (snapshot)

Cập nhật lần cuối: 2026-12-19 (sau khi hoàn thành **M0 — Scaffold**).

## 1. Trạng thái tổng quan

Project đã được dọn sạch (bỏ toàn bộ code/asset học tập cũ) và **đã dựng nền M0** cho game mới theo `docs/GDD.md`, `docs/architecture.md`, `docs/backlog.md`.

`Assets/` hiện có:

- `Assets/Settings/` (giữ lại): URP 2D assets, Input System settings, project-wide actions, scene template. **Không xoá** `InputSystem.inputsettings.asset` và `InputSystem_Actions.inputactions` vì `EditorBuildSettings.m_configObjects` tham chiếu tới.
- `Assets/_Project/` (mới):
  - `Animations/`, `Audio/`, `Materials/`, `Prefabs/`, `Tilemaps/` — thư mục trống (có `.gitkeep` + `.meta`).
  - `Input/PlayerInput.inputactions` — action map `Player`: `Move` (WASD/Arrows, Vector2), `Jump` (Space), `Attack` (J), `RestartLevel` (R); keyboard-only; control scheme `Keyboard&Mouse`.
  - `Scenes/Level01.unity` — scene chính (đã thêm vào Build Settings), hiện có: `Main Camera` (ortho size 5, URP Additional Camera Data, CinemachineBrain), `Global Light 2D`, `CameraBounds` (PolygonCollider2D trigger hình chữ nhật x[-8..58], y[-4..12]), `CinemachineCamera` (ortho size 5, `CinemachinePositionComposer` damping 0.6, `CinemachineConfiner2D` dùng `CameraBounds`; **TrackingTarget đang trống vì chưa có Player**).
  - `Scripts/{Core,Gameplay/{Player,Enemy,Level},UI,Utilities}/` — trống, chưa có script nào.
  - `Sprites/Placeholder/` — placeholder PNG 16 PPU, spriteMode Single: `Player.png` (16x24), `Enemy.png` (16x24), `Coin.png` (16x16), `Key.png` (16x16), `HealthPickup.png` (16x16), `GroundTile.png` (16x16), `HazardSpikes.png` (16x16), `ExitDoor.png` (16x32), `Checkpoint.png` (16x32). Mỗi file có `.meta` riêng (GUID mới).
- `EditorBuildSettings.asset`: `m_Scenes` chứa `Assets/_Project/Scenes/Level01.unity` (guid `3e1b1f90c5d34b91971efd331b9f21dc`).

Chưa có: Player/Enemy object & prefab, Tilemap/Tile asset, script C#, HUD/Canvas, UI, audio, tests.

## 2. Project settings hiện tại

- Unity: `6000.6.11f1`; packages: URP 2D 17.6.0, Input System 1.20.1, Cinemachine 6.6.0, 2D Tilemap + Extras, 2D Animation/Aseprite, UGUI 2.6.0, Test Framework 1.8.0, Timeline, Visual Scripting…
- `TagManager.asset` layers: 0 Default, 1 TransparentFX, 2 Ignore Raycast, **3 Enemy**, 4 Water, **5 UI**, **6 Ground**, **7 Player**, 8 trống, **9 Hazard**, **10 Collectible**; còn lại trống. Tags: `Enemy`, `Ground` (tag `Player` là built-in). Sorting layer chỉ có `Default`.
- `Physics2DSettings.asset`: gravity `(0, -9.81)`, Simulation Mode FixedUpdate, `QueriesHitTriggers = 1`, `QueriesStartInColliders = 1`, `AutoSyncTransforms = 0`.
- `EditorSettings.asset`: `m_SerializationMode: 2` (Force Text); **Enter Play Mode Options đã tắt** (`m_EnterPlayModeOptionsEnabled: 0`, `m_EnterPlayModeOptions: 0`) → domain reload bình thường khi bấm Play (không còn bẫy static cũ; vẫn nên code singleton sạch).
- C#: không namespace, **không có asmdef** → script runtime vào `Assembly-CSharp`; script dùng `UnityEditor` phải đặt trong `Assets/Editor/` hoặc bọc `#if UNITY_EDITOR`.
- Git: nhánh `main`, remote `origin` (`hoangphatdev/Hero-Escape`). `.gitattributes` có cấu hình Git LFS cho file nhị phân (trong đó có `*.png`); môi trường agent không có `git-lfs`. Không tự commit/push khi user chưa yêu cầu.

## 3. Việc cần làm tiếp theo (theo `docs/backlog.md`)

1. **M1 — F02 Player movement & jump feel**: tạo `Player` (Rigidbody2D, BoxCollider2D, SpriteRenderer dùng `Player.png`, PlayerInput dùng `PlayerInput.inputactions` với behavior **Invoke C# Events**, `GroundCheck`, `AttackPoint`) + `PlayerController`; gán `CinemachineCamera.Target.TrackingTarget = Player`. Test move/jump/coyote/buffer/variable jump.
2. **M2 — F03/F04**: Tilemap placeholder (GroundTile.png) + Hazard/KillZone; camera confiner.
3. **M3–M6**: combat/health, Enemy Orc, pickups/checkpoint/door, HUD/Victory flow.
4. **M7**: playtest & tune.

Lưu ý khi làm tiếp:

- Scene đã có `CinemachineCamera` target trống — nhớ gán sau khi tạo Player.
- Input actions đã sẵn map `Player`; khi tạo `PlayerInput` trên Player nhớ gán Actions asset `Assets/_Project/Input/PlayerInput.inputactions`, Default Map `Player`, Behavior `Invoke C# Events`.
- Các sprite placeholder dùng PPU 16, pivot center (0.5, 0.5), filter Point.
- `references/platformer-blueprint.md` chỉ là gợi ý thiết kế; nguồn sự thật cho yêu cầu là `docs/GDD.md`, `docs/architecture.md`, `docs/backlog.md`.
