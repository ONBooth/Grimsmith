using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

/// <summary>
/// Owns all files on disk:
///   save.json     - restorable game state
///   log.txt       - running human-readable log
///   notebook.json - every ink file stored for the glossary
/// Talks to InkStoryManager (for the ink state) and the player Transform.
/// </summary>
public class SaveSystem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] InkStoryManager storyManager;
    [SerializeField] Transform player;

    [Header("Notebook")]
    [SerializeField] TextAsset[] allInkFiles;   // every ink .json you want stored (main story is added automatically)

    /// <summary>The live save data. Other scripts read/write this.</summary>
    public SaveData Data { get; private set; } = new();

    string SavePath => Path.Combine(Application.persistentDataPath, "save.json");
    string NotebookPath => Path.Combine(Application.persistentDataPath, "notebook.json");
    string LogPath => Path.Combine(Application.persistentDataPath, "log.txt");

    public bool HasSave => File.Exists(SavePath);

    void OnApplicationQuit() => SaveGame();
    void OnApplicationPause(bool paused) { if (paused) SaveGame(); }

    // ------------------------------------------------------------------ Data helpers

    public void AddHistory(string line) => Data.history.Add(line);

    public void MarkVisited(string room)
    {
        if (!Data.visitedRooms.Contains(room)) Data.visitedRooms.Add(room);
    }

    // ------------------------------------------------------------------ Save

    public void SaveGame()
    {
        if (storyManager == null || !storyManager.IsReady) return;

        Data.storyState = storyManager.GetStateJson();
        Data.inkPath = storyManager.GetInkPath();
        Data.savedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        if (player != null)
        {
            Data.playerPosition = player.position;
            Data.playerRotation = player.rotation;
        }

        try
        {
            File.WriteAllText(SavePath, JsonUtility.ToJson(Data, true));
            WriteSnapshotToLog();
        }
        catch (Exception e)
        {
            Debug.LogError("Save failed: " + e.Message);
        }
    }

    // ------------------------------------------------------------------ Load

    /// <summary>Loads save.json, restores the ink state and player. Returns false if nothing was loaded.</summary>
    public bool LoadGame()
    {
        if (!HasSave) return false;

        try
        {
            Data = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath)) ?? new SaveData();
        }
        catch (Exception e)
        {
            Debug.LogError("Load failed, starting fresh: " + e.Message);
            Data = new SaveData();
            return false;
        }

        if (!string.IsNullOrEmpty(Data.storyState))
            storyManager.LoadStateJson(Data.storyState);

        if (player != null)
        {
            var cc = player.GetComponent<CharacterController>();
            if (cc) cc.enabled = false;                 // otherwise it overrides the teleport
            player.SetPositionAndRotation(Data.playerPosition, Data.playerRotation);
            if (cc) cc.enabled = true;
        }

        return true;
    }

    /// <summary>Re-reads ONLY the history lines from disk (no story rewind, no teleport).</summary>
    public void RefreshHistoryFromDisk()
    {
        if (!HasSave) return;
        try
        {
            var onDisk = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
            if (onDisk?.history != null && onDisk.history.Count >= Data.history.Count)
                Data.history = onDisk.history;
        }
        catch (Exception e)
        {
            Debug.LogWarning("Could not refresh history: " + e.Message);
        }
    }

    /// <summary>Hook to a "New Game" button. Next launch starts fresh.</summary>
    public void DeleteSave()
    {
        if (File.Exists(SavePath)) File.Delete(SavePath);
        Log("Save deleted.");
    }

    // ------------------------------------------------------------------ Notebook

    public void BuildNotebook()
    {
        InkNotebookData nb = File.Exists(NotebookPath)
            ? JsonUtility.FromJson<InkNotebookData>(File.ReadAllText(NotebookPath)) ?? new InkNotebookData()
            : new InkNotebookData();

        var files = new List<TextAsset>();
        if (storyManager != null && storyManager.InkJson != null) files.Add(storyManager.InkJson);
        if (allInkFiles != null) files.AddRange(allInkFiles);

        foreach (var f in files)
        {
            if (f == null) continue;
            var existing = nb.entries.Find(e => e.name == f.name);
            if (existing == null) nb.entries.Add(new InkNotebookEntry { name = f.name, json = f.text });
            else existing.json = f.text;                // keep stored copy current
        }

        File.WriteAllText(NotebookPath, JsonUtility.ToJson(nb, true));
    }

    public List<string> GetNotebookNames()
    {
        BuildNotebook();
        var nb = JsonUtility.FromJson<InkNotebookData>(File.ReadAllText(NotebookPath));
        return nb.entries.ConvertAll(e => e.name);
    }

    // ------------------------------------------------------------------ Log

    /// <summary>Appends one timestamped line to log.txt.</summary>
    public void Log(string message)
    {
        try
        {
            File.AppendAllText(LogPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}\n");
        }
        catch (Exception e)
        {
            Debug.LogWarning("Log write failed: " + e.Message);
        }
    }

    void WriteSnapshotToLog()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"===== SAVE @ {Data.savedAt} =====");
        sb.AppendLine($"Room:           {Data.currentRoom}");
        sb.AppendLine($"Position:       {Data.playerPosition}");
        sb.AppendLine($"Rotation:       {Data.playerRotation.eulerAngles}");
        sb.AppendLine($"Ink path:       {Data.inkPath}");
        sb.AppendLine($"Visited rooms:  {string.Join(", ", Data.visitedRooms)}");
        sb.AppendLine($"History lines:  {Data.history.Count}");
        if (Data.history.Count > 0)
            sb.AppendLine($"Last line:      {Data.history[Data.history.Count - 1]}");
        sb.AppendLine("Ink state JSON:");
        sb.AppendLine(Data.storyState);
        sb.AppendLine();
        File.AppendAllText(LogPath, sb.ToString());
    }
}