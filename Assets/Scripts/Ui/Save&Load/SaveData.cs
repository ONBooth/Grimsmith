using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Everything that is saved gets written here 
/// </summary>
public class SaveData : MonoBehaviour
{
    public string StoryProgress;
    public String inkPath;
    public string currentRoom;
    public Vector3 PlayerPosition;
    public Quaternion PlayerRotation = Quaternion.identity;
    public List<GameObject> Rooms;
    public List<string> history = new();
    public List<string> visitedRooms = new();
    public string saveLast;
}

/// <summary> everything gets written to a notebok.json.
///
[Serializable]
public class NotebookData
{
    public List<NotebookEntry> entries = new();
}

[Serializable]
public class NotebookEntry
{
    public string name;
    public string json;
}