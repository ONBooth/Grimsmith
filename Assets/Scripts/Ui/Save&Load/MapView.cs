using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapView : MonoBehaviour
{
    [Serializable]
    public class RoomAnchor
    {
        public string roomName;          // must match the room name used in ink / RoomTrigger
        public RectTransform anchor;     // where the marker snaps to (when not following the player)
        public Image highlight;          // optional, tinted when current/visited
    }

    [Header("References")]
    [SerializeField] InkStoryManager storyManager;
    [SerializeField] SaveSystem saveSystem;
    [SerializeField] Transform player;

    [Header("Map UI")]
    [SerializeField] GameObject mapPanel;           // used to know whether the map is open
    [SerializeField] TMP_Text roomLabel;
    [SerializeField] RectTransform mapArea;         // the map image
    [SerializeField] RectTransform playerMarker;    // child of mapArea, anchors/pivot at centre
    [SerializeField] List<RoomAnchor> rooms = new();

    [Header("Marker")]
    [Tooltip("ON: marker follows the real player position. OFF: marker snaps to the room's anchor.")]
    [SerializeField] bool markerFollowsPlayer = true;
    [Tooltip("World-space bounds (X,Z) that the map image covers.")]
    [SerializeField] Vector2 worldMin = new(-50, -50);
    [SerializeField] Vector2 worldMax = new(50, 50);

    void OnEnable()
    {
        if (storyManager != null) storyManager.RoomChanged += OnRoomChanged;
    }

    void OnDisable()
    {
        if (storyManager != null) storyManager.RoomChanged -= OnRoomChanged;
    }

    void Update()
    {
        // Keep the marker moving while the map is open
        if (mapPanel != null && mapPanel.activeSelf) UpdateMarker(saveSystem.Data.currentRoom);
    }

    void OnRoomChanged(string room) => Refresh();

    /// <summary>Redraws everything. PanelManager calls this when the map opens.</summary>
    public void Refresh()
    {
        string current = saveSystem.Data.currentRoom;

        if (roomLabel != null)
            roomLabel.text = string.IsNullOrEmpty(current) ? "Location unknown" : "You are in: " + current;

        foreach (var r in rooms)
        {
            if (r.highlight == null) continue;
            r.highlight.color =
                r.roomName == current ? Color.yellow :
                saveSystem.Data.visitedRooms.Contains(r.roomName) ? new Color(1, 1, 1, 0.6f) :
                                                                  new Color(1, 1, 1, 0.15f);
        }

        UpdateMarker(current);
    }

    void UpdateMarker(string current)
    {
        if (playerMarker == null) return;

        if (markerFollowsPlayer && player != null && mapArea != null)
        {
            float tx = Mathf.InverseLerp(worldMin.x, worldMax.x, player.position.x);
            float tz = Mathf.InverseLerp(worldMin.y, worldMax.y, player.position.z);
            playerMarker.anchoredPosition = new Vector2(
                (tx - 0.5f) * mapArea.rect.width,
                (tz - 0.5f) * mapArea.rect.height);
        }
        else
        {
            var room = rooms.Find(r => r.roomName == current);
            if (room != null && room.anchor != null)
                playerMarker.position = room.anchor.position;
        }
    }
}
