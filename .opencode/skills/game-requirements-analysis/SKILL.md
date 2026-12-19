---
name: Game Requirements & System Analysis
description: Lấy yêu cầu, phỏng vấn thiết kế game, phân tích hệ thống và viết tài liệu trước khi code (GDD, architecture, backlog, feature spec, acceptance criteria). Dùng khi bắt đầu dự án game mới, thêm tính năng lớn, yêu cầu còn mơ hồ, cần phân tích hệ thống hoặc chốt phạm vi vertical slice.
---

# Game Requirements & System Analysis

Skill này dùng để **hiểu đúng cần làm gì và thiết kế hệ thống trước khi viết code**. Nó không thay thế skill triển khai (`unity-2d-platformer`); nó tạo ra đầu vào rõ ràng cho skill đó.

Tài liệu tham chiếu (đường dẫn tính từ thư mục skill):

- `references/question-bank.md` — bộ câu hỏi phỏng vấn theo nhóm chủ đề + câu hỏi Quick mode.
- `references/system-analysis-checklist.md` — checklist phân tích hệ thống và mapping sang Unity.
- `references/doc-templates.md` — mẫu GDD, feature spec, architecture, backlog, decision log.

---

## 1. Khi nào dùng

- Bắt đầu dự án game mới (đặc biệt 2D platformer).
- Thêm tính năng/hệ thống lớn chưa rõ yêu cầu.
- Cần biến ý tưởng mơ hồ thành spec kiểm chứng được.
- Cần phân tích kiến trúc, luồng dữ liệu, state, rủi ro trước khi code.
- Cần chốt phạm vi vertical slice/MVP và acceptance criteria.

**Không dùng skill này để code.** Sau khi chốt spec, chuyển sang `unity-2d-platformer` (hoặc skill dev tương ứng) để triển khai.

---

## 2. Nguyên tắc bắt buộc

1. **Không code trong bước phân tích** trừ khi user yêu cầu rõ ràng. Không sửa file gameplay.
2. **Hỏi theo đợt**: mỗi lượt tối đa ~5–7 câu quan trọng nhất; ưu tiên câu ảnh hưởng kiến trúc/phạm vi. Mỗi câu đưa lựa chọn ngắn gọn + **đề xuất mặc định** để user trả lời nhanh.
3. **Không hỏi thừa**: tự khảo sát repo/tài liệu hiện có trước (code, docs, `references/project-state.md` của skill dev, README) để chỉ hỏi những gì thật sự chưa biết.
4. **Phân loại rõ thông tin**:
   - `Đã chốt` — user xác nhận hoặc có trong tài liệu.
   - `[ASSUMPTION]` — giả định tạm thời khi user chưa trả lời/không muốn trả lời; ghi rõ ảnh hưởng và cần xác nhận lại.
   - `Câu hỏi mở` — chưa có câu trả lời, chưa được tự ý quyết.
5. **Yêu cầu phải kiểm chứng được**: mỗi yêu cầu viết dưới dạng hành vi quan sát được, tránh mơ hồ kiểu "game vui", "nhân vật mượt" → "tốc độ chạy 7 units/s, nhảy cao 3 tiles, có coyote time 0.1s".
6. **Ưu tiên vertical slice/MVP**: xác định rõ phần must-have nhỏ nhất chơi được và **out-of-scope**; ý tưởng ngoài phạm vi ghi vào backlog, không tự thêm scope.
7. **Một nguồn sự thật**: khi user đổi ý, cập nhật tài liệu và decision log; xoá bỏ thông tin cũ mâu thuẫn thay vì để hai phiên bản song song.
8. **Không tự bịa quyết định lớn** (thể loại, nền tảng, scope, art style) khi chưa hỏi. Nếu bí, ghi vào câu hỏi mở.
9. **Trả lời bằng tiếng Việt**, giữ thuật ngữ kỹ thuật/code bằng tiếng Anh.
10. Trước khi ghi/ghi đè tài liệu vào `docs/`, kiểm tra file đã tồn tại chưa; nếu đã có nội dung của user thì đọc và cập nhật, không ghi đè mù quáng.
11. **Tracking tiến trình**: đầu mỗi session đọc `PROGRESS.md` ở repo root; sau khi hoàn thành mỗi phase/bước lớn (kể cả bước chốt tài liệu) cập nhật trạng thái, file đã sửa và ghi chú còn dở; giữ `PROGRESS.md` tối đa 50 dòng.

---

## 3. Hai chế độ chạy

| Chế độ | Khi nào | Độ sâu |
|---|---|---|
| **Quick** | Prototype/học tập, user muốn bắt tay nhanh | Hỏi 1 lượt ~8 câu cốt lõi (xem `question-bank.md` mục Quick), viết GDD ngắn + backlog + định nghĩa vertical slice, phân tích hệ thống ở mức vừa đủ |
| **Full** | Dự án nghiêm túc hoặc tính năng lớn | Hỏi nhiều đợt theo nhóm, phân tích hệ thống đầy đủ (entity, state, data, event, edge case, rủi ro), viết GDD + architecture + backlog + acceptance criteria chi tiết |

Nếu user không nói chế độ: mặc định **Quick** cho lần đầu khởi động dự án và **Full** cho phân tích hệ thống/tính năng lớn. Luôn nói rõ đang chạy chế độ nào.

---

## 4. Quy trình 5 bước

