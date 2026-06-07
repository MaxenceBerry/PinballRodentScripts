using UnityEngine;
using System;

public class StarState
{
    public string StarID { get; private set; }
    public string ChallengeTitle { get; private set; }
    public bool IsCollected { get; set; }


    // Constructeur
    public StarState(string id, string title, bool collected = false)
    {
        StarID = id;
        ChallengeTitle = title;
        IsCollected = collected;
    }
}
