# Mẫu tài liệu

Các mẫu dưới đây để ghi vào `docs/`. Giữ ngắn gọn, đủ để agent/code dựa vào; không cần văn vẻ dài dòng. Xoá phần gợi ý trong ngoặc khi điền.

---

## 1. `docs/GDD.md` — Game Design Document ngắn (1–2 trang)

```markdown
# <Tên game> — GDD

## 1. Tóm tắt
- Thể loại: (precision / action / puzzle platformer…)
- Câu pitch 1 câu: …
- Nền tảng mục tiêu: (PC keyboard+gamepad / mobile…)
- Phong cách art/audio: …

## 2. Tầm nhìn & cảm giác chơi
- Người chơi cảm thấy gì khi chơi? (nhanh, chính xác, căng thẳng, thư giãn…)
- Game tham chiếu: …

## 3. Core loop
- Vòng ngắn (10–30s): …
- Vòng màn chơi: …
- Phần thưởng/tiến trình: …

## 4. Điều khiển
| Hành động | Keyboard | Gamepad | Mobile |
|---|---|---|---|
| Move | A/D, ←/→ | Left stick | … |
| Jump | Space | South | … |
| Attack | J | West | … |

## 5. Cơ chế chính
### 5.1 Player
- Thông số dự kiến: moveSpeed, jumpForce, gravity, coyote time, jump buffer…
- Kỹ năng: nhảy, dash, tấn công… (cái nào có trong vertical slice)

### 5.2 Combat & kẻ địch
- Loại kẻ địch: tên, hành vi, máu, damage, tốc độ…
- Cơ chế gây/nhận sát thương, knockback, invulnerability.

### 5.3 Level
- Cấu trúc màn, tilemap, bẫy, one-way platform, checkpoint, đích đến.

### 5.4 Game flow
- Menu → chơi → thắng/thua → retry/về menu.
- HUD hiển thị gì; pause; save/load (nếu có).

## 6. Vertical slice (MVP)
- Mục tiêu: người chơi trải nghiệm được trọn vòng chơi trong 1 màn ngắn.
- Bao gồm: (liệt kê must-have)
- Không bao gồm (out of scope): (liệt kê rõ)

## 7. Giả định & câu hỏi mở
- [ASSUMPTION] …
- Câu hỏi mở: …
```

---

## 2. `docs/features/<ten-tinh-nang>.md` — Feature spec

```markdown
# Feature: <Tên tính năng>

## Mục tiêu
- Vấn đề người chơi gặp / trải nghiệm muốn tạo: …
- Liên quan đến yêu cầu nào trong GDD/backlog: …

## Phạm vi
- Trong phạm vi: …
- Ngoài phạm vi: …

## Hành vi mong đợi
- Input/kích hoạt: …
- Luồng chính (happy path): bước 1 → bước 2 → …
- Trạng thái & điều kiện chuyển state: …
- Tương tác với hệ thống khác (animation, UI, audio, camera, save): …

## Edge cases
- Spam input: …
- Khi đang ở state khác (trên không, hurt, pause…): …
- Khi thiếu reference/cấu hình: …

## Acceptance criteria (Given/When/Then)
- **Given** <bối cảnh>, **When** <hành động>, **Then** <kết quả quan sát được>.
- **Given** …, **When** …, **Then** ….

## Test plan (thao tác trong Unity)
1. Vào Play, …
2. Nhấn …, quan sát …

## Ghi chú kỹ thuật / rủi ro
- Script/component dự kiến, field Inspector cần gán: …
- Rủi ro: …
```

---

## 3. `docs/architecture.md` — Phân tích hệ thống & kiến trúc

