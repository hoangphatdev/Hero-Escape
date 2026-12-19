# Roadmap — Hero Escape

Cập nhật: 2026-12-19. Chi tiết lịch sử từng bước xem `PROGRESS.md`; danh sách tính năng gốc xem `docs/backlog.md`.

## Mục tiêu hiện tại

Dồn toàn bộ polish vào **Level 1** trước, sau đó mới làm Main Menu / màn 2 / đóng gói đồ án.

## Đã xong

- [x] Vertical slice MVP (M0–M7): movement, combat, Orc, pickups, checkpoint, cửa thoát, HUD, victory/restart.
- [x] Pause (M8), 3 kỹ năng + cây kỹ năng (M9).
- [x] Polish màn 1 (M10): 3 Orc, one-way platform, khu bí mật, tutorial hint, feedback checkpoint/cửa.
- [x] Slime nhảy (M11), nâng cấp kỹ năng bằng xu (M12).
- [x] Game feel/juice (M13): hit stop, shake, particle, damage number, slash, dash trail, landing dust.
- [x] Audio procedural (M14): 13 SFX + nhạc loop, pause/resume theo state.
- [x] Art/parallax (M15): terrain shading, 3 lớp parallax, decor, đuốc flicker, camera dusk.
- [x] Animation procedural (M16): squash/stretch/bob/attack punch trên child `Visual`.
- [x] 2D lighting thật (M17): `Sprite-Lit-Default` cho tilemap/decor, 4 point light ở đuốc, flicker cường độ.
- [x] Skill HUD kiểu LoL (M18): 3 ô kỹ năng, icon, viền, cooldown radial, phím J/K/L, cấp Lv/MAX.
- [x] Moving platform (M19): `MovingPlatform` ping-pong ở hố 1/hố 2, mang Player cả trục ngang/dọc.
- [x] Thanh máu trên đầu enemy (M20): `EnemyHealthBar` cho toàn bộ Orc/Slime.

## Đang làm / tiếp theo

- [ ] **Orc ném đá** (mechanic mới cho Level 1).
- [ ] Victory screen / HUD polish còn lại trong Level 1.
- [ ] Playtest/tune Level 1.

## P0 — Bắt buộc trước khi nộp

- [ ] Main Menu (Play / Settings / Quit) + scene flow Menu → Level01 → Victory → Menu/Replay.
- [ ] Bug bash toàn game (chết/pause/victory/spam input).
- [ ] Build PC chạy được.
- [ ] README + video demo + slide/báo cáo.
- [ ] Playtest 3–5 người ngoài, ghi bug/metrics.
- [ ] Git tag/release + nén bài nộp.

## P1 — Nên có để điểm cao

- [ ] Fade transition giữa scene.
- [ ] Pause menu có nút (Resume / Restart / Settings / Menu).
- [ ] Settings âm lượng + fullscreen (PlayerPrefs).
- [ ] Victory screen (stats, Replay, Menu).
- [ ] Audio Mixer + thanh âm lượng.
- [ ] Dọn code/log rác, cập nhật docs.

## P2 — Polish nếu còn thời gian

- [x] Moving platform (M19).
- [ ] Orc ném đá / quái tầm xa.
- [ ] HUD trực quan (icon trái tim/kỹ năng, font pixel).
- [ ] High score / save bằng PlayerPrefs.
- [ ] Thêm particle: quái chết, mở cửa, checkpoint.
- [ ] Camera look-ahead / room-based camera.
- [ ] Object pool cho effect.

## P3 / Stretch

- [ ] Màn 2 + boss đơn giản.
- [ ] Gamepad support, rebind phím.
- [ ] Mobile touch controls.
- [ ] Tileset pixel art thay placeholder.

## Không làm trong đợt này

- Đổi vũ khí, RPG/nâng cấp chỉ số phức tạp.
- Cốt truyện dài, hội thoại, cắt cảnh.
- Multiplayer, leaderboard online, analytics.
- Build đa nền tảng.
