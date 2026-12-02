#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// Scans all Sprite textures in the project and groups them by their import settings:
/// PPU, Filter Mode, Compression, MipMaps, Alpha Transparency.
/// If all sprites share the same settings the report is green; otherwise each
/// unique combination is listed with its textures.
/// </summary>
public static class SpriteSettingsCheckerTools
{
    public static void RunCheck()
    {
        var groups = new Dictionary<string, List<string>>();
        int total = 0;

        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (SharedToolsProject.ShouldSkip(path)) continue;

            TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null || ti.textureType != TextureImporterType.Sprite) continue;

            string key = SettingsLabel(ti);
            if (!groups.ContainsKey(key)) groups[key] = new List<string>();
            groups[key].Add(path);
            total++;
        }

        if (total == 0)
        {
            Debug.Log("<color=green><b>[SpriteSettingsChecker]</b> No sprite textures found.</color>");
            return;
        }

        if (groups.Count == 1)
        {
            string key = "";
            foreach (var k in groups.Keys) { key = k; break; }
            Debug.Log($"<color=green><b>[SpriteSettingsChecker]</b> All <b>{total}</b> sprite(s) share identical settings:\n  {key}</color>");
            return;
        }

        // Find most common setting combination
        string mostCommonKey = "";
        int mostCommonCount = 0;
        foreach (var kvp in groups)
        {
            if (kvp.Value.Count > mostCommonCount)
            {
                mostCommonCount = kvp.Value.Count;
                mostCommonKey = kvp.Key;
            }
        }

        // (Rev-2026-11-06 #NC-FIX-NC9-8) Logged in chunks (one entry per ~12k characters): ~1,000 sprites in one Debug.Log
        // went past what the Console shows and the tail was cut.
        string header = $"<color=yellow><b>[SpriteSettingsChecker]</b></color> Scanned <b>{total}</b> sprite(s). Found <b>{groups.Count}</b> distinct setting combination(s):";
        var lines = new List<string>();

        foreach (var kvp in groups)
        {
            bool isMostCommon = kvp.Key == mostCommonKey;
            string color = isMostCommon ? "lime" : "orange";
            string label = isMostCommon ? $"{kvp.Key}  <color=grey>(most common)</color>" : kvp.Key;
            lines.Add($"\n  <color={color}><b>{label}</b></color>  ({kvp.Value.Count} texture(s))");
            foreach (string p in kvp.Value)
                lines.Add($"    • {p}");
        }

        SpritePivotCheckerTools.LogLinesInChunks(header, lines);
    }

    // (Rev-2026-11-06 #NC-FIX-NC9-8) Platforms whose overrides are part of the group key.
    private static readonly string[] s_overridePlatforms = { "Standalone", "WebGL", "Android", "iPhone" };

    private static string SettingsLabel(TextureImporter ti)
    {
        // (Rev-2026-11-06 #NC-FIX-NC9-8) Exact PPU (was cast to int, so 100.5 was grouped with 100; invariant culture so it never
        // prints "100,5"), and any platform override joins the key: two textures that differ only in an override are
        // NOT "identical settings".
        string ppu = ti.spritePixelsPerUnit.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture);
        string label = $"PPU:{ppu}  |  Filter:{ti.filterMode}  |  Compression:{ti.textureCompression}  |  MipMaps:{(ti.mipmapEnabled ? "On" : "Off")}  |  Alpha:{(ti.alphaIsTransparency ? "Transparency" : "Normal")}";
        foreach (string platform in s_overridePlatforms)
        {
            TextureImporterPlatformSettings ps = ti.GetPlatformTextureSettings(platform);
            if (ps != null && ps.overridden)
                label += $"  |  {platform} override: Max {ps.maxTextureSize}, {ps.format}, {ps.textureCompression}";
        }
        return label;
    }

}
#endif
