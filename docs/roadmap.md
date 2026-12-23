# Roadmap — Hero Escape

Cập nhật: 2026-12-23 (M27 refactor kỹ năng Player). Lịch sử từng bước: `PROGRESS.md`. Danh sách feature gốc: `docs/backlog.md`. Quyết định lớn: `docs/decisions.md`. Kiến trúc hiện tại: `docs/architecture.md`.

Tài liệu có 2 lớp:

- **Roadmap "game chuyên nghiệp"** (mục 1–9): toàn bộ tính năng, hệ thống, thành phần để game đạt chất lượng cảm giác như Hollow Knight / Shovel Knight.
- **Roadmap đồ án** (mục 10): các việc cần xong để nộp bài đúng hạn.

> Liên kết chéo: map F-ID ↔ roadmap ID ở đầu `docs/backlog.md` (F-ID = phạm vi đã commit cho đồ án, roadmap ID = hạng mục master plan; một mục có thể ứng nhiều ID và ngược lại).

## 1. Mục tiêu hiện tại

Dồn toàn bộ polish vào **Level 1** trước, sau đó mới làm Main Menu / màn 2 / đóng gói đồ án.

## 2. Định vị "professional" & tham chiếu

Hero Escape hiện là 2D action platformer tuyến tính. Hai tham chiếu chính:

- **Hollow Knight** (metroidvania): điều khiển chính xác, đánh 4 hướng + pogo, dash / wall jump / double jump mở khóa dần, thế giới liên thông, bench save, bản đồ khám phá, charm, boss nhiều phase, không khí / ánh sáng / âm nhạc.
- **Shovel Knight** (stage-based): màn chơi chặt, pogo "shovel drop", relic tốn mana, checkpoint trả tiền, shop nâng cấp, boss hiệp sĩ, chiptune, chuyển cảnh sạch sẽ.

Mục tiêu không phải clone mà học **nguyên lý thiết kế**: điều khiển "đã tay", combat có chiều sâu, level dạy người chơi, tiến trình mở khóa rõ ràng, trình bày sạch và vòng lặp chơi–chết–tiến bộ hấp dẫn.

### Phạm vi mục tiêu của bản "professional" `[ASSUMPTION]`

| Hạng mục | Mục tiêu |
|---|---|
| Khu vực | 3 biome (hang động, hầm mộ, lâu đài) |
| Phòng | 12–20 room |
| Loại quái | 8–10 |
| Boss | 3 (2 mini-boss + 1 final) |
| Ability / relic | 6–8 |
| Thời lượng | 2–4 giờ |
| Save slot | 3 |

Số liệu này để định hướng, có thể chỉnh sau playtest.

## 3. Trạng thái hiện tại (R0 — Vertical slice đã xong)

- [x] MVP M0–M7: movement, combat, Orc, pickups, checkpoint, cửa thoát, HUD, Victory/Restart.
- [x] Pause (M8), 3 kỹ năng + cây kỹ năng (M9).
- [x] Polish màn 1 (M10): 3 Orc, one-way platform, khu bí mật, tutorial hint, feedback checkpoint/cửa.
- [x] Slime nhảy (M11), nâng cấp kỹ năng bằng xu (M12, nối lại M29 cho 6 kỹ năng data-driven).
- [x] Game feel/juice (M13): hit stop, shake, particle, damage number, slash, dash trail, landing dust.
- [x] Audio procedural (M14): 13 SFX + nhạc loop, pause/resume theo state.
- [x] Art/parallax (M15): terrain shading, 3 lớp parallax, decor, đuốc flicker, camera dusk.
- [x] Animation procedural (M16): squash/stretch/bob/attack punch trên child `Visual`.
- [x] 2D lighting thật (M17): `Sprite-Lit-Default`, 4 point light ở đuốc.
- [x] Skill HUD kiểu LoL (M18): 3 ô kỹ năng, cooldown radial, phím J/K/L, cấp Lv/MAX → nâng thành 6 ô ở M27.
- [x] Refactor kỹ năng Player (M27): 6 kỹ năng data-driven (`SkillDataSO` + prefab + behavior), phím J/K/L/U/I/O, HUD 6 ô; nâng cấp bằng xu nối lại ở M29.
- [x] Moving platform (M19), thanh máu trên đầu enemy (M20).
- [x] Orc ném đá (M22), Victory screen (M23).
- [x] HUD polish + bot playtest Level 1 (M24), Main Menu + fade + settings + pause menu nút (M25).

