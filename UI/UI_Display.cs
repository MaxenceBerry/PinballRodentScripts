using UnityEngine;
using TMPro;

public class UI_Display : MonoBehaviour
{
    public static UI_Display Instance { get; private set; }

    public TextMeshProUGUI txt_speed;
    public TextMeshProUGUI txt_Go_Btn;

    public TextMeshProUGUI txt_Stop_Btn;

    public GameObject PanelMenuExit;
    public GameObject PanelWhiteListStar;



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


    public void DisplayCurrentSpeed(float speed)
    {
        txt_speed.text = speed.ToString("F1");
    }

    public void DisplayMenuExit(bool display)
    {
        PanelWhiteListStar.SetActive(display);
        PanelMenuExit.SetActive(display);
    }

    public void RefreshGoStopText(bool isOnSavePoint)
    {
        if (isOnSavePoint)
        {
            txt_Go_Btn.text = "Exit Table";
        }
        else
        {
            txt_Go_Btn.text = "Go to Start";
        }
        txt_Stop_Btn.text = "Cancel";
    }
}
