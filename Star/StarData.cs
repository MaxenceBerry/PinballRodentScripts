using UnityEngine;
using System;

[Serializable]
public class StarData
{
    public string StarID;
    public string ChallengeTitle;

    // Constructeur
    public StarData(string id, string title)
    {
        StarID = id;
        ChallengeTitle = title;
    }
}