### Đang làm / tiếp theo

- [ ] Playtest với người thật + tune Level 1 → `QA-03`.
- [x] Bug bash toàn game (M26) — báo cáo `docs/bugbash-report.md`.
- [ ] Build PC, README/video/slide → `QA-05`, `QA-06`.

## 4. Các mốc lớn R0–R5

| Mốc | Tên | Mục tiêu | Definition of Done |
|---|---|---|---|
| R0 | Vertical slice | 1 màn chơi trọn vòng | **Xong** (M0–M25) |
| R1 | Feel & Combat depth | Điều khiển và combat đủ chiều sâu để "giống game thật" | Pogo, đánh 4 hướng, wall jump, cancel đòn; enemy framework + 2 loại quái mới (tầm xa, bay); boss framework + boss 1; soul/mana + heal; projectile pooling; post-processing; pixel-perfect camera; gamepad |
| R2 | World & Progression | Cấu trúc metroidvania đầu tiên | 3 khu liên thông, bench/save 3 slot, world map, shop, charm/relic, fast travel, ability gate, NPC/dialogue cơ bản |
| R3 | Content complete | Đủ nội dung chính | 3 biome, 8–10 loại quái, 3 boss, final boss, intro/ending, nhạc mỗi khu, collectible đủ |
| R4 | Presentation & UX | Chuẩn trình bày "professional" | HUD/menu/settings/accessibility/localization hoàn thiện; art pass; VFX/lighting pass; 60 FPS ổn định; save ổn định |
| R5 | Ship | Phát hành | QA pass, balance, build, docs, trailer, release tag |

R1–R5 là tầm nhìn đầy đủ. Với deadline đồ án, mục 10 là nguồn ưu tiên thực tế.

## 5. Top 10 ưu tiên tạo khác biệt lớn nhất

Nếu chỉ chọn 10 thứ để game "lên trình" giống HK/SK:

1. **Pogo + đánh 4 hướng** (`PM-02`, `PM-03`) — dấu hiệu nhận diện thể loại.
2. **Wall slide / wall jump** (`PM-04`) — mở traversal dọc.
3. **Boss framework + boss đầu tiên** (`EB-10`, `EB-11`) — khoảnh khắc "đỉnh" của màn.
4. **Quái tầm xa + quái bay** (`EB-02`, `EB-03`) — đa dạng nhịp combat.
5. **Room system + bench/save** (`WP-01`, `WP-06`, `SV-01`) — nền của thế giới metroidvania.
6. **Soul/Mana + heal chủ động** (`CB-02`, `CB-03`) — combat có chủ đích thay vì spam.
7. **Animator + sprite thật cho Player/enemy** (`AR-02`, `AR-03`) — thay procedural.
8. **Post-processing + lighting theo room** (`AR-07`, `AR-08`) — không khí.
9. **AudioMixer + nhạc theo khu vực** (`AU-01`, `AU-02`) — cảm xúc.
10. **Gamepad + settings + accessibility** (`IN-01`, `IN-02`, `UX-04`, `UX-17`) — độ "hoàn thiện".

## 6. Chi tiết tính năng theo hệ thống

> **Ưu tiên**: `P0` bắt buộc để nộp đồ án · `P1` nâng cấp lớn tạo cảm giác "game chuyên nghiệp" · `P2` mở rộng/polish · `P3` stretch hoặc chỉ cho bản full game.
> **Trạng thái**: `Xong` · `Một phần` · `Đang làm` · `Chưa`.
> **Tham chiếu**: HK = Hollow Knight · SK = Shovel Knight · Chung = nguyên lý chung của thể loại.

### 6.1 Player & Movement

