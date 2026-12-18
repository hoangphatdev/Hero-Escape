# Checklist phân tích hệ thống

Dùng checklist này ở Bước 3 của skill để không bỏ sót hệ thống/trường hợp quan trọng. Với mỗi mục: trả lời ngắn trong `docs/architecture.md` nếu có liên quan; mục không áp dụng ghi "N/A".

---

## 1. Bối cảnh & ràng buộc

- [ ] Engine/version, render pipeline, package đã cài (kiểm tra `Packages/manifest.json`, `ProjectSettings/ProjectVersion.txt`).
- [ ] Nền tảng build mục tiêu, tỉ lệ màn hình, pixel perfect/PPU.
- [ ] Mục tiêu vertical slice & out-of-scope.
- [ ] Ràng buộc về thời gian, kỹ năng team, license asset.
- [ ] Điểm bắt đầu của codebase: project trống, code mẫu còn giữ, hay cần dọn.

## 2. Actors / Entities

- [ ] Player: trách nhiệm, component, chỉ số (speed, jump, health…).
- [ ] Enemy types: mỗi loại một dòng (hành vi, máu, damage, tốc độ, phạm vi).
- [ ] Projectile / hitbox / hazard / platform / collectible / checkpoint / goal.
- [ ] UI entities (HUD, menu, popup) và ai điều khiển chúng.
- [ ] Với mỗi entity: ai tạo, ai huỷ, sống ở scene hay prefab, có pool không.

## 3. Cơ chế & State machine

- [ ] Player states: Idle, Run, Jump, Fall, Attack, Dash, Hurt, Dead (chọn mục áp dụng).
- [ ] Điều kiện chuyển state (input, grounded, velocity, timer, animation event).
- [ ] Enemy states: Idle, Patrol, Chase, Attack, Hurt, Dead; điều kiện chuyển và reset.
- [ ] Game states: Menu, Playing, Paused, GameOver, Victory; ai sở hữu và chuyển state.
- [ ] Animation state tương ứng và parameter Animator cần có (thống nhất tên).
- [ ] Có state nào bị bỏ quên không (vd player chết giữa không trung, pause khi đang attack, enemy bị hurt liên tục)?

## 4. Input

- [ ] Action map & danh sách action (Move, Jump, Attack, Dash, Interact, Pause…).
- [ ] Binding cho keyboard/gamepad/touch; kiểm tra trùng phím (vd W vừa Move vừa Jump).
- [ ] Kiểu action (Value/Button/PassThrough), interaction (Hold/Tap/Press).
- [ ] Luồng input: event-driven hay polling? Ai subscribe/unsubscribe?
- [ ] Input khi pause/menu/chết có bị chặn không?
- [ ] UI dùng `InputSystemUIInputModule` (nếu dùng New Input System).

## 5. Physics & collision

- [ ] Layer & tag: Player, Ground, OneWayPlatform, Enemy, Hazard, Collectible, Projectile, UI; ma trận va chạm (ai va chạm ai).
- [ ] Physics2D settings: gravity, queriesHitTriggers, queriesStartInColliders, simulation mode.
- [ ] Rigidbody2D: Dynamic/Kinematic/Static; freeze rotation; interpolation; collision detection.
- [ ] Ground check: cách làm (Overlap/BoxCast), layer mask, kích thước, có null-check.
- [ ] One-way platform: PlatformEffector2D hay logic riêng? Cách rơi xuyên?
- [ ] Hitbox/hurtbox: trigger hay overlap query? Layer mask? Tránh tự trúng mình.
- [ ] Knockback/impulse, giới hạn vận tốc, tránh kẹt tường/trần.
- [ ] Va chạm đặc biệt: hazard (chết ngay hay trừ máu), kill zone, trigger checkpoint/goal.

## 6. Dữ liệu & cấu hình

- [ ] Chỉ số nào nên để `[SerializeField]` trong Inspector, chỉ số nào nên tách `ScriptableObject` (vd EnemyStats, PlayerStats, LevelConfig).
- [ ] Dữ liệu runtime (máu hiện tại, cooldown, checkpoint) lưu ở đâu, reset khi nào.
- [ ] Dữ liệu save (nếu có): schema, versioning, vị trí lưu, khi nào ghi/đọc.
- [ ] Bảng dữ liệu màn chơi/level nếu có nhiều màn (Scene riêng hay data-driven?).

## 7. Giao tiếp giữa các hệ thống

