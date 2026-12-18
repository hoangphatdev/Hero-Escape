---
name: Unity 2D Platformer Dev
description: Hướng dẫn phát triển game 2D platformer Unity 6 trong repo Hero-Escape. Dùng khi thêm/sửa tính năng gameplay, viết script C# Unity, thiết kế hệ thống platformer (movement, jump, combat, enemy, camera, tilemap, UI, save), debug lỗi Unity, hoặc cần hiểu cấu trúc project trước khi code.
---

# Unity 2D Platformer — Hero Escape

Đây là skill hướng dẫn agent hiểu project và làm việc đúng convention. **Đọc hết file này trước khi sửa bất kỳ file nào.**

Tài liệu tham chiếu (đọc khi cần, đường dẫn tính từ thư mục skill):

- `references/project-state.md` — trạng thái chi tiết của scene, script, input, animator, asset và các vấn đề kỹ thuật hiện có.
- `references/platformer-blueprint.md` — lộ trình và recipe triển khai các hệ thống platformer (movement feel, combat, enemy AI, level, UI, save…).

---

## 1. Bối cảnh project

| Hạng mục | Giá trị |
|---|---|
| Engine | Unity **6000.6.11f1** (Unity 6), URP 2D 17.6.0, chỉ 1 scene `Assets/Scenes/SampleScene.unity` |
| Input | **New Input System** 1.20.1 (`PlayerInput` + `InputAction`), asset đang dùng: `Assets/Input/PlayerInput.inputactions` |
| Camera | Cinemachine 6.6.0 (Cinemachine 3 API: `CinemachineCamera`, follow, confiner 2D với `CameraBounding`) |
| 2D | SpriteRenderer, 2D Lights (Global Light 2D), Tilemap + Tilemap Extras, 2D Animation/Aseprite importer |
| UI / Test | uGUI 2.6.0 (kèm TextMeshPro), Test Framework 1.8.0 |
| C# | Không namespace, **không có asmdef** → mọi script runtime thuộc `Assembly-CSharp` |
| Git | Nhánh `main`, remote `origin` (`hoangphatdev/Hero-Escape`). Không tự commit/push khi user chưa yêu cầu |

Lưu ý môi trường:

- **Không có Unity Editor/CLI và không có dotnet trong môi trường agent** → không compile/chạy thử được. Phải tự rà code kỹ và ghi rõ các bước kiểm tra trong Unity Editor cho user.
- **Disable Domain Reload đang bật** (`EditorSettings` có Enter Play Mode Options) → static field không tự reset khi bấm Play. Không dùng static mutable state bừa bãi; nếu buộc phải dùng thì reset thủ công hoặc tránh.
- Ảnh PNG trong repo được quản lý bằng **Git LFS**; ở một số môi trường có thể chỉ là file text con trỏ LFS. Không sửa/đọc chúng như ảnh thật, không "fix" các file đó.
- Chưa có prefab, tile asset, UI, audio clip. Art có sẵn: sprite nhân vật `Assets/Sprites/Characters/{human_base,orc_base}.png` (PPU 16, spriteMode Multiple) và bộ tileset Mossy trong `Assets/Tilemaps/` (mới là ảnh, chưa tạo Tile/Palette/Tilemap).

---

## 2. Quy tắc bắt buộc

1. **Đọc trước khi sửa**: xem script/scene/asset liên quan và giữ nhất quán pattern đang có. Không đoán mò tên field hay hành vi.
2. **Thay đổi tối thiểu, đúng phạm vi**: không refactor lớn, không đổi tên/xoá file, class, field `[SerializeField]`, tag, layer hay parameter Animator ngoài yêu cầu. Không sửa file không liên quan.
3. **Không phá tham chiếu serialized**:
   - Không xoá/đổi tên `*.meta`. Khi di chuyển asset phải di chuyển kèm `.meta` để giữ GUID.
   - Tạo script C# mới trong `Assets/`: tạo kèm `.meta` với `guid` 32 ký tự hex mới (dùng `uuidgen | tr -d '-'`) theo format `.cs.meta` hiện có, hoặc để Unity tự sinh và nhắc user mở project. Không tạo GUID trùng.
   - **Hạn chế sửa tay YAML** của `.unity`, `.prefab`, `.controller`, `.asset`. Chỉ sửa khi thật sự cần, đúng fileID/GUID, thay đổi nhỏ và kiểm tra `git diff`. Việc nối dây Inspector (gán reference, kéo component, tạo prefab, sửa Animator) nếu không chắc chắn → ghi hướng dẫn thủ công cho user thay vì sửa YAML liều.