| ID | Thành phần / tính năng | Tham chiếu | Ưu tiên | Trạng thái | Ghi chú |
|---|---|---|---|---|---|
| PM-01 | Player state machine tường minh (Idle/Run/Jump/Fall/Attack/Dash/Hurt/Dead) | Chung | P1 | Chưa | Hiện tách trong `PlayerController`/`PlayerSkillController`/`PlayerHealth`; FSM giúp khóa input đúng lúc |
| PM-02 | Pogo: đánh xuống trúng enemy/gai → nảy lên | HK, SK | P1 | Chưa | "Chữ ký" của cả 2 game; mở ra level design nhảy trên đầu quái/gai |
| PM-03 | Đánh 4 hướng (ngang/trên/xuống) | HK | P1 | Chưa | Cần cho pogo; hitbox chọn theo hướng |
| PM-04 | Wall slide + wall jump | HK | P1 | Chưa | Traversal dọc, mở khóa khu vực |
| PM-05 | Double jump (mở khóa theo tiến trình) | HK | P2 | Chưa | Ability gate |
| PM-06 | Air dash | HK | P2 | Một phần | Dash hiện tại đã ngắt gravity khi lướt; cần xác nhận cảm giác trên không + giới hạn 1 lần |
| PM-07 | Attack cancel / dash cancel sau đòn | Chung | P1 | Chưa | Combat nhanh và mượt hơn nhiều |
| PM-08 | Charge attack (giữ J) | HK/SK | P2 | Chưa | |
| PM-09 | Tune acceleration, turn-around, air control | Chung | P1 | Chưa | Cảm giác "HK" nằm ở đây |
| PM-10 | Buffer attack/dash (ngoài jump buffer) | Chung | P1 | Chưa | Bấm sớm vẫn ra đòn |
| PM-11 | Acid/nước: damage theo thời gian + hồi sinh | HK | P3 | Chưa | Bỏ nếu không có khu nước |
| PM-12 | Input action mới: Focus/Heal, Spell, Interact, Map/Inventory | Chung | P1 | Chưa | Kèm khi thêm heal/menu |

### 6.2 Combat & Resource

| ID | Thành phần / tính năng | Tham chiếu | Ưu tiên | Trạng thái | Ghi chú |
|---|---|---|---|---|---|
| CB-01 | Tách hitbox/hurtbox + layer matrix | Chung | P1 | Một phần | Hiện dùng `IDamageable` + `OverlapBox` layer Enemy |
| CB-02 | Resource Soul/Mana: tích khi đánh trúng, tiêu để hồi máu/cast | HK, SK | P1 | Chưa | Tạo vòng lặp combat có chủ đích |
| CB-03 | Focus heal (giữ phím, đứng yên, tốn resource) | HK | P2 | Chưa | Bổ sung cho `HealthPickup` |
| CB-04 | Relic/Spell mở rộng + chọn trang bị | SK | P2 | Một phần | 6 skill data-driven (M27) đã có nền `SkillDataSO`; chưa có chọn/trang bị |
| CB-05 | Projectile system + object pool | Chung | P1 | Một phần | M22 có `RockProjectile` đơn giản; chưa pool, chưa dùng cho quái bay/spell |
| CB-06 | Combo counter + timer + thưởng điểm | Chung | P2 | Chưa | |
| CB-07 | Damage type + phản ứng riêng từng quái | Chung | P2 | Một phần | `EnemyHealth` đã flash + knockback |
| CB-08 | Recoil nhẹ khi đánh trúng | HK | P2 | Chưa | Tăng cảm giác va chạm |
| CB-09 | Feedback theo loại đòn (hit spark màu, freeze frame, slow-mo kill) | Chung | P1 | Một phần | M13 đã có hit stop/shake/particle/damage number |
| CB-10 | Gắn nâng cấp skill vào shop/bench thay vì panel Tab | SK | P2 | Một phần | M12 dùng panel Tab; M29 nối lại nâng cấp Lv.1–3 cho 6 kỹ năng; chưa có shop/bench |

### 6.3 Enemy & Boss