- [ ] Ai cần biết sự kiện gì: HealthChanged, Died, EnemyKilled, CoinCollected, CheckpointActivated, LevelCompleted…
- [ ] Cách giao tiếp: serialized reference, `UnityEvent`, C# event, interface, hay singleton? Chọn cách đơn giản nhất đủ dùng.
- [ ] Nếu dùng singleton/static: xử lý domain reload tắt (reset trong `Awake` hoặc `[RuntimeInitializeOnLoadMethod]`).
- [ ] Vòng đời subscribe/unsubscribe (`OnEnable`/`OnDisable`).
- [ ] Tránh `FindObjectOfType`/`Find` trong Update; cache reference.

## 8. Scene, prefab & asset

- [ ] Danh sách scene và mục đích; scene nào trong Build Settings.
- [ ] Object nào là prefab (Player, Enemy, Coin, Projectile…), object nào đặt trực tiếp trong scene.
- [ ] Cấu trúc hierarchy: Group theo hệ thống, object cha chứa logic.
- [ ] Sorting layers/order, material (Sprite-Lit cho URP 2D), URP 2D Lights.
- [ ] Cách quản lý `.meta`/GUID; không đổi tên/xoá asset có tham chiếu.
- [ ] Tilemap: Grid, Tilemap layers, Tile Palette, CompositeCollider2D, layer Ground.
- [ ] Camera: Cinemachine follow/confiner, bounds, pixel perfect.

## 9. UI / UX / Audio

- [ ] HUD: thành phần, cập nhật từ event nào, định dạng hiển thị.
- [ ] Menu: Main, Pause, Game Over, Victory, Settings; điều hướng bằng chuột/phím/gamepad.
- [ ] Canvas mode (Overlay/Camera/Screen Space) và EventSystem.
- [ ] SFX/music: sự kiện nào phát âm thanh gì, âm lượng, loop.
- [ ] Feedback: hit flash, damage number, screen shake, particle, hit stop.

## 10. Edge cases & test scenarios

- [ ] Chết khi đang ở trên không/đang attack/đang dash.
- [ ] Pause khi đang trong animation/cooldown; resume có bị lệch timer không.
- [ ] Spam input (nhảy liên tục, attack liên tục, pause liên tục).
- [ ] Rơi ra ngoài map; kẹt giữa tile/hai collider; đi xuyên tường khi tốc độ cao.
- [ ] Enemy mất target (player chết/dịch chuyển), enemy rơi khỏi map, nhiều enemy cùng lúc.
- [ ] Restart màn/load checkpoint: state nào cần reset (máu, cooldown, camera, UI, event).
- [ ] Chuyển scene: object persistent, singleton trùng lặp.
- [ ] Màn hình tỉ lệ khác nhau (16:9, 21:9, 4:3) nếu có.

## 11. Hiệu năng & rủi ro

- [ ] Tránh cấp phát trong Update/FixedUpdate (`OverlapCircleAll`, `GetComponent`, `Camera.main`, string concat).
- [ ] Số lượng object/particle/bullet tối đa; có cần object pool không.
- [ ] Rủi ro kỹ thuật (API Unity 6, package version, domain reload, LFS) và cách giảm thiểu.
- [ ] Phụ thuộc giữa các tính năng; thứ tự triển khai an toàn.

## 12. Mapping sang Unity (bảng gợi ý)

| Yêu cầu | Script/Component dự kiến | Ghi chú |
|---|---|---|
| Player di chuyển + nhảy | `PlayerController` (+ `PlayerAnimation`) | Rigidbody2D Dynamic, freeze rotation, ground check layer Ground |
| … | … | … |

Với mỗi hệ thống chính, viết một dòng: **input → xử lý/state → output/event → dữ liệu cấu hình → test**.

---

## 13. Câu hỏi kiểm tra chất lượng phân tích

Trước khi chốt `docs/architecture.md`, tự hỏi:

- Yêu cầu nào đang mâu thuẫn nhau?
- Hệ thống nào chưa có owner rõ ràng (ai tạo, ai cập nhật, ai huỷ)?
- Dữ liệu gì bị trùng nguồn (2 nơi cùng giữ máu player/điểm số)?
- State nào thiếu đường thoát (vd Hurt kẹt mãi, Pause không resume được)?
- Test nào chứng minh yêu cầu đã đạt? Nếu không viết được acceptance criteria → yêu cầu còn mơ hồ.
- Nếu bỏ một tính năng khỏi vertical slice thì hệ thống nào bị ảnh hưởng?
