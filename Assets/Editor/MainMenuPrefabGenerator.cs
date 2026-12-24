#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Sinh sprite asset cho Main Menu từ MenuTheme (vốn vẽ procedural) rồi dựng prefab Main Menu
/// và đặt prefab instance vào scene MainMenu. Chạy tự động một lần khi mở project hoặc qua menu Tools.
/// </summary>
public static class MainMenuPrefabGenerator
{
    private const string ScenePath = "Assets/_Project/Scenes/MainMenu.unity";
    private const string PrefabPath = "Assets/_Project/Prefabs/UI/MainMenu.prefab";
    private const string SpriteFolder = "Assets/_Project/Sprites/UI/MainMenu";

    private sealed class SpriteExport
    {
        public string FileName;
        public Sprite RuntimeSprite;
        public Vector4 Border;

        public string AssetPath => SpriteFolder + "/" + FileName + ".png";
    }

    private sealed class ImageBinding
    {
        public Image Image;
        public string AssetPath;
    }

    [InitializeOnLoadMethod]
    private static void ScheduleAutoMigration()
    {
        if (Application.isBatchMode)
        {
            return;
        }

        EditorApplication.delayCall += TryAutoMigrate;
    }

    private static void TryAutoMigrate()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
        {
            EditorApplication.delayCall += TryAutoMigrate;
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) != null)
        {
            return;
        }

        if (EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += TryAutoMigrate;
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null || HasDirtyScenes())
        {
            return;
        }

        RebuildMainMenuPrefab();
    }

    [MenuItem("Tools/Hero Escape/Rebuild Main Menu Prefab")]
    public static void RebuildMainMenuPrefab()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Main Menu Prefab", "Thoát Play mode trước khi dựng prefab.", "OK");
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        EnsureFolder("Assets/_Project/Prefabs", "UI");
        EnsureFolder("Assets/_Project/Sprites", "UI");
        EnsureFolder("Assets/_Project/Sprites/UI", "MainMenu");

        Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        // Bỏ object Main Menu cũ (dạng dựng runtime) trước khi đặt prefab instance.
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.GetComponentInChildren<MainMenuController>(true) != null)
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        // OpenScene dọn các texture HideAndDontSave, nên phải lấy sprite procedural SAU khi mở scene.
        SpriteExport[] exports = CaptureSpriteExports(out SpriteExport[] iconExports);
        Dictionary<Sprite, string> runtimeToPath = new Dictionary<Sprite, string>();
        foreach (SpriteExport export in exports)
        {
            if (export.RuntimeSprite != null)
            {
                runtimeToPath[export.RuntimeSprite] = export.AssetPath;
            }
        }

        GameObject builderRoot = new GameObject("Main Menu");
        MainMenuController controller = builderRoot.AddComponent<MainMenuController>();
        controller.BuildRuntimeUI();

        // Ghi lại binding Image -> file PNG trước khi import asset (import có thể huỷ sprite runtime tạm).
        List<ImageBinding> bindings = CollectImageBindings(builderRoot, runtimeToPath);

        // Ghi toàn bộ PNG trước, chưa import để không làm mất sprite runtime khi còn đang encode.
        foreach (SpriteExport export in exports)
        {
            if (export.RuntimeSprite == null || export.RuntimeSprite.texture == null)
            {
                Debug.LogWarning($"[MainMenuPrefabGenerator] Sprite runtime rỗng: {export.FileName}");
                continue;
            }

            string absolutePath = ToAbsolutePath(export.AssetPath);
            File.WriteAllBytes(absolutePath, export.RuntimeSprite.texture.EncodeToPNG());
        }

        Dictionary<string, Sprite> importedSprites = new Dictionary<string, Sprite>();
        foreach (SpriteExport export in exports)
        {
            Sprite asset = ImportSpriteAsset(export.AssetPath, export.Border);
            if (asset != null)
            {
                importedSprites[export.AssetPath] = asset;
            }
        }

        foreach (ImageBinding binding in bindings)
        {
            if (binding.Image != null && importedSprites.TryGetValue(binding.AssetPath, out Sprite sprite))
            {
                binding.Image.sprite = sprite;
            }
        }

        Sprite[] iconSprites = new Sprite[iconExports.Length];
        for (int i = 0; i < iconExports.Length; i++)
        {
            if (iconExports[i] != null && importedSprites.TryGetValue(iconExports[i].AssetPath, out Sprite icon))
            {
                iconSprites[i] = icon;
            }
        }

        SetIconSprites(controller, iconSprites);

        GameObject prefabAsset = PrefabUtility.SaveAsPrefabAsset(builderRoot, PrefabPath);
        UnityEngine.Object.DestroyImmediate(builderRoot);

        if (prefabAsset == null)
        {
            Debug.LogError($"[MainMenuPrefabGenerator] Không tạo được prefab tại {PrefabPath}.");
            return;
        }

        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefabAsset);
        instance.name = "Main Menu";
        SceneManager.MoveGameObjectToScene(instance, scene);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Selection.activeGameObject = instance;
        Debug.Log($"[MainMenuPrefabGenerator] Đã tạo {PrefabPath} và đặt vào {ScenePath}.");
    }

    private static void EnsureFolder(string parent, string child)
    {
        string path = parent + "/" + child;
        if (!AssetDatabase.IsValidFolder(path))
        {
            AssetDatabase.CreateFolder(parent, child);
        }
    }

    private static bool HasDirtyScenes()
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            if (SceneManager.GetSceneAt(i).isDirty)
            {
                return true;
            }
        }

        return false;
    }

    private static SpriteExport[] CaptureSpriteExports(out SpriteExport[] iconExports)
    {
        List<SpriteExport> exports = new List<SpriteExport>();

        RegisterExport(exports, "UI_Menu_RoundedRect", HudTheme.RoundedRect, new Vector4(18f, 18f, 18f, 18f));
        RegisterExport(exports, "UI_Menu_Solid", HudTheme.Solid, Vector4.zero);
        RegisterExport(exports, "UI_Menu_Vignette", HudTheme.Vignette, Vector4.zero);

        RegisterExport(exports, "UI_Menu_OrnateFrame", MenuTheme.OrnateFrame, new Vector4(30f, 30f, 30f, 30f));
        RegisterExport(exports, "UI_Menu_SoftGlow", MenuTheme.SoftGlow, Vector4.zero);
        RegisterExport(exports, "UI_Menu_Diamond", MenuTheme.Diamond, Vector4.zero);
        RegisterExport(exports, "UI_Menu_DiamondOutline", MenuTheme.DiamondOutline, Vector4.zero);
        RegisterExport(exports, "UI_Menu_Crest", MenuTheme.Crest, Vector4.zero);
        RegisterExport(exports, "UI_Menu_SkyGradient", MenuTheme.SkyGradient, Vector4.zero);
        RegisterExport(exports, "UI_Menu_Moon", MenuTheme.Moon, Vector4.zero);
        RegisterExport(exports, "UI_Menu_FogBand", MenuTheme.FogBand, Vector4.zero);
        RegisterExport(exports, "UI_Menu_TopFade", MenuTheme.TopFade, Vector4.zero);
        RegisterExport(exports, "UI_Menu_BottomFade", MenuTheme.BottomFade, Vector4.zero);

        for (int i = 0; i < 3; i++)
        {
            RegisterExport(exports, "UI_Menu_Mountain_" + i, MenuTheme.MountainLayer(i), Vector4.zero);
        }

        int iconCount = Enum.GetValues(typeof(MenuTheme.MenuIconType)).Length;
        iconExports = new SpriteExport[iconCount];
        foreach (MenuTheme.MenuIconType type in Enum.GetValues(typeof(MenuTheme.MenuIconType)))
        {
            SpriteExport iconExport = CreateExport(
                exports,
                "UI_Menu_Icon_" + type,
                MenuTheme.MenuIcon(type),
                Vector4.zero);
            iconExports[(int)type] = iconExport;
        }

        return exports.ToArray();
    }

    private static void RegisterExport(List<SpriteExport> exports, string fileName, Sprite runtimeSprite, Vector4 border)
    {
        CreateExport(exports, fileName, runtimeSprite, border);
    }

    private static SpriteExport CreateExport(List<SpriteExport> exports, string fileName, Sprite runtimeSprite, Vector4 border)
    {
        SpriteExport export = new SpriteExport
        {
            FileName = fileName,
            RuntimeSprite = runtimeSprite,
            Border = border
        };
        exports.Add(export);
        return export;
    }

    private static List<ImageBinding> CollectImageBindings(GameObject root, Dictionary<Sprite, string> runtimeToPath)
    {
        List<ImageBinding> bindings = new List<ImageBinding>();
        foreach (Image image in root.GetComponentsInChildren<Image>(true))
        {
            if (image.sprite == null)
            {
                continue;
            }

            if (runtimeToPath.TryGetValue(image.sprite, out string assetPath))
            {
                bindings.Add(new ImageBinding { Image = image, AssetPath = assetPath });
            }
            else
            {
                Debug.LogWarning(
                    $"[MainMenuPrefabGenerator] Không tìm thấy sprite asset cho '{image.gameObject.name}'.",
                    image);
            }
        }

        return bindings;
    }

    private static string ToAbsolutePath(string assetPath)
    {
        return Path.Combine(Application.dataPath, assetPath.Substring("Assets/".Length));
    }

    private static Sprite ImportSpriteAsset(string assetPath, Vector4 border)
    {
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);

        TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.spriteBorder = border;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();
        }

        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        if (sprite == null)
        {
            Debug.LogWarning($"[MainMenuPrefabGenerator] Không load được Sprite asset: {assetPath}");
        }

        return sprite;
    }

    private static void SetIconSprites(MainMenuController controller, Sprite[] iconSprites)
    {
        SerializedObject serialized = new SerializedObject(controller);
        SerializedProperty array = serialized.FindProperty("_menuIconSprites");
        if (array == null)
        {
            return;
        }

        array.arraySize = iconSprites.Length;
        for (int i = 0; i < iconSprites.Length; i++)
        {
            array.GetArrayElementAtIndex(i).objectReferenceValue = iconSprites[i];
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
#endif
