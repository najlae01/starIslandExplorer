using System;
using UnityEngine;

[Serializable] public class BlueprintRound { public string id; public int round; public string name; public string mechanic; public int items; public bool skipped; }
[Serializable] public class BlueprintLevel { public string id; public string name; public string theme; public string difficulty; public BlueprintRound[] rounds; }
[Serializable] public class BlueprintRoot { public string gameId; public string title; public string targetGrade; public int itemsPerRound; public BlueprintLevel[] levels; }
[Serializable] public class ContentItem { public string id; public string roundId; public string status; public string text; public string audio; public string picture; public string[] choices; public string correctChoice; public string[] segments; public string[] optionNotes; }
[Serializable] public class ContentRoot { public string contentStatus; public ContentItem[] items; }

public static class BlueprintDataLoader
{
    public static BlueprintRoot LoadBlueprint()
    {
        var asset = Resources.Load<TextAsset>("Blueprint/rounds");
        if (asset == null) { Debug.LogError("Missing Blueprint/rounds.json"); return new BlueprintRoot(); }
        return JsonUtility.FromJson<BlueprintRoot>(asset.text);
    }
    public static ContentRoot LoadContent()
    {
        var asset = Resources.Load<TextAsset>("Blueprint/content");
        if (asset == null) { Debug.LogError("Missing Blueprint/content.json"); return new ContentRoot { contentStatus = "PLACEHOLDER", items = Array.Empty<ContentItem>() }; }
        return JsonUtility.FromJson<ContentRoot>(asset.text);
    }
    public static ContentItem Find(ContentRoot root, string id)
    {
        if (root?.items == null) return null;
        foreach (var item in root.items) if (item.id == id) return item;
        return null;
    }
}
