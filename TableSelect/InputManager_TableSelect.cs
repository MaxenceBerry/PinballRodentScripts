using UnityEngine;
using UnityEngine.UI;

public class InputManager_TableSelect : MonoBehaviour
{
    [SerializeField] private Button Btn_Table1;
    [SerializeField] private Button Btn_Table2;
    [SerializeField] private Button Btn_Reset;
    
    public static InputManager_TableSelect Instance { get; private set; }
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
        Btn_Table1.onClick.AddListener(() => TableSelectManager.Instance.HandleGoToTable_1());
        Btn_Table2.onClick.AddListener(() => TableSelectManager.Instance.HandleGoToTable_2());
        Btn_Reset.onClick.AddListener(() => StarSaverSystem.RemoveListStarDataSaved());
    }
}
