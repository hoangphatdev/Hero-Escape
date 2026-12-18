# Trạng thái project Hero-Escape (snapshot)

Cập nhật lần cuối: 2026-12-19. Kiểm tra lại nếu code/scene đã thay đổi.

## 1. Trạng thái tổng quan

Project vừa được **dọn sạch để bắt đầu game mới từ đầu**. Toàn bộ code/asset/scene cũ dùng để học và test Unity đã bị xoá (bao gồm PlayerController, PlayerCombat, EnemyController, scene SampleScene, animation, sprite, tileset, input actions cũ…). **Không dùng các thông tin cũ đó làm nền tảng cho game mới.**

Hiện tại `Assets/` chỉ còn thư mục `Assets/Settings/`:

- `UniversalRP.asset`, `Renderer2D.asset`, `UniversalRenderPipelineGlobalSettings.asset`, `DefaultVolumeProfile.asset` — cấu hình URP 2D.
- `InputSystem.inputsettings.asset` — cấu hình Input System.
- `InputSystem_Actions.inputactions` — project-wide input actions mặc định (chưa có action map gameplay riêng).
- `Scenes/URP2DSceneTemplate.unity`, `Lit2DSceneTemplate.scenetemplate` — scene template mặc định.

Chưa có trong project: scene game, script, prefab, sprite, tileset/tilemap, animation, audio, UI, test.

`EditorBuildSettings.asset`: `m_Scenes` đang rỗng; `m_configObjects` vẫn tham chiếu `InputSystem.inputsettings` và `InputSystem_Actions.inputactions` trong `Assets/Settings` — **không xoá 2 asset này** nếu không cập nhật ProjectSettings tương ứng.

## 2. Project settings hiện tại

- Unity: `6000.6.11f1`; package: xem `Packages/manifest.json` (URP 2D 17.6.0, Input System 1.20.1, Cinemachine 6.6.0, 2D Tilemap + Extras, 2D Animation/Aseprite, UGUI 2.6.0, Test Framework 1.8.0, Timeline, Visual Scripting…).
- `TagManager.asset`: tags `Enemy`, `Ground`; layers 3 `Enemy`, 5 `UI`, 6 `Ground` (các layer/slot khác trống, sorting layer chỉ có `Default`). Có thể dùng lại hoặc đổi tên khi thiết kế game mới (nhớ cập nhật skill/docs nếu đổi).
- `Physics2DSettings.asset`: gravity `(0, -9.81)`, Simulation Mode = FixedUpdate, `QueriesHitTriggers = 1`, `QueriesStartInColliders = 1`, `AutoSyncTransforms = 0`.
- `EditorSettings.asset`: `m_SerializationMode: 2` (Force Text), `m_EnterPlayModeOptionsEnabled: 1`, `m_EnterPlayModeOptions: 1` → **Disable Domain Reload đang bật**. Cân nhắc tắt khi mới học để tránh lỗi static không reset; nếu giữ thì code phải tự reset static state.
- C#: không namespace, **không có asmdef** → script runtime vào `Assembly-CSharp`; script dùng `UnityEditor` phải đặt trong `Assets/Editor/` hoặc bọc `#if UNITY_EDITOR`.
- Git: nhánh `main`, remote `origin` (`hoangphatdev/Hero-Escape`). `Assets/` cũ đã xoá trong working tree (chưa commit). `.gitattributes` có cấu hình Git LFS cho file nhị phân; môi trường agent hiện không có `git-lfs`.

## 3. Việc cần làm tiếp theo

1. Chạy skill `game-requirements-analysis` để chốt yêu cầu, phạm vi vertical slice và viết `docs/GDD.md`, `docs/architecture.md`, `docs/backlog.md`.
2. Dựng lại cấu trúc thư mục `Assets/_Project/...` (hoặc cấu trúc thống nhất trong `architecture.md`), tạo scene game mới, đưa scene vào Build Settings.
3. Cập nhật lại file này sau khi có nền project + code đầu tiên (danh sách script, layer/tag, input action, animator, scene).

> Lưu ý: `references/platformer-blueprint.md` được viết từ prototype học tập cũ; chỉ dùng như **gợi ý thiết kế/triển khai** cho game mới, không phải mô tả code hiện có. Các tên file/field nhắc trong đó (PlayerController, PlayerInput.inputactions, `Speed`/`isAttack`…) chỉ áp dụng nếu game mới tạo đúng cấu trúc tương tự.