### Bước 1 — Context scan
- Đọc tài liệu/code hiện có liên quan: `docs/`, README, cấu trúc `Assets/`, `ProjectSettings/`, skill dev liên quan (`unity-2d-platformer` + references của nó).
- Tóm tắt ngắn những gì **đã biết** và **chưa biết**.
- Xác định loại task: dự án mới / tính năng mới / thay đổi hệ thống / điều tra vấn đề.

### Bước 2 — Elicitation (lấy yêu cầu)
- Chọn câu hỏi từ `references/question-bank.md` theo loại task; bỏ câu đã có câu trả lời.
- Hỏi từng đợt theo thứ tự ưu tiên: tầm nhìn & thể loại → core loop → điều khiển/camera → thắng/thua → phạm vi & nền tảng → art/audio/kỹ thuật.
- Sau mỗi lượt trả lời: tóm tắt lại điều đã chốt, nêu giả định, hỏi tiếp nếu cần. Không hỏi lại câu đã trả lời.
- Với dự án mới, chốt **định nghĩa vertical slice** trước khi đi sâu chi tiết.

### Bước 3 — System analysis (phân tích hệ thống)
- Dùng `references/system-analysis-checklist.md` để rà: entity/actor, cơ chế, state machine, input, physics/collision/layer, data/config, sự kiện & giao tiếp, scene/prefab/asset, UI/UX, save/load, audio, edge case, hiệu năng, rủi ro.
- Với mỗi hệ thống, mô tả: mục đích → input → xử lý/state → output/event → dữ liệu cấu hình → Unity component/script dự kiến → test scenario.
- Chủ động chỉ ra: mâu thuẫn giữa các yêu cầu, thiếu state (vd chết/hurt/fall), luồng dữ liệu vòng vo, phụ thuộc rủi ro, thứ tự triển khai.
- Ghi các quyết định kiến trúc lớn vào decision log (kèm lý do và phương án bị loại).
- Trình bày phân tích cho user xác nhận trước khi chốt spec.

### Bước 4 — Spec & acceptance criteria
- Viết/t cập nhật tài liệu theo `references/doc-templates.md`:
  - `docs/GDD.md` — tầm nhìn, core loop, cơ chế, điều khiển, game flow, phạm vi.
  - `docs/architecture.md` — sơ đồ hệ thống, entity/state, data flow, cấu trúc Unity, rủi ro.
  - `docs/backlog.md` — Must/Should/Could/Won't, ưu tiên, acceptance criteria.
  - `docs/decisions.md` — decision log (nếu có quyết định lớn).
  - Với một tính năng cụ thể: `docs/features/<ten-tinh-nang>.md` theo mẫu feature spec.
- Acceptance criteria viết dạng Given/When/Then, kiểm chứng được bằng thao tác trong Unity.
- Ghi rõ **Out of scope** và **Definition of Done** của vertical slice.

### Bước 5 — Handoff sang triển khai
- Tóm tắt đầu ra cho user: yêu cầu đã chốt, giả định, câu hỏi mở, file docs đã tạo, thứ tự triển khai đề xuất.
- Gợi ý dùng skill `unity-2d-platformer` để implement từng mục trong backlog, bắt đầu từ vertical slice.
- Không tự code; chờ user yêu cầu triển khai (hoặc chuyển agent dev).

---

## 5. Đầu ra mặc định

Khi user yêu cầu "phân tích/lấy yêu cầu/viết spec", tạo các file sau (nếu chưa có thì tạo mới, có rồi thì cập nhật):

```text
docs/
├── GDD.md
├── architecture.md
├── backlog.md
└── decisions.md        # chỉ tạo khi có quyết định cần ghi lại
```

Nếu user chỉ hỏi tư vấn hoặc chưa muốn ghi file, trả lời trực tiếp trong chat theo cấu trúc báo cáo bên dưới và hỏi có muốn lưu thành docs không.

---

## 6. Định dạng báo cáo trả lời user

1. **Tóm tắt đã chốt** — vài gạch đầu dòng quan trọng nhất.
2. **Giả định cần xác nhận** — `[ASSUMPTION]` kèm ảnh hưởng nếu sai.
3. **Câu hỏi mở** — chỉ liệt kê câu chưa trả lời, ưu tiên câu chặn triển khai.
4. **Phân tích hệ thống chính** — hệ thống/entity/state/data flow/rủi ro (tóm tắt, chi tiết nằm trong docs).
5. **Đề xuất bước tiếp theo** — thứ tự ưu tiên và vertical slice đề xuất.
6. **File đã tạo/cập nhật** — đường dẫn cụ thể.

---

## 7. Với dự án 2D platformer Unity

Khi phân tích, luôn cân nhắc tối thiểu các nhóm sau và ghi rõ trong docs:

- **Player**: di chuyển, nhảy (coyote time/jump buffer/variable jump), dash, tấn công, máu, hurt/invulnerability, chết/respawn.
- **Camera**: follow, dead zone, confiner, parallax, shake.
- **Level**: tilemap, one-way platform, bẫy/kill zone, checkpoint, đích đến, bố cục màn.
- **Enemy/Combat**: loại quái, FSM, hitbox/hurtbox, knockback, hit feedback, loot.
- **Game flow**: trạng thái game, pause, win/lose, restart, chuyển màn, save/load.
- **UI/Audio**: HUD, menu, SFX, nhạc nền.
- **Input**: action map, binding keyboard/gamepad/mobile, tránh trùng phím.
- **Kiến trúc Unity**: scene/prefab, layer/tag, ScriptableObject config, event/giao tiếp, domain reload.

Luôn đối chiếu với giới hạn kỹ thuật thực tế của repo (Unity version, package đã cài) thay vì giả định package có sẵn.