| ID | Thành phần / tính năng | Tham chiếu | Ưu tiên | Trạng thái | Ghi chú |
|---|---|---|---|---|---|
| EB-01 | Enemy framework chung (FSM base + perception + config SO) | Chung | P1 | Chưa | Orc và Slime đang là 2 script riêng |
| EB-02 | Orc ném đá / quái tầm xa | SK | P1 | Xong | M22: `OrcThrower` windup + `RockProjectile` parabol; cooldown 2.5s |
| EB-03 | Quái bay lượn / bổ nhào | HK | P1 | Chưa | Đa dạng không gian dọc |
| EB-04 | Quái lao thẳng | SK | P1 | Chưa | Dạy né + phản đòn |
| EB-05 | Quái có giáp/khiên | HK | P2 | Chưa | Buộc đánh từ sau/trên |
| EB-06 | Quái nổ (bom) | SK | P2 | Chưa | |
| EB-07 | Enemy variant/elite | Chung | P2 | Chưa | Tái sử dụng prefab, đổi config |
| EB-08 | Drop table + hiệu ứng/sfx chết | Chung | P1 | Một phần | Đã có thanh máu, chưa có loot |
| EB-09 | Quy tắc respawn theo room/bench | HK | P1 | Chưa | Phải thống nhất với save |
| EB-10 | Boss framework (phase, pattern, telegraph, arena lock, health bar, intro/outro) | Chung | P1 | Chưa | Nền tảng cho mọi boss |
| EB-11 | Boss 1 — mini-boss | Chung | P1 | Chưa | Ví dụ Orc Warlord |
| EB-12 | Final boss nhiều phase | Chung | P2 | Chưa | |
| EB-13 | Boss room + boss door + camera zoom | Chung | P1 | Chưa | |
| EB-14 | Bestiary | HK | P3 | Chưa | Nice-to-have |

### 6.4 World, Level & Progression

| ID | Thành phần / tính năng | Tham chiếu | Ưu tiên | Trạng thái | Ghi chú |
|---|---|---|---|---|---|
| WP-01 | Room system: nhiều room, confiner theo room, pan chuyển room | HK | P1 | Chưa | Hiện 1 confiner cho cả level |
| WP-02 | Level 2 (hang/cave) + Level 3 (lâu đài) | Chung | P2 | Chưa | |
| WP-03 | Shortcut mở 1 chiều, cửa liên thông | HK | P2 | Chưa | |
| WP-04 | World map / stage select | SK | P1 | Chưa | Cần khi có nhiều level |
| WP-05 | Map fog-of-war + marker | HK | P2 | Chưa | |
| WP-06 | Bench/save point (hồi máu, save, respawn, mở menu) | HK | P1 | Chưa | Nâng cấp từ `Checkpoint` |
| WP-07 | Fast travel | HK/SK | P2 | Chưa | |
| WP-08 | Tường vỡ / phòng bí mật / đếm secret | Chung | P1 | Một phần | Đã có khu bí mật, chưa có tường vỡ |
| WP-09 | Khóa nhiều loại + cửa boss | Chung | P1 | Một phần | Đã có key + `ExitDoor` |
| WP-10 | Ability gate (dash → double jump → wall cling) | HK | P2 | Chưa | Cốt lõi metroidvania |
| WP-11 | Bẫy đa dạng (cưa, chày, acid, gai di động) | Chung | P1 | Một phần | Mới có gai + kill zone |
| WP-12 | Prop tương tác (cần gạt, nút, cửa, elevator) | Chung | P1 | Chưa | |
| WP-13 | Shop + kinh tế + mua nâng cấp | SK | P1 | Một phần | Xu tiêu được vào nâng cấp kỹ năng trong panel Tab (M29); chưa có shop/bench riêng |
| WP-14 | Mất tiền khi chết + nhặt lại (Shade) | HK | P2 | Chưa | Tạo stakes |
| WP-15 | Charm/Relic slot + UI trang bị | HK/SK | P2 | Chưa | |
| WP-16 | Collectible (mask shard, soul vessel, charm, map fragment, music sheet) | HK | P2 | Chưa | |
| WP-17 | NPC + dialogue + quest đơn giản | HK/SK | P2 | Chưa | |
| WP-18 | Story: intro, lore, ending, credits | Chung | P2 | Chưa | |
| WP-19 | Theme theo biome cho background/decor | Chung | P1 | Một phần | 3 lớp parallax hiện tại dùng chung |
| WP-20 | Challenge/horde room | SK | P3 | Chưa | |

### 6.5 Save & Data

