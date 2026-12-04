using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Everything that is saved gets written here 
/// </summary>
[Serializable]
public class SaveData : MonoBehaviour
{
    
    public string storyState;        // full ink state: variables, current position, visit counts
    public string inkPath;           // readable "where in the ink tree", e.g. "kitchen.0"
    public string currentRoom;
    public Vector3 playerPosition;
    public Quaternion playerRotation = Quaternion.identity;
    public List<string> history = new();
    public List<string> visitedRooms = new();
    public string savedAt;
}

/// <summary>Everything that gets written to notebook.json.</summary>
[Serializable]
public class InkNotebookData
{
    public List<InkNotebookEntry> entries = new();
}

[Serializable]
public class InkNotebookEntry
{
    public string name;
    public string json;
}



