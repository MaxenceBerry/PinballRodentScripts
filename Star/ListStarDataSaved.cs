using UnityEngine;
using System.Collections.Generic;
using System;

[Serializable]
public class StarSaveEntry
{
    public string StarID;
    public bool IsCollected;
    public StarSaveEntry(StarState state)
    {
        StarID = state.StarID;
        IsCollected = state.IsCollected;
    }
}

[Serializable]
public class ListStarDataSaved
{
    public List<StarSaveEntry> SavedStars = new List<StarSaveEntry>();

    public ListStarDataSaved(LevelStarManager levelStarManager)
    {
        foreach (var starValue in levelStarManager.LevelStars){
            SavedStars.Add(new StarSaveEntry(starValue.Value));
        }
    }
}
