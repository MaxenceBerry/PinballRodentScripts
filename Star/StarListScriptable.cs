using UnityEngine;
using System.Collections.Generic;
[CreateAssetMenu(fileName = "LevelStarList", menuName = "Star/Level Star List")]
public class StarListScriptable : ScriptableObject
{
    public List<StarData> Stars;
}
