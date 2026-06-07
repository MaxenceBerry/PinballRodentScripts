using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;



public class LevelStar_UI_Display : MonoBehaviour

{
    public static LevelStar_UI_Display Instance { get; private set; }
    [SerializeField]
    private List<TextMeshProUGUI> ListTextStar;
    [SerializeField]
    private List<Image> ListImageStar;
    private const string Pth_SpriteStarBlack = "UI/New_Star_Black";
    private const string Pth_SpriteStarGold = "UI/Star_Gold";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void InitStarList()
    {
        for (int i = 0; i < ListTextStar.Count; i++)
        {
            ListTextStar[i].GetComponentInChildren<TextMeshProUGUI>().text = "";
            ListImageStar[i].GetComponentInChildren<Image>().sprite
            = Resources.Load<Sprite>(Pth_SpriteStarBlack);
        }
    }
    public void RefreshStarList(Dictionary<string, StarState> levelStars)
    {
        if (levelStars.Count > ListTextStar.Count)
        {
            Debug.LogError("Pas assez d'emplacements UI pour afficher toutes les étoiles.");
            return;
        }
        else
        {
            int index = 0;
            foreach (var starEntry in levelStars)
            {
                StarState star = starEntry.Value;

                // Met à jour le titre du défi
                ListTextStar[index].text = star.ChallengeTitle;

                // Met à jour l'icône de l'étoile en fonction de son état
                string spritePath = star.IsCollected ? Pth_SpriteStarGold : Pth_SpriteStarBlack;
                ListImageStar[index].sprite
                = Resources.Load<Sprite>(spritePath);

                index++;
            }
        }
    }
}