| ID | Thành phần / tính năng | Tham chiếu | Ưu tiên | Trạng thái | Ghi chú |
|---|---|---|---|---|---|
| SV-01 | Save đa slot (JSON + `persistentDataPath`) | Chung | P1 | Chưa | 3 slot `[ASSUMPTION]` |
| SV-02 | Persistent ID cho pickup/boss/door/NPC | Chung | P1 | Chưa | Không save được "object nào đã chết" nếu thiếu ID |
| SV-03 | Save tại bench + autosave | Chung | P1 | Chưa | |
| SV-04 | Lưu tiến trình (ability, relic, max HP, currency, vị trí, map) | Chung | P1 | Chưa | |
| SV-05 | Save settings + version migration | Chung | P1 | Một phần | M25 lưu âm lượng SFX/nhạc + fullscreen bằng PlayerPrefs; chưa migration |
| SV-06 | ScriptableObject data-driven (Item/Enemy/Dialogue/Level) | Chung | P1 | Một phần | M27 đã dùng `SkillDataSO` cho kỹ năng Player; các loại dữ liệu khác chưa |
| SV-07 | Stats (số lần chết, thời gian, % hoàn thành) | Chung | P2 | Một phần | `GameManager` đếm số lần chết + thời gian cho Victory; chưa lưu |
| SV-08 | Backup + xử lý file hỏng | Chung | P2 | Chưa | |

### 6.6 UI/UX

| ID | Thành phần / tính năng | Tham chiếu | Ưu tiên | Trạng thái | Ghi chú |
|---|---|---|---|---|---|
| UX-01 | Main Menu + nền động | Chung | P0 | Một phần | M25 có Main Menu (Chơi/Cài đặt/Thoát) dựng runtime; nền động chưa |
| UX-02 | Save file select | Chung | P1 | Chưa | |
| UX-03 | Pause menu dạng tab (Map/Charms/Skills/Options) + gamepad nav | HK | P1 | Một phần | M25 có 4 nút Tiếp tục/Chơi lại/Cài đặt/Về Menu + phím; chưa có tab/gamepad |
| UX-04 | Settings: Audio, Video, Controls, Accessibility, Language | Chung | P1 | Một phần | M25 có âm lượng SFX/nhạc + fullscreen lưu PlayerPrefs; chưa controls/accessibility/language |
| UX-05 | HUD cuối: masks, soul orb, currency, relic, boss bar | HK/SK | P1 | Một phần | M24 thêm tim máu ♥/♡, màu HP/xu/key, pulse HP thấp; M27 có skill bar 6 ô; vẫn chưa có icon art/soul orb |
| UX-06 | Dialogue box typewriter + portrait + lựa chọn | Chung | P1 | Chưa | |
| UX-07 | Shop UI | SK | P1 | Chưa | |
| UX-08 | Inventory/Charm UI | HK | P2 | Chưa | |
| UX-09 | Map UI | HK | P2 | Chưa | |
| UX-10 | Victory/Defeat/Results screen | Chung | P0 | Một phần | M23 có Victory panel (stats + replay); chưa có Defeat/Results |
| UX-11 | Fade transition + loading screen | Chung | P0 | Một phần | M25 có `SceneFader` fade đen khi chuyển scene; chưa có loading screen |
| UX-12 | EventSystem + `InputSystemUIInputModule` | Chung | P1 | Một phần | M25 tạo runtime khi mở pause menu (AssignDefaultActions); menu chính vẫn điều khiển bằng bàn phím |
| UX-13 | Tutorial/hint mở rộng | Chung | P1 | Một phần | 5 zone hiện tại |
| UX-14 | Combo display | Chung | P2 | Chưa | |
| UX-15 | Font pixel + icon set | Chung | P2 | Chưa | |
| UX-16 | Localization VI/EN | Chung | P2 | Chưa | |
| UX-17 | Accessibility (tắt shake, giảm flash, hold jump, subtitle, colorblind, remap) | Chung | P1 | Chưa | |
| UX-18 | Toggle HUD/damage number | Chung | P3 | Chưa | |

### 6.7 Audio

