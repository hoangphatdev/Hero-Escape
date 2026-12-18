# Question bank — phỏng vấn yêu cầu game

Dùng các câu hỏi dưới đây để lấy yêu cầu. **Không hỏi tất cả trong một lượt**; chọn nhóm ưu tiên, tối đa ~5–7 câu/lượt, bỏ câu đã biết, luôn kèm đề xuất mặc định khi phù hợp.

---

## A. Quick mode — 8 câu cốt lõi cho dự án mới

Dùng một lượt khi bắt đầu prototype/game mới:

1. **Thể loại & cảm giác chơi**: precision platformer (nhảy khó, chết nhiều), action platformer (có combat), puzzle platformer, hay escape/chase? Cảm giác chính muốn người chơi có là gì?
2. **Core loop**: một vòng chơi điển hình gồm những bước nào (vd: chạy → nhảy → đánh quái → tới checkpoint → về đích)?
3. **Điều khiển & nền tảng**: PC (keyboard/gamepad) hay mobile (touch)? Cần những hành động nào: move, jump, attack, dash, crouch, interact?
4. **Combat**: có combat không? Nếu có: đánh cận chiến/tầm xa, player có máu không, quái có những loại nào?
5. **Thắng/thua/hồi sinh**: điều kiện thắng? Điều kiện thua? Chết thì retry màn hay quay lại checkpoint?
6. **Cấu trúc màn & phạm vi vertical slice**: vertical slice đầu tiên gồm bao nhiêu màn, có gì trong đó? (mặc định đề xuất: 1 màn ngắn, player + 1 loại quái + bẫy + checkpoint + đích đến)
7. **Art & audio**: pixel art tự làm, dùng asset có sẵn, hay placeholder trước? Có yêu cầu gì về phong cách/hiệu ứng âm thanh không?
8. **Ràng buộc**: mục tiêu thời gian, nền tảng build, ưu tiên học tập hay sản phẩm hoàn chỉnh, điều gì chắc chắn **không** làm?

Sau khi có 8 câu trả lời: tóm tắt lại + hỏi xác nhận các giả định trước khi viết GDD.

---

## B. Tầm nhìn & thể loại

- Game thuộc thể loại/platformer con nào? So sánh với 1–2 game tham chiếu (Hollow Knight, Celeste, Mario, Ori…)?
- Điểm khác biệt/nét hấp dẫn chính là gì (1 câu)?
- Trọng tâm gameplay: kỹ năng nhảy chính xác, chiến đấu, khám phá, giải đố, hay chạy trốn?
- Độ khó mục tiêu: dễ thư giãn, trung bình, hay hardcore (chết nhiều, retry nhanh)?
- Thời lượng một màn/một session mong muốn?
- Có yếu tố cốt truyện/thế giới không, hay gameplay thuần?

## C. Core loop & tiến trình

- Một vòng lặp gameplay ngắn nhất (10–30 giây) gồm những hành động nào?
- Vòng lặp lớn hơn (một màn, một khu vực) gồm những gì: khám phá → chiến đấu → mở khoá → boss/đích?
- Người chơi được thưởng gì khi hoàn thành (điểm, item, mở màn mới, nâng cấp)?
- Có yếu tố thu thập (coin, collectible) hay nâng cấp nhân vật không?
- Có cần lưu tiến trình giữa các session không?

## D. Điều khiển & camera

- Nền tảng mục tiêu: PC Windows/macOS, WebGL, mobile, console?
- Thiết bị điều khiển: keyboard, gamepad, touch? Có cần hỗ trợ cả hai không?
- Danh sách hành động: Move, Jump, Attack, Dash, Wall Jump, Crouch, Interact, Pause… Hành động nào là must-have cho vertical slice?
- Có cần remapping phím/cấu hình điều khiển không?
- Camera: follow nhân vật, có dead zone/look-ahead không? Có giới hạn theo viền màn (confiner) không? Có parallax nền không?
- Có cần **pixel perfect camera** không? Độ phân giải/PPU mục tiêu (vd 320×180, 16 PPU)?

## E. Nhân vật & game feel

- Tốc độ di chuyển, độ cao nhảy, trọng lực mong muốn (nhanh/chậm, nặng/nhẹ)?
- Có acceleration/deceleration hay di chuyển tức thời?
- Có coyote time, jump buffer, variable jump height không (đề xuất: có)?
- Có dash, double jump, wall jump, wall slide, grapple không? Cái nào thuộc vertical slice?
- Nhân vật có máu không? Bao nhiêu? Có hồi máu không?
- Khi bị đánh: có invulnerability frames, knockback, flash sprite, screen shake không?
- Khi chết: chết ngay hay có animation/delay? Hồi sinh ở đâu?

