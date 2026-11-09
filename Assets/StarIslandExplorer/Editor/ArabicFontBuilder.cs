using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

/// <summary>
/// Builds the game's Arabic font asset and assigns it to the scene. Unity's Font Asset Creator window
/// crashes the editor on this project while drawing its progress bar, so this does the same work directly.
/// </summary>
public static class ArabicFontBuilder
{
    const string SourcePath = "Assets/StarIslandExplorer/Fonts/NotoNaskhArabic-Regular.ttf";
    const string OutputPath = "Assets/StarIslandExplorer/Fonts/NotoNaskhArabic SDF.asset";
    const int SamplingSize = 72, Padding = 8, AtlasSize = 2048;

    // Latin digits and punctuation, Arabic, and the presentation forms RTLTMPro converts text into.
    // RTLTMPro also uses a few shapes outside FE70-FEFF, including the initial and medial ya (FBFE, FBFF).
    static readonly (uint first, uint last)[] Ranges =
    {
        (0x20, 0x7E), (0x600, 0x6FF), (0xFE70, 0xFEFF),
        (0xFB50, 0xFB51), (0xFB56, 0xFB59), (0xFB7A, 0xFB7D), (0xFB8A, 0xFB8B), (0xFB8E, 0xFB95),
        (0xFBFC, 0xFBFF), (0xFC5E, 0xFC63), (0xFDF2, 0xFDF2),
    };

    static readonly uint[] MarksAbove = { 0x64B, 0x64C, 0x64E, 0x64F, 0x651, 0x652 };
    static readonly uint[] MarksBelow = { 0x64D, 0x650 };
    const float MarkGap = SamplingSize * .03f;

    /// <summary>
    /// The font stores mark positions for undotted letter skeletons only, so a dotted letter such as
    /// beh or noon has none. Those get one from the letter's own outline: centered, clear of its dots.
    /// </summary>
    static int AddMissingMarkPositions(TMP_FontAsset asset)
    {
        var records = asset.fontFeatureTable.MarkToBaseAdjustmentRecords;
        var known = new HashSet<ulong>();
        var markAnchors = new Dictionary<uint, MarkPositionAdjustment>();
        foreach (var record in records)
        {
            known.Add(((ulong)record.markGlyphID << 32) | record.baseGlyphID);
            markAnchors[record.markGlyphID] = record.markPositionAdjustment;
        }

        int added = 0;
        foreach (var character in asset.characterTable)
        {
            uint code = character.unicode;
            bool isLetter = code >= 0x621 && code <= 0x64A || code >= 0xFB50 && code <= 0xFBFF || code >= 0xFE80 && code <= 0xFEFC;
            if (!isLetter) continue;
            var metrics = character.glyph.metrics;
            float centerX = metrics.horizontalBearingX + metrics.width * .5f;
            float top = metrics.horizontalBearingY + MarkGap;
            float bottom = metrics.horizontalBearingY - metrics.height - MarkGap;
            added += AddRecords(asset, records, known, markAnchors, character.glyph.index, MarksAbove, centerX, top);
            added += AddRecords(asset, records, known, markAnchors, character.glyph.index, MarksBelow, centerX, bottom);
        }
        return added;
    }

    static int AddRecords(TMP_FontAsset asset, List<MarkToBaseAdjustmentRecord> records, HashSet<ulong> known,
        Dictionary<uint, MarkPositionAdjustment> markAnchors, uint baseGlyph, uint[] marks, float x, float y)
    {
        int added = 0;
        foreach (uint mark in marks)
        {
            if (!asset.characterLookupTable.TryGetValue(mark, out var markCharacter)) continue;
            uint markGlyph = markCharacter.glyphIndex;
            if (!markAnchors.TryGetValue(markGlyph, out var anchor)) continue;
            if (!known.Add(((ulong)markGlyph << 32) | baseGlyph)) continue;
            records.Add(new MarkToBaseAdjustmentRecord
            {
                baseGlyphID = baseGlyph,
                baseGlyphAnchorPoint = new GlyphAnchorPoint { xCoordinate = x, yCoordinate = y },
                markGlyphID = markGlyph,
                markPositionAdjustment = anchor,
            });
            added++;
        }
        return added;
    }

    [MenuItem("Star Island/Build Arabic Font")]
    static void Build()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("[Star Island] Stop Play before building the font.");
            return;
        }

        var source = AssetDatabase.LoadAssetAtPath<Font>(SourcePath);
        if (source == null)
        {
            Debug.LogError("[Star Island] Font not found: " + SourcePath);
            return;
        }

        var asset = TMP_FontAsset.CreateFontAsset(source, SamplingSize, Padding, GlyphRenderMode.SDFAA,
            AtlasSize, AtlasSize, AtlasPopulationMode.Dynamic, false);
        if (asset == null)
        {
            Debug.LogError("[Star Island] Unity could not read the font.");
            return;
        }

        var unicodes = new List<uint>();
        foreach (var (first, last) in Ranges)
            for (uint code = first; code <= last; code++) unicodes.Add(code);

        asset.TryAddCharacters(unicodes.ToArray(), out uint[] notAdded, true);
        asset.atlasPopulationMode = AtlasPopulationMode.Static;
        int generated = AddMissingMarkPositions(asset);

        AssetDatabase.DeleteAsset(OutputPath);
        asset.name = "NotoNaskhArabic SDF";
        asset.atlasTexture.name = asset.name + " Atlas";
        asset.material.name = asset.name + " Material";
        AssetDatabase.CreateAsset(asset, OutputPath);
        AssetDatabase.AddObjectToAsset(asset.atlasTexture, asset);
        AssetDatabase.AddObjectToAsset(asset.material, asset);
        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(OutputPath);

        var controller = Object.FindFirstObjectByType<StarIslandExplorerController>();
        if (controller != null)
        {
            controller.arabicFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(OutputPath);
            EditorUtility.SetDirty(controller);
            EditorSceneManager.SaveScene(controller.gameObject.scene);
        }

        var missing = new List<string>();
        if (notAdded != null)
            foreach (uint code in notAdded) missing.Add(code.ToString("X4"));
        Debug.Log($"[Star Island] Font built: {asset.characterTable.Count} characters, {generated} extra mark positions. " +
                  $"Not in the font or not fitted: {missing.Count} ({string.Join(" ", missing)}). " +
                  (controller != null ? "Assigned to the scene and saved." : "Open the game scene and assign it to Arabic Font."));
    }
}
