using UnityEngine;
using UnityEngine.SceneManagement;

public class TableSelectManager : MonoBehaviour
{
    public static TableSelectManager Instance { get; private set; }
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
    public void HandleGoToTable_1()
    {
        GoToTable(GameConstante.STR_NAME_SELECT_SCENE_TABLE_1);
    }

    public void HandleGoToTable_2()
    {
        GoToTable(GameConstante.STR_NAME_SELECT_SCENE_TABLE_2);
    }

    private void GoToTable(string tableSceneName)
    {
        SceneManager.LoadScene(tableSceneName);
    }
}