4. **Chỉ dùng New Input System** (`UnityEngine.InputSystem`). Không dùng `UnityEngine.Input`, `Input.GetAxis`, `Input.GetKey`, `StandaloneInputModule`. Khi làm UI nhớ dùng `InputSystemUIInputModule`.
5. **Không thêm/gỡ package** trong `Packages/manifest.json` khi chưa hỏi user.
6. **Không bịa API**: dùng API Unity 6 hiện hành (xem mục 5). Không dùng API đã bỏ/legacy nếu có thay thế.
7. **Không để lại rác debug**: `Debug.Log` dày đặc, code chết, biến thừa phải dọn hoặc bọc `#if UNITY_EDITOR`. Giữ log hữu ích nếu user cần debug.
8. **Giao tiếp bằng tiếng Việt** (trừ thuật ngữ/code/tên file), ngắn gọn, có file path cụ thể.

---

## 3. Cấu trúc thư mục & convention code

### Thư mục

```text
Assets/
  Animations/{Player,Enemy}/        # AnimatorController + clip
  Audio/{Music,SFX}/                # hiện trống
  Input/PlayerInput.inputactions    # action map "Player" đang được PlayerInput dùng
  Prefabs/{Characters,Environment,UI}/   # hiện trống
  Scenes/SampleScene.unity          # scene duy nhất, đang trong Build Settings
  Scripts/
    Core/                           # game flow, scene, save, event bus... (hiện trống)
    Gameplay/Player/                # PlayerController, PlayerCombat, PlayerAnimation, IDamageable, EnemyHealth
    Gameplay/Enemy/                 # EnemyController (mới là stub)
    UI/  Utilities/                 # hiện trống
  Settings/                         # URP, renderer, input settings, project-wide input actions
  Sprites/  Materials/  Tilemaps/
```

Quy tắc đặt script:

- File name **trùng** tên class `MonoBehaviour`/`ScriptableObject` (Unity yêu cầu để serialize trong scene/prefab).
- Mỗi file một class chính; interface/struct nhỏ có thể để cùng file nếu liên quan chặt.
- Script gameplay mới đặt theo feature: `Assets/Scripts/Gameplay/<Feature>/...`; hệ thống dùng chung ở `Core/` hoặc `Utilities/`; UI ở `UI/`.
- **Không tạo namespace** (giữ global như code hiện tại) trừ khi user yêu cầu.
- Script dùng `UnityEditor` bắt buộc bọc `#if UNITY_EDITOR` hoặc đặt trong `Assets/Editor/` / `Assets/Scripts/Editor/`; nếu không sẽ lỗi build player.
- Dự án **chưa có asmdef và test assembly**. Không tự thêm asmdef phức tạp; nếu muốn thêm unit test, hỏi user trước (vì tách asmdef ảnh hưởng toàn bộ code).

### C# style (theo code hiện có)

- Field serialize: `[SerializeField] private float _moveSpeed = 6f;` (`_camelCase` là pattern mới hơn trong `PlayerCombat`, `EnemyHealth`; file cũ `PlayerController` dùng `moveSpeed` — khi sửa file nào thì theo file đó, file mới dùng `_camelCase`).
- Gom field theo `[Header("...")]`; không để `public` field nếu không cần (dùng `[SerializeField] private` + property `PascalCase` khi cần expose).
- Method/property/class: `PascalCase`. Biến local/tham số: `camelCase`. Sự kiện/handler: `OnXxx`.
- Component cache trong `Awake()` bằng `GetComponent<T>()`; dùng `[RequireComponent(typeof(...))]` khi component là bắt buộc.
- Input event: subscribe trong `OnEnable()`, **luôn unsubscribe trong `OnDisable()`** (domain reload tắt nên rò rỉ event rất dễ xảy ra).
- Animator: cache `Animator.StringToHash("Param")` thành `static readonly int`; gọi `SetFloat/SetBool/SetTrigger` từ code, không hardcode string mỗi frame.
- Null-check reference serialize (`groundCheck`, `_attackPoint`…) hoặc log cảnh báo rõ ràng; tránh NullReference khi user quên gán trong Inspector.
- Tag/layer: dùng `CompareTag("Enemy")`, `LayerMask` serialize hoặc `LayerMask.GetMask("Ground", "Enemy")`; **không hardcode số layer**. Hiện tại: layer 3 = Enemy, layer 5 = UI, layer 6 = Ground; tag: `Enemy`, `Ground`, `Player`.
- Physics: xử lý di chuyển trong `FixedUpdate()`, input/animation/flip trong `Update()`. Cooldown dùng `Time.time` hoặc timer.
- `IDamageable`: khi quét collider, dùng `GetComponentInParent<IDamageable>()` (không chỉ `GetComponent` trên chính collider) để chịu được hitbox nằm ở child.
- Comment ngắn gọn, tiếng Việt hoặc English đều được; giữ comment hữu ích hiện có, không thêm comment thừa.

