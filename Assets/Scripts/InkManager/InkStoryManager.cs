using TMPro;
using System;
using System.Text;
using Ink.Runtime;
using UnityEngine;
using UnityEngine.UI;

public class InkStoryManager : MonoBehaviour
{
    public static InkStoryManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] SaveSystem saveSystem;

    [Header("Ink")]
    [SerializeField] TextAsset inkJson;
    [SerializeField] string roomVariable = "current_room";   // ink VAR (optional). Tag "# room:xxx" also works.

    [Header("Story UI")]
    [SerializeField] TMP_Text storyText;
    [SerializeField] Transform choiceContainer;
    [SerializeField] Button choiceButtonPrefab;              // Button with a TMP_Text child

    /// <summary>Fired whenever the current room changes (or is restored from a save).</summary>
    public event Action<string> RoomChanged;

    Story story;

    public bool IsReady => story != null;
    public TextAsset InkJson => inkJson;
    public string CurrentRoom => saveSystem.Data.currentRoom;

    bool RoomVarExists =>
        story != null && !string.IsNullOrEmpty(roomVariable) &&
        story.variablesState.GlobalVariableExistsWithName(roomVariable);

    // ------------------------------------------------------------------ Lifecycle

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        story = new Story(inkJson.text);
        saveSystem.BuildNotebook();

        bool loaded = saveSystem.HasSave && saveSystem.LoadGame();

        if (loaded)
        {
            ShowLastHistory();
            ShowChoices();
            RoomChanged?.Invoke(CurrentRoom);
            saveSystem.Log("Loaded existing save.");
        }
        else
        {
            saveSystem.Log("New game started.");
            Continue();
            saveSystem.SaveGame();
        }
    }

    // ------------------------------------------------------------------ Used by SaveSystem

    public string GetStateJson() => story.state.ToJson();
    public string GetInkPath() => story.state.currentPathString ?? "(none)";
    public void LoadStateJson(string json) => story.state.LoadJson(json);

    // ------------------------------------------------------------------ Story flow

    void Continue()
    {
        var sb = new StringBuilder();

        while (story.canContinue)
        {
            string line = story.Continue().Trim();
            if (line.Length > 0)
            {
                saveSystem.AddHistory(line);
                sb.AppendLine(line);
            }

            foreach (var tag in story.currentTags)
                if (tag.StartsWith("room:")) SetRoom(tag.Substring(5).Trim());
        }

        if (RoomVarExists && story.variablesState[roomVariable] is string r && r.Length > 0)
            SetRoom(r);

        if (storyText != null) storyText.text = sb.ToString().TrimEnd();
        ShowChoices();

        if (!story.canContinue && story.currentChoices.Count == 0)
            saveSystem.Log("Story reached an end.");
    }

    void ShowChoices()
    {
        if (choiceContainer == null || choiceButtonPrefab == null) return;

        foreach (Transform child in choiceContainer) Destroy(child.gameObject);

        for (int i = 0; i < story.currentChoices.Count; i++)
        {
            int index = i;   // copy for the lambda
            var btn = Instantiate(choiceButtonPrefab, choiceContainer);
            var label = btn.GetComponentInChildren<TMP_Text>();
            if (label != null) label.text = story.currentChoices[i].text;
            btn.onClick.AddListener(() => OnChoiceClicked(index));
        }
    }

    /// <summary>Called by every choice button.</summary>
    public void OnChoiceClicked(int index)
    {
        saveSystem.Log($"Choice clicked: [{index}] {story.currentChoices[index].text}");

        story.ChooseChoiceIndex(index);
        Continue();
        saveSystem.SaveGame();   // save after EVERY button click
    }

    void ShowLastHistory()
    {
        var h = saveSystem.Data.history;
        if (storyText != null && h.Count > 0) storyText.text = h[h.Count - 1];
    }

    // ------------------------------------------------------------------ Rooms

    void SetRoom(string room)
    {
        if (string.IsNullOrEmpty(room)) return;

        bool changed = saveSystem.Data.currentRoom != room;
        saveSystem.Data.currentRoom = room;
        saveSystem.MarkVisited(room);

        // Keep the ink variable in sync so the story knows where the player is
        if (RoomVarExists && !(story.variablesState[roomVariable] is string cur && cur == room))
            story.variablesState[roomVariable] = room;

        if (changed)
        {
            saveSystem.Log($"Entered room: {room}");
            RoomChanged?.Invoke(room);
        }
    }

    /// <summary>Called by RoomTrigger when the player physically walks into a room.</summary>
    public void EnterRoom(string room)
    {
        if (CurrentRoom == room) return;
        SetRoom(room);
        saveSystem.SaveGame();
    }
}
