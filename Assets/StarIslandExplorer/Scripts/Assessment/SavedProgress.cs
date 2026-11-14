using System.Globalization;
using UnityEngine;

/// <summary>
/// Where a child stopped, kept on the device per child code, so closing the app loses nothing:
/// entering the same code again skips the story and opens the map, and tapping the level continues
/// at the same round and item with the level's stars in the jar. Answers themselves are already in
/// the results CSV. Cleared once the child finishes the whole game.
/// </summary>
public sealed class SavedProgress
{
    const string KeyPrefix = "StarIsland_progress_";

    public int FinishedLevels;
    public bool LevelInProgress;
    public int Level, Round, Item;
    public int JarStars;

    public static SavedProgress Load(string childCode)
    {
        string saved = PlayerPrefs.GetString(KeyPrefix + childCode, "");
        var parts = saved.Split(',');
        if (parts.Length != 6) return null;
        var values = new int[6];
        for (int i = 0; i < 6; i++)
            if (!int.TryParse(parts[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out values[i])) return null;
        return new SavedProgress
        {
            FinishedLevels = values[0],
            LevelInProgress = values[1] == 1,
            Level = values[2],
            Round = values[3],
            Item = values[4],
            JarStars = values[5],
        };
    }

    public void Save(string childCode)
    {
        PlayerPrefs.SetString(KeyPrefix + childCode, string.Join(",",
            FinishedLevels, LevelInProgress ? 1 : 0, Level, Round, Item, JarStars));
        PlayerPrefs.Save(); // written now, so a closed or crashed app keeps it
    }

    public static void Clear(string childCode)
    {
        PlayerPrefs.DeleteKey(KeyPrefix + childCode);
        PlayerPrefs.Save();
    }
}