| ID | Thành phần / tính năng | Tham chiếu | Ưu tiên | Trạng thái | Ghi chú |
|---|---|---|---|---|---|
| AU-01 | AudioMixer + slider âm lượng | Chung | P1 | Chưa | |
| AU-02 | Nhạc theo biome + menu + boss | Chung | P1 | Một phần | Hiện 1 track loop procedural |
| AU-03 | Music transition/adaptive | HK | P3 | Chưa | |
| AU-04 | Ambience loop | Chung | P2 | Chưa | |
| AU-05 | SFX mở rộng (bước chân, enemy, UI) | Chung | P1 | Một phần | 13 SFX hiện có |
| AU-06 | Ducking + xử lý pause | Chung | P2 | Một phần | |
| AU-07 | Audio asset thật thay procedural | Chung | P2 | Chưa | |
| AU-08 | Reverb zone theo khu vực | Chung | P3 | Chưa | |

### 6.8 Art, Animation, VFX, Lighting

| ID | Thành phần / tính năng | Tham chiếu | Ưu tiên | Trạng thái | Ghi chú |
|---|---|---|---|---|---|
| AR-01 | Pixel art tileset thật cho từng biome + Rule Tile | Chung | P2 | Chưa | |
| AR-02 | Sprite sheet + Animator cho Player | Chung | P1 | Một phần | Hiện procedural `ActorAnimation` |
| AR-03 | Animator cho từng enemy | Chung | P1 | Một phần | |
| AR-04 | Art nhân vật/boss | Chung | P2 | Chưa | |
| AR-05 | Sprite Atlas + PPU chuẩn | Chung | P1 | Chưa | |
| AR-06 | VFX mở rộng + pool | Chung | P1 | Một phần | M13 có particle cơ bản |
| AR-07 | Lighting đầy đủ theo room + bloom | Chung | P2 | Một phần | 4 point light hiện tại |
| AR-08 | Post-processing (bloom, vignette, grading) | Chung | P1 | Chưa | Tăng "chất AAA indie" rõ rệt |
| AR-09 | Foreground occlusion layer | Chung | P2 | Chưa | |
| AR-10 | Parallax theo biome | Chung | P1 | Một phần | 3 lớp hiện tại |
| AR-11 | UI art/logo/icon/font | Chung | P2 | Chưa | |
| AR-12 | Portrait NPC/boss intro | Chung | P2 | Chưa | |
| AR-13 | Pixel Perfect Camera | Chung | P1 | Chưa | Tránh jitter khi art pixel thật |

### 6.9 Camera

| ID | Thành phần / tính năng | Tham chiếu | Ưu tiên | Trạng thái | Ghi chú |
|---|---|---|---|---|---|
| CM-01 | Confiner theo room | HK | P1 | Chưa | |
| CM-02 | Look-ahead + dead zone | Chung | P1 | Chưa | Hiện tắt dead zone/lookahead |
| CM-03 | Boss zoom/slow-mo | Chung | P2 | Chưa | |
| CM-04 | Pan khi chuyển room | HK | P1 | Chưa | |
| CM-05 | Shake toggle accessibility | Chung | P1 | Chưa | |
| CM-06 | Pixel-perfect + chống jitter | Chung | P1 | Chưa | |

### 6.10 Input

| ID | Thành phần / tính năng | Tham chiếu | Ưu tiên | Trạng thái | Ghi chú |
|---|---|---|---|---|---|
| IN-01 | Gamepad bindings + scheme switch | Chung | P1 | Chưa | |
| IN-02 | Rebind phím + lưu | Chung | P1 | Chưa | |
| IN-03 | UI navigation | Chung | P1 | Chưa | |
| IN-04 | Deadzone/sensitivity | Chung | P3 | Chưa | |
| IN-05 | Mobile touch | Chung | P3 | Chưa | Ngoài scope đồ án |

### 6.11 Technical Foundation