---

## 4. Quy trình làm việc cho mỗi task

1. **Làm rõ yêu cầu** nếu mơ hồ (mục tiêu, hành vi mong muốn, ràng buộc). Nếu đủ rõ, chọn giải pháp đơn giản nhất khớp kiến trúc hiện có, không hỏi thừa.
2. **Khảo sát**: đọc `references/project-state.md`, các script và phần scene/asset liên quan (`grep` GUID/tên object nếu cần). Xác định cái gì đã có, cái gì còn thiếu.
3. **Thiết kế ngắn gọn**: nêu rõ component mới/sửa, field serialize mới cần gán trong Inspector, ảnh hưởng lên scene/prefab/animator/input. Nếu task lớn, chia bước nhỏ để user test được từng bước.
4. **Triển khai**:
   - Ưu tiên mở rộng script hiện có hơn tạo hệ thống song song.
   - Tạo/sửa script C# + `.meta` nếu là file mới.
   - Nếu cần thêm action Input System: sửa JSON `Assets/Input/PlayerInput.inputactions` cẩn thận (giữ cấu trúc, thêm `id` GUID mới cho action/binding), và nhắc user kiểm tra lại trong Input Actions editor. Không đụng các action khác.
   - Nếu tính năng cần thao tác Editor (gán sprite, tạo Tilemap, tạo prefab, sửa Animator transitions, gắn component vào object) → **không bịa YAML phức tạp**; đưa checklist thủ công chính xác từng bước trong báo cáo.
5. **Tự kiểm tra** theo checklist mục 7.
6. **Báo cáo** theo format mục 8.

---

## 5. Ghi nhớ API Unity 6 & package

- **Rigidbody2D**: dùng `rb.linearVelocity` (Unity 6), **không** `rb.velocity` (đã cũ). Player hiện là Dynamic, Gravity Scale 1, Freeze Rotation Z, Interpolate bật.
- **Tìm object**: dùng `FindFirstObjectByType<T>()` / `FindAnyObjectByType<T>()`; tránh `FindObjectOfType` (obsolete) và hạn chế `GameObject.Find`.
- **Input System**: `PlayerInput` của Player đang để notification behavior = Invoke C# Events; đọc action qua `playerInput.actions["Move"]`. Không gọi `Enable()`/`Disable()` trùng lặp với vòng đời `PlayerInput`. Khi thêm action mới, kiểm tra map `Player`.
- **Cinemachine 6.x (Cinemachine 3)**: dùng `CinemachineCamera`, `CinemachineFollow`, `CinemachineConfiner2D`… Không dùng `CinemachineVirtualCamera`, `CinemachineFreeLook` kiểu cũ. Scene đã có `CinemachineCamera` target = Player, ortho size 2.8, confiner dùng collider của `CameraBounding`.
- **URP 2D**: sprite muốn nhận 2D Light cần material `Sprite-Lit-Default` (hoặc Lit 2D). Có `Global Light 2D` trong scene.
- **Physics2D hiện tại**: `QueriesHitTriggers = true`, `QueriesStartInColliders = true` → `OverlapCircle`/`OverlapBox` có thể bắt cả trigger và collider của chính mình. Ground check/attack nên lọc `LayerMask` và cân nhắc dùng `ContactFilter2D`/`NonAlloc` nếu chạy thường xuyên. `OverlapCircleAll` cấp phát mảng mỗi lần gọi — ổn với prototype nhưng nên ghi chú khi tối ưu.
- **Tilemap** (chưa dựng trong scene): khi dựng nền cần `Grid` + `Tilemap` (Ground) + `TilemapRenderer` + `TilemapCollider2D` + `CompositeCollider2D` (Rigidbody2D Static trên tilemap cha), Tile assets sinh từ texture `Mossy - TileSet.png` + Tile Palette; ground layer = 6.
- **Event System cho UI**: cần `EventSystem` + `InputSystemUIInputModule` (không dùng `StandaloneInputModule`).
- **Domain reload tắt**: static event/static cache/static singleton phải được reset trong `Awake` hoặc `[RuntimeInitializeOnLoadMethod]`; luôn unsubscribe event trong `OnDisable`/`OnDestroy`.

