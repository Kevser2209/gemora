using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Assemblies;

[InitializeOnLoad]
public static class GemoraPhase82Setup
{
    public const string OriginalIconPath = "Assets/Art/AppIcon/app_icon.png";
    public const string DefaultIconPath = "Assets/Art/AppIcon/Generated/app_icon_default_1024.png";
    public const string IosIconPath = "Assets/Art/AppIcon/Generated/app_icon_ios_1024.png";
    public const string AndroidLegacyIconPath = "Assets/Art/AppIcon/Generated/app_icon_android_legacy_512.png";
    public const string AndroidAdaptiveBackgroundPath = "Assets/Art/AppIcon/Generated/app_icon_android_adaptive_bg_432.png";
    public const string AndroidAdaptiveForegroundPath = "Assets/Art/AppIcon/Generated/app_icon_android_adaptive_fg_432.png";
    public const string ApplicationId = "com.kevserunaldi.gemora";

    static GemoraPhase82Setup()
    {
        EditorApplication.delayCall += ApplyAfterImport;
    }

    private static void ApplyAfterImport()
    {
        if (Application.isPlaying)
        {
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<Texture2D>(DefaultIconPath) == null)
        {
            return;
        }

        ApplyIdentityAndIconsInternal(false);
    }

    [MenuItem("Gemora/Phase 8.2/Apply Identity And Icons")]
    public static void ApplyIdentityAndIcons()
    {
        ApplyIdentityAndIconsInternal(true);
    }

    public static void ApplyIdentityAndIconsInternal(bool verbose)
    {
        if (Application.isPlaying)
        {
            Debug.Log("Exit Play Mode before running Phase 8.2 setup.");
            return;
        }

        bool identityChanged = ApplyIdentity();
        bool defaultIconsChanged = ApplyDefaultIcons();
        bool androidConfigured = TryApplyAndroidIcons();
        bool iosConfigured = TryApplyIosIcons();
        AssetDatabase.SaveAssets();

        if (!verbose && !identityChanged && !defaultIconsChanged)
        {
            return;
        }

        if (!androidConfigured)
        {
            Debug.Log(
                "Android platform icon slots are unavailable. " +
                "Android Build Support is not installed, so platform icon configuration was not completed.");
        }

        if (!iosConfigured)
        {
            Debug.Log(
                "iOS platform icon slots are unavailable. " +
                "iOS Build Support is not installed, so platform icon configuration was not completed.");
        }

        Debug.Log(
            "Gemora Phase 8.2 identity applied. " +
            "Default and Standalone icons assigned. " +
            "Android platform icons configured=" + androidConfigured + ". " +
            "iOS platform icons configured=" + iosConfigured + ".");
    }

    public static bool ApplyIdentity()
    {
        bool changed = false;
        changed |= SetIfDifferent(() => PlayerSettings.companyName, value => PlayerSettings.companyName = value, "Kevser Unaldi");
        changed |= SetIfDifferent(() => PlayerSettings.productName, value => PlayerSettings.productName = value, "Gemora");
        changed |= SetIfDifferent(() => PlayerSettings.bundleVersion, value => PlayerSettings.bundleVersion = value, "1.0.0");

        if (PlayerSettings.defaultInterfaceOrientation != UIOrientation.Portrait)
        {
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            changed = true;
        }

        if (!PlayerSettings.allowedAutorotateToPortrait)
        {
            PlayerSettings.allowedAutorotateToPortrait = true;
            changed = true;
        }

        if (PlayerSettings.allowedAutorotateToPortraitUpsideDown)
        {
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            changed = true;
        }

        if (PlayerSettings.allowedAutorotateToLandscapeLeft)
        {
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            changed = true;
        }

        if (PlayerSettings.allowedAutorotateToLandscapeRight)
        {
            PlayerSettings.allowedAutorotateToLandscapeRight = false;
            changed = true;
        }

        changed |= SetApplicationIdentifierIfDifferent(NamedBuildTarget.Android);
        changed |= SetApplicationIdentifierIfDifferent(NamedBuildTarget.iOS);
        changed |= SetApplicationIdentifierIfDifferent(NamedBuildTarget.Standalone);

        if (PlayerSettings.Android.bundleVersionCode != 1)
        {
            PlayerSettings.Android.bundleVersionCode = 1;
            changed = true;
        }

        if (PlayerSettings.Android.minSdkVersion != AndroidSdkVersions.AndroidApiLevel26)
        {
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            changed = true;
        }

        if (PlayerSettings.iOS.buildNumber != "1")
        {
            PlayerSettings.iOS.buildNumber = "1";
            changed = true;
        }

        return changed;
    }

    public static bool ApplyDefaultIcons()
    {
        Texture2D defaultIcon = LoadIcon(DefaultIconPath);
        if (defaultIcon == null)
        {
            Debug.LogError("Gemora Phase 8.2 default icon is missing: " + DefaultIconPath);
            return false;
        }

        bool defaultChanged = AssignIconsForAllRequiredSlots(NamedBuildTarget.Unknown, defaultIcon);
        bool standaloneChanged = AssignIconsForAllRequiredSlots(NamedBuildTarget.Standalone, defaultIcon);
        return defaultChanged || standaloneChanged;
    }

