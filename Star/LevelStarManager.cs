using System.Collections.Generic;
using UnityEngine;

public class LevelStarManager : MonoBehaviour
{
    public string StarSaveFileName;
    [SerializeField] private StarListScriptable StarListScriptableForThisLevel;
    public Dictionary<string, StarState> LevelStars = new Dictionary<string, StarState>();

    void Awake()
    {
        LevelStar_UI_Display.Instance.InitStarList();
        ListStarDataSaved _listStarDataSaved = StarSaverSystem.LoadListStarDataSaved(this);
        Dictionary<string, bool> _savedStates = new Dictionary<string, bool>();

        if (_listStarDataSaved != null && _listStarDataSaved.SavedStars != null)
    {
        foreach (var entry in _listStarDataSaved.SavedStars)
        {
            if (!_savedStates.ContainsKey(entry.StarID))
                _savedStates.Add(entry.StarID, entry.IsCollected);
        }
    }
        if (StarListScriptableForThisLevel != null && StarListScriptableForThisLevel.Stars != null)
        {
            foreach (var starDef in StarListScriptableForThisLevel.Stars)
            {
                bool _isCollected = false;
                if (_savedStates.ContainsKey(starDef.StarID))
            {
                _isCollected = _savedStates[starDef.StarID];
            }
                AddStar(starDef.StarID, starDef.ChallengeTitle, _isCollected);
            }
        }

        LevelStar_UI_Display.Instance.RefreshStarList(LevelStars);

    }

    void OnEnable()
    {
        GameEvents.OnStarCollected += CollectStarHandler;
    }

    void OnDisable()
    {
        GameEvents.OnStarCollected -= CollectStarHandler;
    }

    public void CollectStarHandler(string starID)
    {
        if (!LevelStars.ContainsKey(starID))
        {
            Debug.LogError($"Étoile non trouvée: {starID}");
            return;
        }

        StarState star = LevelStars[starID];

        if (!star.IsCollected)
        {
            star.IsCollected = true;
            Debug.Log($"ÉTOILE GAGNÉE via ÉVÉNEMENT : {star.ChallengeTitle}");
            LevelStar_UI_Display.Instance.RefreshStarList(LevelStars);
            StarSaverSystem.SaveTheLevelStarManager(this);
        }
    }

    private void AddStar(string id, string title, bool isCollected = false)
    {
        if (!LevelStars.ContainsKey(id))
        {
            LevelStars.Add(id, new StarState(id, title, isCollected));
        }
    }
}
