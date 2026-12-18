# Decision Log — Hero Escape

| Ngày | Quyết định | Lý do | Phương án bị loại | Ảnh hưởng |
|---|---|---|---|---|
| 2026-12-19 | Dọn sạch project cũ, bắt đầu game mới từ đầu | Nội dung cũ chỉ để học/test Unity, không liên quan game | Tái sử dụng code/scene cũ | Toàn bộ `Assets/` (chỉ giữ `Assets/Settings` cho URP/Input) |
| 2026-12-19 | Thể loại: 2D Action Platformer tinh gọn (hướng Shovel Knight) | Phù hợp học đủ hệ thống cốt lõi: movement, combat, enemy, level | Precision platformer thuần, puzzle platformer, metroidvania | Thiết kế gameplay & backlog |
| 2026-12-19 | Nền tảng MVP: PC, chỉ Keyboard | Đơn giản, test nhanh trong Editor; giảm scope input/UI | Gamepad, mobile touch | Input action chỉ bind keyboard |
| 2026-12-19 | Dùng New Input System với `PlayerInput` (Invoke C# Events) + asset riêng `PlayerInput.inputactions` | Hiện đại, event-driven, dễ mở rộng; yêu cầu từ user | Legacy Input Manager; sửa project-wide `InputSystem_Actions.inputactions` | `Assets/_Project/Input/PlayerInput.inputactions` |
| 2026-12-19 | Giữ URP 2D + Cinemachine 3 (CinemachineCamera/Follow/Confiner2D) | Đã cấu hình sẵn URP trong `Assets/Settings`; Cinemachine có trong package | Built-in render pipeline; camera tự viết | Cấu hình scene & camera |
| 2026-12-19 | Cấu trúc code: 1 scene `Level01`, script trong `Assets/_Project/Scripts/...`, không namespace/asmdef | Đơn giản cho học tập, khớp skill `unity-2d-platformer` | Tách nhiều scene/asmdef ngay từ đầu | Cấu trúc thư mục & build |
| 2026-12-19 | Art/audio MVP: placeholder hình khối màu, không Animator/Audio | Ưu tiên học gameplay, hoàn thành vertical slice nhanh | Tự vẽ pixel art, dùng asset ngoài, làm animation/audio ngay | Backlog F01, F12; các mục Should/Could |
| 2026-12-19 | Win: nhặt chìa khóa + chạm Exit Door; Death: hồi sinh tại checkpoint, giữ điểm/key/checkpoint | Theo yêu cầu user; giữ vòng chơi đơn giản, không mạng/Game Over | Thắng bằng giết hết quái; chết retry cả màn; chết reset điểm | GameManager, PlayerHealth, ExitDoor, Checkpoint |
| 2026-12-19 | Không có Save/Load, Main Menu, Pause, nhiều màn trong MVP | Giảm scope, tập trung 1 màn hoàn chỉnh | Làm menu/save trước | Backlog Should/Could |
| 2026-12-19 | Số liệu gameplay để `[SerializeField]` trên component, không dùng ScriptableObject trong MVP | Ít file, dễ tune trong Inspector khi học | Tạo ScriptableObject config ngay | PlayerController, PlayerCombat, PlayerHealth, EnemyController, EnemyHealth |
| 2026-12-19 | `GameManager` singleton nhỏ gọn + C# events cho HUD/UI; reset static an toàn với domain reload | Đủ dùng cho 1 màn, tránh kéo thả reference phức tạp | Event channel ScriptableObject, service locator | GameManager, HUDController, domain reload note |
| 2026-12-19 | Out of scope MVP: đổi vũ khí, cây kỹ năng, RPG, cốt truyện dài, boss, nhiều loại quái, gamepad/mobile, build phát hành | Theo trả lời user & ưu tiên học nhanh | — | Backlog mục Won't |