```markdown
# Architecture — <Tên game>

## 1. Bối cảnh kỹ thuật
- Unity <version>, URP 2D, package: …
- Scene: …
- Layer/Tag: …
- Quy ước chung: xem skill `unity-2d-platformer`.

## 2. Sơ đồ hệ thống
(Mô tả ngắn hoặc sơ đồ text)

```text
Input → PlayerController → Rigidbody2D/Physics
                        → PlayerAnimation → Animator
                        → PlayerCombat → IDamageable (EnemyHealth / PlayerHealth)
GameManager ← events (PlayerDied, EnemyKilled, CheckpointActivated…)
HUD ← events (HealthChanged, ScoreChanged…)
```

## 3. Hệ thống chi tiết
### 3.1 <Hệ thống A>
- Mục đích: …
- Entity/script: …
- Input: …
- State: ...
- Output/event: …
- Dữ liệu cấu hình (Inspector/ScriptableObject): …
- Test scenario: …

### 3.2 <Hệ thống B>
...

## 4. Entity & state
| Entity | States | Chuyển state | Ghi chú |
|---|---|---|---|
| Player | Idle, Run, Jump, Fall… | … | … |
| Enemy | Idle, Patrol, Chase… | … | … |

## 5. Layer / Tag / Physics
| Layer | Dùng cho | Va chạm với |
|---|---|---|
| Ground | Tilemap, sàn | Player, Enemy |

## 6. Cấu trúc scene & prefab
- Scene: …
- Prefab: …
- Hierarchy chính: …

## 7. Rủi ro, giả định, quyết định
- Rủi ro: … → giảm thiểu: …
- [ASSUMPTION] …
- Xem `docs/decisions.md`.

## 8. Thứ tự triển khai đề xuất
1. …
2. …
```

---

## 4. `docs/backlog.md` — Backlog & acceptance criteria

```markdown
# Backlog

## Vertical slice (Must)
| # | Tính năng | Mô tả ngắn | Acceptance criteria | Ưu tiên | Trạng thái |
|---|---|---|---|---|---|
| 1 | Player movement | Đi, nhảy, flip, animation cơ bản | Given đứng trên Ground, When giữ D, Then di chuyển sang phải với tốc độ ~7; When bấm Space, Then nhảy lên… | P0 | Todo |
| 2 | … | … | … | P0 | Todo |

## Should (sau vertical slice)
- …

## Could (nếu còn thời gian)
- …

## Won't (out of scope phiên bản này)
- …
```

- **Must** = bắt buộc cho vertical slice; **Should** = nên có; **Could** = nice-to-have; **Won't** = rõ ràng không làm lúc này.
- Mỗi dòng phải có acceptance criteria kiểm chứng được hoặc ghi rõ "chưa đủ rõ — cần làm rõ".

---

## 5. `docs/decisions.md` — Decision log

```markdown
# Decision Log

| Ngày | Quyết định | Lý do | Phương án bị loại | Ảnh hưởng |
|---|---|---|---|---|
| 2026-12-19 | Dùng URP 2D + New Input System | Đã có sẵn trong project, hỗ trợ lighting + gamepad | Legacy Input Manager | Toàn bộ input, lighting |
| … | … | … | … | … |
```

Ghi các quyết định lớn: engine/package, kiến trúc giao tiếp, cách lưu dữ liệu, phạm vi bị cắt, thay đổi yêu cầu quan trọng.

---

## 6. Mẹo viết acceptance criteria

- Dùng **Given / When / Then** với kết quả **quan sát được trong Unity** (vị trí, state, UI, log, animation).
- Tránh từ mơ hồ: "mượt", "đẹp", "hợp lý" → thay bằng số đo hoặc hành vi cụ thể.
- Mỗi tiêu chí chỉ kiểm tra một hành vi; có thể có nhiều tiêu chí cho một tính năng.
- Với game feel (cảm giác nhảy/chạy), ghi giá trị mặc định ban đầu + ghi chú "sẽ tune trong Play mode" thay vì cố định tuyệt đối.
- Luôn có ít nhất một tiêu chí cho **edge case** quan trọng (chết, pause, spam input…).
