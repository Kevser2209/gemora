using System.IO;
using System.Security.Cryptography;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class ReleaseIdentityTests
{
    private const string OriginalIconPath = "Assets/Art/AppIcon/app_icon.png";
    private const string OriginalIconSha256 = "56ea0c1781bef64f1f286443fa37c349b622eb1493dd53f53d04977d8ca034c4";

    [Test]
    public void ApplicationIdentity_MatchesApprovedPlayerSettings()
    {
        string settings = File.ReadAllText("ProjectSettings/ProjectSettings.asset");
        Assert.IsTrue(settings.Contains("companyName: Kevser Unaldi"));
        Assert.IsTrue(settings.Contains("productName: Gemora"));
        Assert.IsTrue(settings.Contains("bundleVersion: 1.0.0"));
        Assert.IsTrue(settings.Contains("Android: com.kevserunaldi.gemora"));
        Assert.IsTrue(settings.Contains("Standalone: com.kevserunaldi.gemora"));
        Assert.IsTrue(settings.Contains("iPhone: com.kevserunaldi.gemora"));
        Assert.IsTrue(settings.Contains("AndroidBundleVersionCode: 1"));
        Assert.IsTrue(settings.Contains("AndroidMinSdkVersion: 26"));
        Assert.IsTrue(settings.Contains("defaultScreenOrientation: 0"));
        Assert.IsTrue(settings.Contains("iPhone: 1"));
        Assert.IsTrue(HasEmptyYamlScalar(settings, "cloudProjectId"));
        Assert.IsTrue(HasEmptyYamlScalar(settings, "organizationId"));
        Assert.IsTrue(settings.Contains("cloudEnabled: 0"));
        string connectSettings = File.ReadAllText("ProjectSettings/UnityConnectSettings.asset");
        Assert.IsTrue(connectSettings.Contains("m_Enabled: 0"));
        Assert.AreEqual("Kevser Unaldi", PlayerSettings.companyName);
        Assert.AreEqual("Gemora", PlayerSettings.productName);
        Assert.AreEqual("1.0.0", PlayerSettings.bundleVersion);
        Assert.AreEqual(UIOrientation.Portrait, PlayerSettings.defaultInterfaceOrientation);
        Assert.AreEqual("com.kevserunaldi.gemora", PlayerSettings.GetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android));
        Assert.AreEqual("com.kevserunaldi.gemora", PlayerSettings.GetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.iOS));
        Assert.AreEqual("com.kevserunaldi.gemora", PlayerSettings.GetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone));
        Assert.AreEqual(1, PlayerSettings.Android.bundleVersionCode);
        Assert.AreEqual(AndroidSdkVersions.AndroidApiLevel26, PlayerSettings.Android.minSdkVersion);
        Assert.AreEqual("1", PlayerSettings.iOS.buildNumber);
    }

    [Test]
    public void DefaultApplicationIcons_ReferenceGeneratedIcon()
    {
        string guid = AssetDatabase.AssetPathToGUID("Assets/Art/AppIcon/Generated/app_icon_default_1024.png");
        Assert.IsFalse(string.IsNullOrEmpty(guid));

        string settings = File.ReadAllText("ProjectSettings/ProjectSettings.asset");
        Assert.IsTrue(settings.Contains(guid));

        Texture2D[] icons = PlayerSettings.GetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, IconKind.Application);
        Assert.IsNotNull(icons);
        Assert.Greater(icons.Length, 0);

        bool assigned = false;
        for (int i = 0; i < icons.Length; i++)
        {
            if (icons[i] != null)
            {
                assigned = true;
                break;
            }
        }

        Assert.IsTrue(assigned);
        Assert.AreEqual(OriginalIconSha256, Sha256(OriginalIconPath));
    }

    [Test]
    public void OriginalAppIcon_IsPreserved()
    {
        Assert.IsTrue(File.Exists(OriginalIconPath));
        Assert.AreEqual(OriginalIconSha256, Sha256(OriginalIconPath));

        byte[] bytes = File.ReadAllBytes(OriginalIconPath);
        Assert.AreEqual(1254, ReadPngWidth(bytes));
        Assert.AreEqual(1254, ReadPngHeight(bytes));
        Assert.AreEqual(2, bytes[25]);
    }

    [Test]
    public void GeneratedIcons_HaveRequiredPlatformCopies()
    {
        AssertIcon("Assets/Art/AppIcon/Generated/app_icon_ios_1024.png", 1024, 1024, false);
        AssertIcon("Assets/Art/AppIcon/Generated/app_icon_default_1024.png", 1024, 1024, false);
        AssertIcon("Assets/Art/AppIcon/Generated/app_icon_android_legacy_512.png", 512, 512, true);
        AssertIcon("Assets/Art/AppIcon/Generated/app_icon_android_adaptive_bg_432.png", 432, 432, false);
        AssertIcon("Assets/Art/AppIcon/Generated/app_icon_android_adaptive_fg_432.png", 432, 432, true);

        Texture2D ios = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/AppIcon/Generated/app_icon_ios_1024.png");
        Assert.IsNotNull(ios);
        Assert.AreEqual(1024, ios.width);
        Assert.AreEqual(1024, ios.height);
        Assert.IsFalse(HasTransparentPixels(ios));
    }

    [Test]
    public void AdaptiveForeground_RespectsSafeZone()
    {
        Texture2D foreground = AssetDatabase.LoadAssetAtPath<Texture2D>(
            "Assets/Art/AppIcon/Generated/app_icon_android_adaptive_fg_432.png");
        Assert.IsNotNull(foreground);
        Assert.AreEqual(432, foreground.width);
        Assert.AreEqual(432, foreground.height);

        Color32[] pixels = foreground.GetPixels32();
        int minX = foreground.width;
        int minY = foreground.height;
        int maxX = -1;
        int maxY = -1;
        for (int y = 0; y < foreground.height; y++)
        {
            for (int x = 0; x < foreground.width; x++)
            {
                if (pixels[y * foreground.width + x].a <= 8)
                {
                    continue;
                }

                if (x < minX) minX = x;
                if (y < minY) minY = y;
                if (x > maxX) maxX = x;
                if (y > maxY) maxY = y;
            }
        }

        int safe = Mathf.RoundToInt(432 * 0.66f);
        int margin = (432 - safe) / 2;
        Assert.GreaterOrEqual(minX, margin - 1);
        Assert.GreaterOrEqual(minY, margin - 1);
        Assert.LessOrEqual(maxX, 432 - margin);
        Assert.LessOrEqual(maxY, 432 - margin);
        Assert.AreEqual(OriginalIconSha256, Sha256(OriginalIconPath));
        Assert.IsTrue(GamePrefs.IsMemoryStore);
        GemoraTestIsolation.AssertProductionPreferencesUnchanged();
    }

    private static bool HasEmptyYamlScalar(string settings, string key)
    {
        string prefix = key + ":";
        using (StringReader reader = new StringReader(settings))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                string trimmed = line.TrimStart();
                if (!trimmed.StartsWith(prefix))
                {
                    continue;
                }

                return trimmed.Substring(prefix.Length).Trim().Length == 0;
            }
        }

        return false;
    }

    private static void AssertIcon(string path, int width, int height, bool expectAlpha)
    {
        Assert.IsTrue(File.Exists(path), path);
        byte[] bytes = File.ReadAllBytes(path);
        Assert.AreEqual(width, ReadPngWidth(bytes), path);
        Assert.AreEqual(height, ReadPngHeight(bytes), path);
        bool hasAlpha = bytes[25] == 4 || bytes[25] == 6;
        Assert.AreEqual(expectAlpha, hasAlpha, path);
    }

    private static bool HasTransparentPixels(Texture2D texture)
    {
        Color32[] pixels = texture.GetPixels32();
        for (int i = 0; i < pixels.Length; i++)
        {
            if (pixels[i].a < 255)
            {
                return true;
            }
        }

        return false;
    }

    private static int ReadPngWidth(byte[] bytes)
    {
        return (bytes[16] << 24) | (bytes[17] << 16) | (bytes[18] << 8) | bytes[19];
    }

    private static int ReadPngHeight(byte[] bytes)
    {
        return (bytes[20] << 24) | (bytes[21] << 16) | (bytes[22] << 8) | bytes[23];
    }

    private static string Sha256(string path)
    {
        using (SHA256 sha = SHA256.Create())
        using (FileStream stream = File.OpenRead(path))
        {
            byte[] hash = sha.ComputeHash(stream);
            return System.BitConverter.ToString(hash).Replace("-", string.Empty).ToLowerInvariant();
        }
    }
}