| ID | Thành phần / tính năng | Tham chiếu | Ưu tiên | Trạng thái | Ghi chú |
|---|---|---|---|---|---|
| TC-01 | Namespace + assembly definition | Chung | P1 | Chưa | Hiện toàn bộ vào `Assembly-CSharp` |
| TC-02 | Persistent managers + additive scene architecture | Chung | P1 | Chưa | Game/Save/Audio/SceneLoader sống xuyên scene |
| TC-03 | Object pool (projectile, VFX, damage number) | Chung | P1 | Chưa | |
| TC-04 | Async scene loading + fade | Chung | P1 | Chưa | |
| TC-05 | Event bus/game events | Chung | P2 | Chưa | Giảm phụ thuộc singleton |
| TC-06 | Automated tests EditMode/PlayMode | Chung | P1 | Chưa | Hiện chỉ có smoke test tạm rồi xoá |
| TC-07 | Debug tools (god mode, teleport, spawn, cheat console) | Chung | P1 | Chưa | Test nhanh hơn nhiều |
| TC-08 | Performance pass (profiler, GC, 60 FPS) | Chung | P1 | Chưa | |
| TC-09 | Build pipeline + versioning | Chung | P0 | Chưa | |
| TC-10 | Repo hygiene (.gitignore, LFS, README, CHANGELOG) | Chung | P0 | Một phần | Đã là git repo |
| TC-11 | Logging wrapper, bỏ `Debug.Log` rác | Chung | P1 | Chưa | |
| TC-12 | Refactor/review pass | Chung | P2 | Chưa | |

### 6.12 QA, Build & Release

| ID | Thành phần / tính năng | Tham chiếu | Ưu tiên | Trạng thái | Ghi chú |
|---|---|---|---|---|---|
| QA-01 | Test plan + regression checklist | Chung | P0 | Chưa | |
| QA-02 | Bug tracker | Chung | P0 | Chưa | Có thể dùng GitHub Issues |
| QA-03 | Playtest 3–5 người + metrics | Chung | P0 | Chưa | Đo thời gian, số lần chết, chỗ kẹt |
| QA-04 | Balance pass | Chung | P1 | Chưa | |
| QA-05 | Build PC + (optional) itch.io | Chung | P0 | Chưa | |
| QA-06 | README + video demo + slide | Chung | P0 | Chưa | |
| QA-07 | Credits + license | Chung | P0 | Chưa | |
| QA-08 | Trailer/screenshot | Chung | P2 | Chưa | |
| QA-09 | Achievements/Steam | Chung | P3 | Chưa | |
| QA-10 | Git tag/release + nén bài nộp | Chung | P0 | Chưa | |
| QA-11 | Postmortem | Chung | P2 | Chưa | |

## 7. Thứ tự triển khai đề xuất

1. **Nền tảng kỹ thuật**: SO config (`SV-06`), namespace/asmdef (`TC-01`), save framework (`SV-01/02`), pooling (`TC-03`), debug tools (`TC-07`).
2. **Movement depth**: pogo (`PM-02`), đánh 4 hướng (`PM-03`), wall jump (`PM-04`), cancel (`PM-07`), tune (`PM-09/10`).
3. **Combat depth**: soul/mana (`CB-02`), projectile (`CB-05`), enemy framework (`EB-01`), quái tầm xa + bay (`EB-02/03`).
4. **Boss**: framework (`EB-10`), boss room (`EB-13`), boss 1 (`EB-11`).
5. **World**: room system (`WP-01`), bench/save (`WP-06`), save slot (`SV-01`), world map (`WP-04`), shop (`WP-13`), charm/relic (`WP-15`), NPC/dialogue (`WP-17`).
6. **Content**: Level 2–3 (`WP-02`), boss 2 + final (`EB-12`), story (`WP-18`), collectible (`WP-16`).
7. **Presentation**: Animator/sprite (`AR-02/03`), VFX (`AR-06`), lighting + post (`AR-07/08`), audio (`AU-01/02`), camera (`CM-01/02`).
8. **UX**: main menu (`UX-01`), pause tabs (`UX-03`), settings (`UX-04`), accessibility (`UX-17`), localization (`UX-16`).
9. **QA & ship**: `QA-01` → `QA-10`.

Lý do: làm nền dữ liệu/save sớm để không phải refactor khi đã có nhiều nội dung; làm movement/combat trước nội dung vì nội dung phụ thuộc cảm giác điều khiển.

## 8. Rủi ro lớn khi mở rộng

