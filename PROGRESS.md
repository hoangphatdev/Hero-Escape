# PROGRESS — Hero Escape

> Đọc file này đầu mỗi session. Cập nhật sau mỗi phase/bước lớn. Giữ tối đa 50 dòng.

## Trạng thái các phase

| Phase | Nội dung | Trạng thái | Ghi chú |
|---|---|---|---|
| M0 | Scaffold project (F01) | Xong | Thư mục, layer, input asset, sprite placeholder, scene Level01, build settings |
| M1 | Player movement & jump feel (F02) | Xong | `PlayerController`; đã test Play mode trong Unity 6000.6.12f1 |
| M2 | Level placeholder + bẫy + kill zone + camera (F03/F04) | Xong | Tilemap 315 tile, Hazard, KillZone, PlayerHealth, camera follow/confiner; smoke test Play mode pass |
| M3 | Player combat + health/respawn (F05/F06) | Xong | `PlayerCombat` + `AttackPoint`, `EnemyHealth`; F06 hoàn tất ở M5 |
| M4 | Enemy Orc FSM + 2 instance (F07) | Xong | `EnemyController` FSM, `Enemy.prefab`, 2 Orc trong `Level01`; smoke test Play mode pass |
| M5 | Pickups, checkpoint, exit door, GameManager (F08–F10) | Xong | `GameManager` + 5 interactable script + 3 prefab pickup; smoke test Play mode pass |
| M6 | HUD, Victory/Restart flow (F11) | Xong | `HUDController` + `HUD Canvas` (legacy Text); smoke test Play mode pass |
| M7 | Playtest, tune, sửa edge case (F12) | Xong | Full playthrough bot + 68 check edge case pass, 0 fail; không đổi số liệu gameplay |
| M8 | Pause game (Esc) + UI pause/resume (Should) | Xong | `GameManager` state `Paused` + `Pause Panel`; smoke test 27 pass / 0 fail |
| M9 | Bộ 3 kỹ năng combat + cây kỹ năng (F14, Should) | Xong | J đánh tay, K dash xuyên quái, L mưa kiếm; HUD cooldown + panel Tab; smoke test 26 pass / 0 fail |
| M10 | Polish màn 1 nhóm 2a (F15): nhịp độ, địa hình, tutorial, feedback | Xong | 3 Orc, one-way platform, khu bí mật, tutorial hint; 18 check + bot full màn 18.3s |
| M11 | Loại quái thứ 2: Slime nhảy (F16, nhóm 2b) | Xong | `SlimeController` + `Slime.prefab` + 2 instance; smoke test 11 pass / 0 fail |
| M12 | Nâng cấp kỹ năng bằng xu (F17, nhóm 2c) | Xong | Panel Tab + phím 1/2/3, Lv.3, giá 3/6 xu; smoke test 20 pass / 0 fail |
| M13 | Game feel/juice nhóm 1a (F18): hit stop, shake, particle, damage number | Xong | `CameraShake` + `CombatFeedback`; smoke test 16 pass / 0 fail |
| M14 | SFX + nhạc nền nhóm 1b (F19) | Xong | `AudioManager` tổng hợp 13 SFX + nhạc loop bằng code; smoke test 21 pass / 0 fail |
| M15 | Art/parallax/ánh sáng nhóm 1c (F20) | Xong | Terrain shading, 3 lớp parallax, decor + đuốc flicker; smoke test 14 pass / 0 fail |
| M16 | Animation procedural cho actor (F21) | Xong | `ActorAnimation` trên child `Visual` cho Player/Orc/Slime; smoke test 16 pass / 0 fail |
| M17 | 2D lighting thật cho Level 1 (F22) | Xong | `Sprite-Lit-Default` + 4 point light ở đuốc, flicker cường độ; smoke test 11 pass / 0 fail |
| M18 | Skill HUD kiểu LoL (F23) | Xong | 3 ô kỹ năng, cooldown radial, phím J/K/L, cấp Lv/MAX; smoke test 12 pass / 0 fail |
| M19 | Moving platform cho Level 1 (F24) | Xong | `MovingPlatform` mang Player cả 2 trục; 2 instance ở hố 1/hố 2; smoke test 18 pass / 0 fail |
| M20 | Thanh máu trên đầu enemy (F25) | Xong | `EnemyHealthBar` world-space cho toàn bộ Orc/Slime; smoke test gộp 83 pass / 0 fail |
| M21 | Sprite samurai cho Player (Idle/Run/Attack/Hurt) | Xong | `PlayerSpriteAnimation` + 4 sheet; smoke test Play mode 8 pass / 0 fail |
| M22 | Orc ném đá (F26) | Xong | `OrcThrower` windup + `RockProjectile` parabol; cooldown 2.5s; smoke test gộp 20 pass / 0 fail |
| M23 | Victory screen + stats (F27) | Xong | `Victory Panel` (xu/số lần chết/thời gian + hint R); `GameManager.DeathCount` |
| M24 | HUD polish + bot playtest Level 1 (F28) | Xong | Tim máu ♥/♡, màu trạng thái, pulse HP thấp; bot 13.7s/0 deaths/maxX 53.19; 12 check pass |
| M25 | Main Menu + scene flow + fade + settings + pause menu nút (F29) | Xong | `MainMenu.unity`, `SceneFader`, `GameSettings` (PlayerPrefs), pause 4 nút, Victory `M` về Menu; smoke test 29 pass / 0 fail |
| M26 | Bug bash toàn game + sửa bug (F30) | Xong | Harness Play mode 62 check pass / 0 fail; sửa 4 bug Victory/Pause; báo cáo `docs/bugbash-report.md` |
| M27 | Refactor kỹ năng Player: 6 skill data-driven (SO + prefab + behavior) | Gần xong | `PlayerSkillController` + `SkillDataSO`; HUD 6 ô khôi phục; smoke test Play mode 13 check pass; còn layer `PlayerProjectile` + test phím thật |
| M28 | HUD RPG chuyên nghiệp (hero frame, HP bar, hotbar, codex, toast) | Xong | `HudTheme` + `HudWidgets` + `RpgHUDBuilder` + `HUDController`; smoke test Play mode 18 check pass / 0 fail |
| M29 | Nối lại nâng cấp kỹ năng Player bằng xu (F17, sau M27) | Xong | Lv.3/skill, giá 3/6 xu, +1 damage & -10% cooldown/cấp; panel Tab phím 1–6; smoke test 35 pass / 0 fail |
| M30 | Save system thật (JSON) + Chơi tiếp/Chơi mới | Xong | `SaveSystem`/`SaveData`; auto-save checkpoint/thắng/thoát; Main Menu 2 lựa chọn; smoke test 31 check pass |
| M31 | Boss cuối màn + thanh máu lớn + chặn cửa thoát | Xong (code) | `BossController` + `BossHealthBarUI` + `Boss.prefab` tại (51,1.3) trong `Level01`; `dotnet build` OK; chưa playtest Unity |
| M32 | Nối 3 màn Level01 → Level02 → Level03 + Victory cuối | Xong (code) | `LevelFlow` + save theo màn; `dotnet build` OK; chưa playtest Unity |
| M33 | Nâng cấp menu kiểu RPG (Main Menu, Settings, Pause) | Xong (code) | `MenuTheme` + `MainMenuController` + `SettingsPanel` + `PauseMenuController` + `RpgHUDBuilder`; `dotnet build` OK; chưa playtest Unity |
| M34 | Main Menu thành prefab UI thật + sprite asset | Xong (code) | `MainMenu.prefab` + 27 PNG sprite + `MainMenuPrefabGenerator`; smoke test Play mode 36 + 42 check pass / 0 fail |
| M35 | HUD + Pause/Settings thành prefab UI thật | Xong (code) | `HUD.prefab` (4 nút Pause serialize) + `Resources/SettingsPanel.prefab`; đặt sẵn Level01–03; xoá `RpgHUDBuilder`/`HudPrefabGenerator`; smoke test 172 pass / 0 fail |
| M36 | Audio asset thật cho skill, quái, vật phẩm, UI + Main Menu | Xong (code) | `AudioManager` pool SFX + map 10 wav `Audio/sfx` + `hit.mp3`; hook skill/quái/pickup/UI + death/windup/cooldown/door/settings; `Resources/AudioManager.prefab` tự spawn ở Main Menu; `dotnet build` OK; chưa playtest Unity |
| M37 | Chuyển nhạc nền: playlist mp3 + Settings + nhạc theo màn | Xong (code) | `MusicLibrary` + `MusicLibraryGenerator` (auto `Resources/MusicLibrary.asset`, Streaming); `AudioManager` auto-next + N/B + scene default; Settings dòng Nhạc nền; lưu `settings.musicTrackIndex`; sửa HUD resolve/subscribe lại ở Start để Esc hiện Pause Panel; `dotnet build` OK; chưa playtest Unity |
## Bước tiếp theo

1. Play test Unity M36/M37: kiểm tra `Resources/MusicLibrary.asset` được sinh (hoặc chạy `Tools/Hero Escape/Rebuild Music Library`), nghe/chuyển nhạc N/B, Settings dòng Nhạc nền, nhạc theo màn; chỉnh âm lượng/pitch SFX + `_musicVolume` nếu cần.
2. Play test HUD/Main Menu/boss/phase 2/cửa sau boss; tạo layer `PlayerProjectile`; Build PC + README/video/slide; playtest 3–5 người ngoài rồi tune (P0/P1 ở `docs/roadmap.md` mục 10).
