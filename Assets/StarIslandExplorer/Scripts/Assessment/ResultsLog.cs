using System;
using System.Globalization;
using System.IO;
using UnityEngine;

/// <summary>
/// Saves one CSV per play session under persistentDataPath/results, one row per finished item.
/// Each row is written immediately, so a closed app keeps everything answered so far.
/// </summary>
public sealed class ResultsLog
{
    const string Header = "child_code,session,saved_at,item_id,content_status,choices,correct_first_try,correct_final,tries,first_try_ms,total_ms,hints,listens,wrong_taps";

    readonly string childCode;
    readonly string session = "session_" + DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
    string path;

    public ResultsLog(string childCode)
    {
        this.childCode = childCode;
    }

    public void Save(string itemId, string contentStatus, ItemAttempt attempt)
    {
        var row = string.Join(",", childCode, session,
            DateTime.Now.ToString("s", CultureInfo.InvariantCulture),
            itemId, contentStatus, attempt.ChoiceTrail,
            Cell(attempt.FirstCorrect), Cell(attempt.LastCorrect), attempt.Tries,
            Milliseconds(attempt.FirstTrySeconds), Milliseconds(attempt.ActiveSeconds),
            attempt.Hints, attempt.Listens, attempt.WrongTaps);
        try
        {
            if (path == null) Create();
            File.AppendAllText(path, row + "\n");
        }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
        {
            Debug.LogError("[StarIsland results] could not save " + itemId + ": " + e.Message);
        }
    }

    void Create()
    {
        var folder = Path.Combine(Application.persistentDataPath, "results");
        Directory.CreateDirectory(folder);
        path = Path.Combine(folder, childCode + "_" + session + ".csv");
        File.WriteAllText(path, Header + "\n");
        Debug.Log("[StarIsland results] saving to " + path);
    }

    static string Cell(bool? value) { return value.HasValue ? (value.Value ? "yes" : "no") : "unscored"; }
    static int Milliseconds(float seconds) { return Mathf.RoundToInt(seconds * 1000f); }
}
