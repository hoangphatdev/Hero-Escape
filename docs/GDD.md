# Hero Escape — GDD (Vertical Slice MVP)

> Trạng thái: Draft đã chốt theo phỏng vấn Quick mode ngày 2026-12-19. Các mục đánh dấu `[ASSUMPTION]` là giả định tạm thời, có thể chỉnh khi playtest.
> Cập nhật 2026-12-23 cho refactor hệ thống kỹ năng Player (M27: 6 kỹ năng data-driven); tiến độ xem `PROGRESS.md`, kế hoạch phát triển xem `docs/roadmap.md`.

## 1. Tóm tắt

- **Tên tạm**: Hero Escape
- **Thể loại**: 2D Action Platformer (tinh gọn theo hướng Shovel Knight)
- **Pitch 1 câu**: Một anh hùng vượt màn ngắn tuyến tính bằng cách nhảy qua bẫy, chiến đấu cận chiến với quái, thu thập tiền/bình máu/chìa khóa để mở cửa thoát.
- **Nền tảng mục tiêu**: PC — **chỉ Keyboard** (MVP)
- **Engine**: Unity 6000.6.12f1, URP 2D, New Input System (PlayerInput dùng Invoke C# Events)
- **Art/audio**: Placeholder hình khối màu + animation procedural (M16), 2D lighting (M17); audio procedural tổng hợp bằng code (M14); thay bằng asset thật sau.
- **Mục tiêu**: Làm đồ án môn học (Lập trình game với Unity 2D).

## 2. Tầm nhìn & cảm giác chơi

- Điều khiển dễ hiểu, phản hồi nhanh, nhảy "đã tay": có coyote time, jump buffer, nhảy cao/thấp tùy thời gian giữ nút.
- Màn chơi ngắn, tuyến tính, nhịp độ rõ: di chuyển → né bẫy → đánh quái → nhặt đồ → tới checkpoint → lấy chìa khóa → mở cửa thoát.
- Không cốt truyện dài, không RPG/chỉ số nâng cấp, không đổi vũ khí. Bộ 6 kỹ năng combat (data-driven, M27) đã có; nâng cấp kỹ năng bằng xu đã nối lại ở M29.

## 3. Core loop

- **Vòng ngắn (vài giây)**: chạy → nhảy → đánh quái/né bẫy → nhặt xu/bình máu/chìa khóa.
- **Vòng màn chơi**: bắt đầu ở đầu màn → vượt chướng ngại → kích hoạt checkpoint → tìm chìa khóa → mở cửa thoát → thắng.
- **Khi chết**: hồi sinh tại checkpoint gần nhất (hoặc đầu màn nếu chưa có checkpoint), máu hồi đầy; xu/chìa khóa/checkpoint đã nhặt được giữ nguyên.

## 4. Điều khiển (Keyboard)

| Hành động | Phím | Ghi chú |
|---|---|---|
| Move | `A` / `D` hoặc `←` / `→` | Di chuyển ngang |
| Jump | `Space` | Giữ lâu nhảy cao hơn; có coyote time + jump buffer |
| Skill 1 | `J` | Chém cơ bản (cận chiến), cooldown 0.35s |
| Skill 2 | `K` | Lướt chém (dash gây sát thương), cooldown 1.5s |
| Skill 3 | `L` | Nổ diện rộng, cooldown 1s |
| Skill 4 | `U` | Kiếm khí (projectile), cooldown 1s |
| Skill 5 | `I` | Vùng lửa (DoT zone), cooldown 1s |
| Skill 6 | `O` | Khiên phản đòn (parry), cooldown 1s |
| Skill panel | `Tab` | Mở/đóng panel 6 kỹ năng |
| Nâng cấp kỹ năng 1–6 | `1`–`6` | Trong panel Tab: nâng kỹ năng tương ứng bằng xu |
| Pause | `Esc` | Tạm dừng / tiếp tục |
| Restart level | `R` | Dùng ở màn hình Victory (và tiện test) — `[ASSUMPTION]` |

- Không hỗ trợ gamepad/mobile trong MVP (đưa vào backlog Should/Could).
- Không dùng phím `W` cho Jump để tránh trùng với Move lên (nếu sau này thêm).
- Các tương tác nhặt đồ/checkpoint/cửa tự kích hoạt khi chạm (trigger) — không cần phím Interact trong MVP.

## 5. Cơ chế chính

### 5.1 Player

- Di chuyển ngang bằng `Rigidbody2D.linearVelocity`; lật sprite theo hướng di chuyển (đổi `localScale.x` hoặc `flipX`).
- Nhảy: chỉ khi đang đứng trên Ground (hoặc trong coyote time); không có double jump.
- **Game feel** (giá trị mặc định, sẽ tune trong Play mode):
  - `moveSpeed = 6` units/s `[ASSUMPTION]`
  - `jumpForce = 12.5`, `gravityScale = 3` → nhảy cao ~2.6 units `[ASSUMPTION]`
  - `coyoteTime = 0.1s`, `jumpBufferTime = 0.1s`
  - Variable jump height: nhả Space khi đang bay lên → cắt vận tốc Y (hệ số ~0.5)
  - Rơi nhanh hơn: gravity scale ×1.5 khi `linearVelocity.y < 0` `[ASSUMPTION]`
- **Máu**: 5 HP `[ASSUMPTION]`; nhận sát thương từ quái/bẫy; bất tử tạm thời 1s sau khi trúng đòn; knockback nhẹ; nhấp nháy sprite khi bất tử.
- **Chết**: HP ≤ 0 hoặc rơi xuống kill zone → hồi sinh tại checkpoint gần nhất với đầy máu + 1s bất tử. Không có giới hạn mạng/screen Game Over trong MVP `[ASSUMPTION]`.

### 5.2 Combat

- **6 kỹ năng Player (M27, data-driven)**: mỗi kỹ năng cấu hình bằng `SkillDataSO` (tên, loại, damage, cooldown, offset spawn, prefab) và gắn vào `PlayerSkillController` theo 6 ô:
  - `J` — Chém cơ bản (AttachedMelee): hitbox cận chiến trước mặt, damage 1, cooldown 0.35s.
  - `K` — Lướt chém (DashAttack): lướt nhanh, gây damage 2, cooldown 1.5s.
  - `L` — Nổ diện rộng (AoeBurst): hitbox nổ tại chỗ, damage 3, cooldown 1s.
  - `U` — Kiếm khí (Projectile): bắn projectile ngang, damage 3, cooldown 1s.
  - `I` — Vùng lửa (DotZone): vùng gây damage lặp theo tick, cooldown 1s.
  - `O` — Khiên phản đòn (ParryShield): bật khiên ngắn, phản lại projectile của quái, cooldown 1s.
- Mỗi đòn/kỹ năng chỉ gây sát thương cho mỗi enemy tối đa 1 lần mỗi lần kích hoạt (riêng Dot Zone lặp theo tick).
- `PlayerHealth` và `EnemyHealth` cùng implement interface `IDamageable` (`TakeDamage(int damageAmount, Vector2 sourcePosition)`).
- Có hit feedback cơ bản: flash màu sprite khi trúng đòn.
- **Game feel (M13)**: hit stop rất ngắn khi trúng đòn, screen shake theo mức sát thương, particle khi hit, damage number nổi, effect chém, vệt dash và bụi khi tiếp đất.
- **HUD kỹ năng**: skill bar 6 ô với overlay cooldown hình quạt + số giây + nhãn phím + cấp; panel `Tab` hiển thị tên/damage/cooldown từng kỹ năng và nâng cấp bằng phím `1–6`.
- **Nâng cấp kỹ năng bằng xu (M12 → M29)**: mỗi kỹ năng có cấp riêng Lv.1→3; trong panel `Tab`, phím `1–6` nâng kỹ năng tương ứng, giá 3 xu (Lv.2) và 6 xu (Lv.3). Mỗi cấp +1 sát thương và giảm 10% cooldown; cấp giữ khi chết/hồi sinh, reset khi reload màn.

### 5.3 Kẻ địch

- **Orc** (placeholder hình khối màu):
  - Máu: 3 `[ASSUMPTION]`.
  - Hành vi (FSM): `Patrol` (tuần tra qua lại, quay đầu ở tường/mép nền) → `Chase` (phát hiện player trong phạm vi ~5 units `[ASSUMPTION]`) → `Attack` (ở gần ~1.2 units, gây 1 sát thương, cooldown 1s) → `Hurt` (khi trúng đòn) → `Dead` (khi HP ≤ 0, tắt collider/script rồi destroy).
  - **Ném đá (M22)**: khi đang `Chase` và Player ở khoảng cách 2–6 units cùng tầm cao, Orc có windup ngắn rồi ném đá theo quỹ đạo parabol; đá gây 1 sát thương và biến mất khi chạm Player/đất. Cooldown 2.5s, không ném khi pause/Victory.
  - Hiện có **3 con Orc**: 1 giới thiệu combat ở nửa đầu, 1 canh plateau/chìa khóa, 1 canh cửa thoát.
- **Slime** (loại quái thứ 2, M11):
  - Máu: 2. Placeholder dùng `Enemy.png` tint xanh lá, thân thấp/rộng.
  - Hành vi: nhảy từng đợt (hop) tuần tra; khi phát hiện Player trong ~5 units cùng tầm cao thì nhảy về phía Player với nhịp nhanh hơn; kiểm tra mép nền/tường nên không rơi khỏi platform; chạm vào Player gây 1 sát thương (cooldown 1s); trúng đòn bị khựng + knockback; HP ≤ 0 thì biến mất.
  - Hiện có **2 con Slime** trong màn (nửa đầu và đoạn cuối).
- **Thanh máu trên đầu enemy (M20)**: mỗi Orc/Slime có thanh máu nhỏ ngay trên collider; đầy → rỗng và xanh lá → đỏ theo HP, tự ẩn khi quái chết.
- **Boss "Trùm" (M31)**: HP 20, 2 phase (phase 2 khi HP ≤ 50%: nhanh hơn, cooldown ngắn hơn). Hành vi: đuổi Player, lao húc khi gần (2 sát thương) và ném đá khi xa (2 sát thương); có super armor khi lao, chống stun-lock và bị giới hạn trong đấu trường quanh vị trí đặt. Đặt gần cửa thoát (x≈51 trong `Level01`); cửa thoát chỉ mở khi boss đã chết **và** Player có chìa khoá. Thanh máu lớn hiển thị trên đỉnh màn hình.

### 5.4 Level & bẫy

- **1 màn ngắn tuyến tính** (`Level01`), dài khoảng 60 units (~3–4 màn hình ở ortho size 5) `[ASSUMPTION]`.
- Nền/sàn dựng bằng **Tilemap placeholder** (tile vuông màu) + `TilemapCollider2D` + `CompositeCollider2D`.
- Thành phần bắt buộc trong màn:
  - Điểm xuất phát (start).
  - Ít nhất 1 cái hố/kill zone (rơi xuống → chết → hồi sinh).
  - Bẫy gai (Hazard) gây 1 sát thương khi chạm `[ASSUMPTION]` — có ở nửa đầu và đoạn cuối trước cửa thoát.
  - 3 Orc (giới thiệu combat, canh plateau/chìa khóa, canh cửa thoát).
  - 10 đồng xu (score +1 mỗi đồng) `[ASSUMPTION]`, trong đó 2 đồng ở khu bí mật.
  - 2 bình máu (hồi +1 HP, tối đa bằng max HP): 1 trên đường chính, 1 ở khu bí mật.
  - 1 checkpoint ở giữa màn (tự kích hoạt khi chạm, đổi màu + pulse để báo đã kích hoạt).
  - 1 chìa khóa (bắt buộc để mở cửa thoát).
  - 1 cửa thoát (Exit Door): nếu có chìa khóa, chạm vào → Victory; nếu chưa có → hiện thông báo "Cần chìa khóa" và không thắng. Cửa đổi màu khi có chìa khóa, nháy đỏ khi chạm lúc còn khóa, pulse khi mở.
- **Địa hình & nhịp độ**: one-way platform (nhảy xuyên từ dưới lên) ở khu gai/hố/khu bí mật; moving platform (M19) đi lại giữa 2 điểm ở hố 1 và hố 2, mang Player theo cả trục ngang lẫn dọc; khu bí mật trên checkpoint (chuỗi platform dẫn lên ledge có thưởng); tutorial hint theo khu vực (di chuyển → nhảy → combat → kỹ năng/pause → đoạn cuối).
- Ngoài phạm vi hiện tại: cửa khóa nhiều loại, nhiều loại boss.

### 5.5 Camera

- Cinemachine 3 (`CinemachineCamera` + `CinemachineFollow` + `CinemachineConfiner2D`).
- Follow Player mượt; giới hạn trong viền màn (confiner) để không lộ vùng ngoài level.
- Orthographic size ~5 `[ASSUMPTION]`; đã có parallax 3 lớp (M15) và camera shake (M13).

### 5.6 Game flow & UI

- **Trạng thái game**: `Playing` ↔ `Paused` (Esc, M8) → `Victory`.
- **HUD (M24 → M27)**: tim máu ♥/♡ + HP hiện tại/tối đa (đỏ và nhấp nháy khi HP thấp), điểm (số xu, màu vàng), trạng thái chìa khóa (đổi màu khi có), skill bar 6 kỹ năng với cooldown (J/K/L/U/I/O).
- **Victory (M23)**: panel phủ toàn màn với tiêu đề "CHIẾN THẮNG!", thống kê (xu, số lần chết, thời gian) + hướng dẫn `R` chơi lại / `M` về Menu; trong lúc Victory, player không di chuyển/đánh được, enemy ngừng hoạt động.
- **Main Menu (M25)**: scene `MainMenu` với tiêu đề, 3 lựa chọn bàn phím `Chơi / Cài đặt / Thoát` (W/S hoặc ↑/↓, Enter/Space).
- **Pause menu (M25)**: `Pause Panel` có 4 nút `Tiếp tục / Chơi lại / Cài đặt / Về Menu` (W/S + Enter, có EventSystem cho chuột).
- **Settings (M25 → M37)**: âm lượng SFX, âm lượng nhạc, chọn nhạc nền ("Theo màn" hoặc bài cụ thể), fullscreen; lưu PlayerPrefs và áp dụng ngay.
- **Scene flow**: Menu → Level01 → Victory (`R` chơi lại / `M` về Menu), fade đen ngắn khi chuyển scene (`SceneFader`).
- **Death/Respawn**: tự động hồi sinh tại checkpoint (không cần bấm gì); HUD cập nhật lại máu đầy.
- Chưa có Save/Load tiến trình trong MVP.

### 5.7 Art & Audio

- Placeholder: sprite vuông/chữ nhật màu (`Player` xanh, `Enemy` đỏ, `Coin` vàng, `Key` vàng cam, `Health` xanh lá, `Ground` xám, `Hazard` đỏ sẫm, `ExitDoor` tím…).
- **Animation procedural (M16)**: squash/stretch khi nhảy/rơi/tiếp đất, bob nhẹ khi chạy, punch khi ra đòn; áp dụng cho Player, Orc và Slime qua child `Visual` (không ảnh hưởng collider).
- **Animation Player (M21 → M27)**: `PlayerAnimationController` điều khiển Animator cho sprite samurai (Idle/Run/Attack; Hurt xử lý qua `PlayerHealth` flash); Orc/Slime vẫn dùng `ActorAnimation` procedural.
- **Audio (M14 → M36/M37)**: SFX thật cho kỹ năng/quái/pickup/UI; nhạc nền lấy từ playlist mp3 trong `Audio/BackgroundMusic/mp3`, tự chuyển bài khi hết, phím `N`/`B` để đổi bài, chọn "Theo màn" hoặc bài cụ thể trong Cài đặt; mỗi màn có nhạc mặc định riêng. Nhạc tự pause khi tạm dừng và dừng khi thắng.
- **Presentation (M15/M17)**: địa hình tô màu theo độ sâu (mặt cỏ xanh, thân đất nâu tối dần), background parallax 3 lớp, decor cây/đá/cỏ/đuốc nhấp nháy, camera nền xanh hoàng hôn. Đuốc có **2D point light thật** (URP Light2D, cường độ flicker); tilemap/decor dùng material `Sprite-Lit-Default`, actor/background giữ unlit để luôn rõ.
- PPU/tỉ lệ: 1 tile = 1 unit, màn hình mục tiêu 16:9 `[ASSUMPTION]`.

## 6. Vertical slice (MVP)

**Mục tiêu**: một người chơi có thể mở scene `Level01`, bấm Play và trải nghiệm trọn vòng: di chuyển/nhảy mượt → né bẫy → đánh và hạ Orc → nhặt xu/bình máu → kích hoạt checkpoint → chết thử và hồi sinh đúng checkpoint → nhặt chìa khóa → mở cửa thoát → màn hình Victory → bấm R chơi lại.

**Bao gồm (Must)**: xem `docs/backlog.md` mục Vertical slice.

**Không bao gồm (out of scope MVP)**:

- Nhặt/thay đổi vũ khí, hệ thống RPG/chỉ số nâng cấp sâu (bộ 6 kỹ năng data-driven đã có).
- Cốt truyện dài, hội thoại, cắt cảnh.
- Nhiều màn, chuyển scene, save/load, main menu, settings.
- Nhiều loại boss/phase phức tạp (đã có 1 boss cơ bản), projectile kiểu khác (one-way platform, moving platform, Slime đã có).
- Gamepad/mobile/touch, hỗ trợ đa ngôn ngữ.
- Animation sprite/Animator phức tạp, art/audio asset thật (hiện dùng procedural).
- Build phát hành chính thức (chỉ chạy trong Editor; build thử nếu còn thời gian).

## 7. Giả định & câu hỏi mở

### Giả định (`[ASSUMPTION]`)

- Các con số gameplay (speed, jump, HP 5, damage 1, enemy HP 3, cooldown, số lượng xu/Orc) là mặc định ban đầu, sẽ tune khi playtest.
- Cửa thoát tự động kiểm tra chìa khóa khi player chạm vào (không cần phím Interact).
- Khi hồi sinh ở checkpoint: xu/chìa khóa/checkpoint đã nhặt được giữ nguyên; enemy còn sống không hồi sinh theo trạng thái cũ (không reset enemy).
- Màn hình Victory cho phép chơi lại bằng phím `R` (reload scene) để tiện test; chưa cần nút bấm UI.
- Scene duy nhất `Level01` dùng cho cả gameplay và test.

### Câu hỏi mở

- Không có câu hỏi nào chặn triển khai vertical slice. Các lựa chọn trên sẽ được xác nhận khi playtest.
