// #if UNITY_EDITOR
// using System.IO;
// using UnityEditor;
// using UnityEngine;

// public static class SkillAssetGenerator
// {
//     private const string OutputFolder = "Assets/_Project/Data/Skills";

//     [MenuItem("Tools/Hero Escape/Create Default Skill Assets")]
//     public static void CreateDefaultSkills()
//     {
//         if (!Directory.Exists(OutputFolder))
//         {
//             Directory.CreateDirectory(OutputFolder);
//         }

//         // 1. Kiếm khí / Đạn bay (Projectile)
//         CreateSkillAsset("Skill_01_SlashWave", "Slash Wave", damage: 25, cooldown: 2.5f);

//         // 2. Nổ / Chém diện rộng tại chỗ (AoE Burst)
//         CreateSkillAsset("Skill_02_AoeBurst", "AoE Burst", damage: 40, cooldown: 5.0f);

//         // 3. Vùng sát thương theo thời gian (DoT Zone)
//         CreateSkillAsset("Skill_03_FireZone", "Fire Zone", damage: 8, cooldown: 6.0f);

//         // 4. Lướt chém (Dash Attack)
//         CreateSkillAsset("Skill_04_DashAttack", "Dash Attack", damage: 30, cooldown: 3.5f);

//         // 5. Cận chiến bám người (Heavy Melee Slash)
//         CreateSkillAsset("Skill_05_HeavySlash", "Heavy Slash", damage: 35, cooldown: 2.0f);

//         AssetDatabase.SaveAssets();
//         AssetDatabase.Refresh();

//         Debug.Log($"[SkillAssetGenerator] Đã tạo xong các file .asset tại {OutputFolder}");
//     }

//     private static void CreateSkillAsset(string fileName, string skillName, int damage, float cooldown)
//     {
//         string assetPath = $"{OutputFolder}/{fileName}.asset";

//         // Tránh ghi đè nếu file đã tồn tại
//         if (AssetDatabase.LoadAssetAtPath<SkillDataSO>(assetPath) != null)
//         {
//             Debug.LogWarning($"[SkillAssetGenerator] Bỏ qua vì đã tồn tại: {assetPath}");
//             return;
//         }

//         SkillDataSO asset = ScriptableObject.CreateInstance<SkillDataSO>();
//         asset.skillName = skillName;
//         asset.damage = damage;
//         asset.cooldown = cooldown;

//         AssetDatabase.CreateAsset(asset, assetPath);
//     }
// }
// #endif