## F. Combat & kẻ địch

- Combat cận chiến, tầm xa, hay cả hai? Có combo/charge attack không?
- Hitbox/hurtbox: đòn đánh trúng theo animation frame hay theo vùng cố định?
- Có loại kẻ địch nào trong vertical slice? Hành vi từng loại (đứng yên, tuần tra, đuổi theo, bắn xa, nhảy…)?
- Kẻ địch có máu, bị knockback, có trạng thái hurt/dead không? Chết thì biến mất ngay hay có animation?
- Có boss không? (đề xuất để sau vertical slice)
- Có projectile/trap/hazard (gai, dung nham, rơi xuống vực…) không?
- Có vật phẩm rơi ra/collectible không?

## G. Level & thế giới

- Cấu trúc màn: tuyến tính từ trái sang phải, mê cung/metroidvania, hay nhiều màn rời?
- Kích thước một màn vertical slice ước lượng bao nhiêu màn hình?
- Có checkpoint không? Bao nhiêu cái/màn? Kích hoạt thế nào?
- Có one-way platform, moving platform, bẫy, cửa khoá, khu vực bí mật không?
- Điều kiện qua màn: chạm đích, giết hết quái, thu thập đủ item, hay sống sót?
- Có yếu tố chạy trốn/chase (tên game "Hero Escape") không? Nếu có: kẻ đuổi theo thế nào?

## H. Game flow & UI

- Luồng từ lúc mở game: Main Menu → chơi → thắng/thua → về đâu?
- Có màn hình pause, settings (âm thanh, phím), credits không?
- HUD cần hiển thị gì: máu, coin, thời gian, mục tiêu, minimap?
- Có tutorial/hướng dẫn chơi không?
- Có chuyển màn/chuyển scene hay tất cả trong một scene?
- Ngôn ngữ hiển thị: tiếng Việt, tiếng Anh, hay cả hai?

## I. Art, audio & hiệu ứng

- Phong cách art: pixel art, vector, hand-drawn? Có asset sẵn hay tự vẽ/thuê?
- Kích thước sprite nhân vật, tilesize (vd 16×16, 32×32)?
- Bảng màu/phong cách môi trường?
- Animation cần cho vertical slice: Idle, Run, Jump, Fall, Attack, Hurt, Dead?
- SFX cần cho hành động nào? Có nhạc nền không?
- Có hiệu ứng đặc biệt: particle, hit flash, screen shake, hit stop, parallax?

## J. Kỹ thuật & ràng buộc

- Unity version và render pipeline (URP 2D khuyến nghị)?
- Package cần dùng: Input System, Cinemachine, Tilemap, 2D Animation/Aseprite? Có bị giới hạn thêm package không?
- Nền tảng build đầu tiên ưu tiên? Có yêu cầu hiệu năng (FPS) không?
- Có cần save/load không? Lưu những gì, lưu ở đâu?
- Có cần multiplayer/online leaderboard/analytics không? (mặc định: không)
- Mục tiêu học tập hay phát hành? Có deadline không?
- Điều gì chắc chắn **không** làm trong phiên bản này (out of scope)?

## K. Câu hỏi cho tính năng mới (feature-level)

Khi thêm một tính năng vào game đã có:

- Vấn đề/trải nghiệm người chơi nào tính năng này giải quyết?
- Hành vi mong đợi từ lúc kích hoạt đến khi kết thúc (happy path)?
- Input nào kích hoạt? Điều kiện tiên quyết (state, item, vị trí)?
- Edge case: spam input, đang ở trên không, đang chết, pause, mất kết nối (nếu có)?
- Tương tác với hệ thống khác: animation, âm thanh, UI, save, camera?
- Tiêu chí nghiệm thu (Given/When/Then) và cách test trong Unity?
- Những gì nằm ngoài phạm vi tính năng này?

---

## L. Mẹo đặt câu hỏi

- Đưa lựa chọn cụ thể kèm đề xuất: "Nền tảng: PC (khuyến nghị cho bản đầu) / Mobile / Cả hai?"
- Với câu số liệu (tốc độ, máu, damage…), đề xuất giá trị mặc định hợp lý để user chỉnh sau trong Inspector.
- Khi user trả lời "tuỳ bạn": chọn mặc định đơn giản nhất, đánh dấu `[ASSUMPTION]`, ghi vào docs để xác nhận sau.
- Không hỏi câu kỹ thuật quá sâu (ví dụ chi tiết class) khi user chỉ muốn mô tả gameplay; agent tự đề xuất kiến trúc ở bước system analysis.