    public static bool TryApplyAndroidIcons()
    {
        Texture2D legacy = LoadIcon(AndroidLegacyIconPath);
        Texture2D background = LoadIcon(AndroidAdaptiveBackgroundPath);
        Texture2D foreground = LoadIcon(AndroidAdaptiveForegroundPath);
        if (legacy == null || background == null || foreground == null)
        {
            return false;
        }

        bool legacyAssigned = TryAssignPlatformIcons(NamedBuildTarget.Android, "Legacy", new[] { legacy });
        bool roundAssigned = TryAssignPlatformIcons(NamedBuildTarget.Android, "Round", new[] { legacy });
        bool adaptiveAssigned = TryAssignAdaptiveIcons(background, foreground);
        return legacyAssigned && roundAssigned && adaptiveAssigned;
    }

    public static bool TryApplyIosIcons()
    {
        Texture2D iosIcon = LoadIcon(IosIconPath);
        if (iosIcon == null)
        {
            return false;
        }

        bool applicationAssigned = TryAssignPlatformIcons(NamedBuildTarget.iOS, "Application", new[] { iosIcon });
        bool marketingAssigned = TryAssignPlatformIcons(NamedBuildTarget.iOS, "Marketing", new[] { iosIcon });
        return applicationAssigned && marketingAssigned;
    }

    private static bool AssignIconsForAllRequiredSlots(NamedBuildTarget target, Texture2D icon)
    {
        int[] sizes = PlayerSettings.GetIconSizes(target, IconKind.Application);
        if (sizes == null || sizes.Length == 0)
        {
            return false;
        }

        Texture2D[] current = PlayerSettings.GetIcons(target, IconKind.Application);
        if (IconsAlreadyAssigned(current, sizes.Length, icon))
        {
            return false;
        }

        Texture2D[] icons = new Texture2D[sizes.Length];
        for (int i = 0; i < sizes.Length; i++)
        {
            icons[i] = icon;
        }

        PlayerSettings.SetIcons(target, icons, IconKind.Application);
        return true;
    }

    private static bool IconsAlreadyAssigned(Texture2D[] current, int requiredCount, Texture2D icon)
    {
        if (current == null || current.Length != requiredCount)
        {
            return false;
        }

        string expectedPath = AssetDatabase.GetAssetPath(icon);
        for (int i = 0; i < current.Length; i++)
        {
            if (current[i] == null)
            {
                return false;
            }

            if (current[i] == icon)
            {
                continue;
            }

            if (AssetDatabase.GetAssetPath(current[i]) != expectedPath)
            {
                return false;
            }
        }

        return true;
    }

    private static bool TryAssignAdaptiveIcons(Texture2D background, Texture2D foreground)
    {
        PlatformIconKind kind = FindPlatformIconKind("UnityEditor.Android.AndroidPlatformIconKind", "Adaptive");
        if (kind == null)
        {
            return false;
        }

        PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
        if (icons == null || icons.Length == 0)
        {
            return false;
        }

        for (int i = 0; i < icons.Length; i++)
        {
            icons[i].SetTextures(new[] { background, foreground });
        }

        PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, icons);
        return true;
    }

    private static bool TryAssignPlatformIcons(NamedBuildTarget target, string kindName, Texture2D[] textures)
    {
        PlatformIconKind kind = FindPlatformIconKind(KindTypeName(target), kindName);
        if (kind == null)
        {
            return false;
        }

        PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(target, kind);
        if (icons == null || icons.Length == 0)
        {
            return false;
        }

        for (int i = 0; i < icons.Length; i++)
        {
            Texture2D texture = textures[Math.Min(i, textures.Length - 1)];
            icons[i].SetTexture(texture);
        }

        PlayerSettings.SetPlatformIcons(target, kind, icons);
        return true;
    }

    private static string KindTypeName(NamedBuildTarget target)
    {
        if (target == NamedBuildTarget.Android)
        {
            return "UnityEditor.Android.AndroidPlatformIconKind";
        }

        if (target == NamedBuildTarget.iOS)
        {
            return "UnityEditor.iOS.iOSPlatformIconKind";
        }

        return string.Empty;
    }

    private static PlatformIconKind FindPlatformIconKind(string typeName, string fieldName)
    {
        if (string.IsNullOrEmpty(typeName))
        {
            return null;
        }

        foreach (Assembly assembly in CurrentAssemblies.GetLoadedAssemblies())
        {
            Type type = assembly.GetType(typeName);
            if (type == null)
            {
                continue;
            }

            FieldInfo field = type.GetField(fieldName);
            if (field != null)
            {
                return field.GetValue(null) as PlatformIconKind;
            }

            PropertyInfo property = type.GetProperty(fieldName);
            if (property != null)
            {
                return property.GetValue(null) as PlatformIconKind;
            }
        }

        return null;
    }

    private static bool SetApplicationIdentifierIfDifferent(NamedBuildTarget target)
    {
        if (PlayerSettings.GetApplicationIdentifier(target) == ApplicationId)
        {
            return false;
        }

        PlayerSettings.SetApplicationIdentifier(target, ApplicationId);
        return true;
    }

    private static bool SetIfDifferent(Func<string> getter, Action<string> setter, string value)
    {
        if (getter() == value)
        {
            return false;
        }

        setter(value);
        return true;
    }

    private static Texture2D LoadIcon(string path)
    {
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
}