| Rủi ro | Ảnh hưởng | Giảm thiểu |
|---|---|---|
| Scope creep — danh sách này vượt xa đồ án | Không kịp nộp | Cắt theo mốc; mục 10 là nguồn ưu tiên cho đồ án; P1 chỉ làm khi còn thời gian |
| Art thật (tileset, sprite sheet) cần asset ngoài | Block `AR-01/02/03` | Dùng asset free license rõ hoặc vẽ dần; giữ placeholder procedural tới khi có |
| Save system + persistent ID dễ bug | Mất tiến trình người chơi | Làm sớm, test kỹ, version save |
| Boss AI phình to | Chậm tiến độ | Framework đơn giản trước, 1 boss dùng hết pattern cần |
| Metroidvania hóa ảnh hưởng Level 1 | Phải làm lại level | Giữ Level 1 làm tutorial, chuyển dần sang room |
| Thiếu người vẽ animation | Không có `AR-02/03` | Ưu tiên VFX + procedural hiện tại; Animator sau |
| Refactor SO chạm nhiều script | Regression | Làm từng hệ thống, có test `TC-06` |

## 9. Quy ước cập nhật tài liệu

- Khi một mục đổi trạng thái: sửa đúng dòng trong bảng (không thêm bảng mới trùng).
- Khi hoàn thành mốc lớn: cập nhật `PROGRESS.md` (tối đa 50 dòng) + mục 4 của file này.
- ID (`PM-xx`, `CB-xx`…) là cố định để tham chiếu trong commit/issue/PROGRESS.

## 10. Ưu tiên cho đồ án (deadline)

### Đang làm / tiếp theo

- [ ] Playtest/tune Level 1 → `QA-03`.
- [ ] HUD polish còn lại (icon trái tim/font pixel) → `UX-05`, `UX-15`.

### P0 — Bắt buộc trước khi nộp

- [x] Main Menu (Play / Settings / Quit) + scene flow Menu → Level01 → Victory → Menu/Replay (`UX-01`, `UX-12`) (M25).
- [x] Bug bash toàn game (chết/pause/victory/spam input) (M26).
- [ ] Build PC chạy được (`TC-09`, `QA-05`).
- [ ] README + video demo + slide/báo cáo (`QA-06`).
- [ ] Playtest 3–5 người ngoài, ghi bug/metrics (`QA-03`).
- [ ] Git tag/release + nén bài nộp (`QA-10`).

### P1 — Nên có để điểm cao

- [x] Fade transition giữa scene (`UX-11`) (M25).
- [x] Pause menu có nút (Resume / Restart / Settings / Menu) (`UX-03`) (M25).
- [x] Settings âm lượng + fullscreen (PlayerPrefs) (`UX-04`) (M25).
- [x] Victory screen (stats, Replay) (M23) (`UX-10`); nút Menu gắn khi có Main Menu.
- [ ] Audio Mixer + thanh âm lượng (`AU-01`).
- [ ] Dọn code/log rác, cập nhật docs (`TC-11`).

### P2 — Polish nếu còn thời gian

- [x] Moving platform (M19).
- [x] Orc ném đá / quái tầm xa (`EB-02`) (M22).
- [ ] HUD trực quan (icon trái tim/kỹ năng, font pixel) (`UX-05`, `UX-15`).
- [ ] High score / save bằng PlayerPrefs (`SV-05`, `SV-07`).
- [ ] Thêm particle: quái chết, mở cửa, checkpoint (`AR-06`).
- [ ] Camera look-ahead / room-based camera (`CM-01`, `CM-02`).
- [ ] Object pool cho effect (`TC-03`).

### P3 / Stretch

- [ ] Màn 2 + boss đơn giản (`WP-02`, `EB-11`).
- [ ] Gamepad support, rebind phím (`IN-01`, `IN-02`).
- [ ] Mobile touch controls (`IN-05`).
- [ ] Tileset pixel art thay placeholder (`AR-01`).

## 11. Không làm trong đợt này

- Đổi vũ khí, RPG/nâng cấp chỉ số phức tạp.
- Cốt truyện dài, hội thoại, cắt cảnh (bản professional có thể mở lại ở R3 qua `WP-18`).
- Multiplayer, leaderboard online, analytics.
- Build đa nền tảng.
- Mobile touch controls (giữ ở P3).