---

## 6. Phát triển 2D platformer trong repo này

Đọc `references/platformer-blueprint.md` trước khi bắt tay vào tính năng mới. Thứ tự ưu tiên gợi ý:

1. **Movement feel**: coyote time, jump buffer, variable jump height (giữ nhảy lâu/nhảy thấp), gravity fall multiplier, animation Jump/Fall/Land, sửa xung đột phím W đang vừa Move vừa Jump.
2. **Combat & health**: player health/invulnerability/knockback, hit feedback, enemy FSM (Idle/Patrol/Chase/Attack/Hurt/Dead), chỉnh lại `IDamageable`/`EnemyHealth` cho gọn.
3. **Level & camera**: Tilemap nền, one-way platform, parallax, camera confiner, level boundaries/kill zone.
4. **Game flow**: GameManager, checkpoint/respawn, chuyển scene, pause, Game Over/Victory.
5. **UI, audio, save, polish**: HUD (máu, xu, thời gian), menu, SFX, save bằng JSON/PlayerPrefs.

Nguyên tắc thiết kế:

- Hệ thống nhỏ, tách trách nhiệm: `PlayerController` (di chuyển/nhảy), `PlayerCombat` (đánh), `PlayerAnimation` (anim), `PlayerHealth` (máu), `EnemyController` (AI), `EnemyHealth` (máu), các `IInteractable`/`ICollectible` nhỏ qua interface nếu cần.
- Giao tiếp giữa hệ thống ưu tiên **serialized reference + event C#** hơn là `Find`/singleton toàn cục. Nếu cần singleton (GameManager, AudioManager) thì chỉ 1 và reset đúng với domain reload tắt.
- Mọi thông số gameplay (speed, jump, damage, cooldown, layer mask, range) để `[SerializeField] private` để chỉnh trong Inspector, không magic number trong code.
- Giữ prototype chạy được sau từng bước; tránh viết 10 hệ thống cùng lúc khi chưa test.

---

## 7. Checklist trước khi kết thúc task

- [ ] Code đúng C# (using đầy đủ, kiểu dữ liệu, dấu chấm phẩy), đúng API Unity 6 / package hiện có.
- [ ] Không còn tham chiếu `UnityEngine.Input` cũ, `rb.velocity`, `FindObjectOfType`.
- [ ] Mọi event subscribe có unsubscribe tương ứng; không rò rỉ static/domain reload.
- [ ] Có null-check/guard cho reference serialize mới; layer mask/tag dùng đúng tên hiện có.
- [ ] Script mới có `.meta` hợp lệ với GUID mới; không đổi/xoá `.meta` cũ; không phá GUID trong scene/prefab/controller.
- [ ] Không đổi tên field serialize/parameter Animator/tag/layer/action đang được tham chiếu mà không cập nhật đồng bộ (hoặc không có lý do).
- [ ] Debug log rác đã dọn; comment/code sạch, đúng style.
- [ ] Đã liệt kê rõ các bước gán Inspector / setup scene / animator / input mà agent không tự làm được.
- [ ] `git status`/`git diff` chỉ chứa thay đổi thuộc phạm vi task.

---

## 8. Format báo cáo trả lời user

Trả lời bằng tiếng Việt, ngắn gọn, theo cấu trúc:

1. **Đã làm gì** — tóm tắt hành vi/tính năng, kèm đường dẫn file đã tạo/sửa.
2. **Cần setup trong Unity Editor** (nếu có) — các bước cụ thể: gán field nào vào object nào, thêm component gì, sửa Animator/Input/Tilemap/Prefab ra sao.
3. **Cách kiểm tra** — mô tả thao tác Play và kết quả mong đợi.
4. **Lưu ý / việc tiếp theo** — rủi ro, giới hạn chưa test được (vì không có Unity trong môi trường agent), đề xuất bước sau.

Không khẳng định "đã test/chạy thành công" khi chưa thực sự chạy được Unity; thay vào đó ghi rõ đã kiểm tra tĩnh những gì.
