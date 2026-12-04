using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class PanelManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] SaveSystem saveSystem;
    [SerializeField] MapView mapView;

    [Header("Panels")]
    [SerializeField] GameObject historyPanel;
    [SerializeField] GameObject glossaryPanel;
    [SerializeField] GameObject mapPanel;

    [Header("Text")]
    [SerializeField] TMP_Text historyText;
    [SerializeField] TMP_Text glossaryText;

    public bool AnyPanelOpen =>
        (historyPanel != null && historyPanel.activeSelf) ||
        (glossaryPanel != null && glossaryPanel.activeSelf) ||
        (mapPanel != null && mapPanel.activeSelf);

    void Start()
    {
        CloseAllPanels();
    }

    public void CloseAllPanels()
    {
        if (historyPanel) historyPanel.SetActive(false);
        if (glossaryPanel) glossaryPanel.SetActive(false);
        if (mapPanel) mapPanel.SetActive(false);
    }

    // ----- History: loads the saved history from disk, saves after
    public void ToggleHistory()
    {
        bool wasOpen = historyPanel.activeSelf;
        CloseAllPanels();
        if (wasOpen) return;                    // pressing again closes it

        saveSystem.RefreshHistoryFromDisk();
        historyText.text = string.Join("\n\n", saveSystem.Data.history);
        historyPanel.SetActive(true);
        saveSystem.SaveGame();
    }

    // ----- Glossary: stores every ink file in the notebook, then lists them
    public void ToggleGlossary()
    {
        bool wasOpen = glossaryPanel.activeSelf;
        CloseAllPanels();
        if (wasOpen) return;

        var names = saveSystem.GetNotebookNames();   // also (re)builds notebook.json
        glossaryText.text = names.Count == 0
            ? "(notebook is empty)"
            : string.Join("\n", names.ConvertAll(n => "• " + n));
        glossaryPanel.SetActive(true);
        saveSystem.SaveGame();
    }

    // ----- Map: player position + current room
    public void ToggleMap()
    {
        bool wasOpen = mapPanel.activeSelf;
        CloseAllPanels();
        if (wasOpen) return;

        mapPanel.SetActive(true);
        if (mapView != null) mapView.Refresh();
        saveSystem.SaveGame();
    }
}
