using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance { get; private set; }
    public InputBaseState CurrentState;
    public InputNeutralState InputNeutralState = new InputNeutralState();
    public InputGoActivationState InputGoActivationState = new InputGoActivationState();
    public InputOpenStopMenuState InputOpenStopMenuState = new InputOpenStopMenuState();
    public InputGoToSavePointState InputGoToSavePointState = new InputGoToSavePointState();
    public InputExitTableState InputExitTableState = new InputExitTableState();
    // private int LastFrameSwitched = -1;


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

    void Start()
    {
        CurrentState = InputNeutralState;
        CurrentState.EnterState();
    }
    void Update()
    {
        CurrentState.UpdateState();
    }

    public void SwitchState(InputBaseState newState)
    {
        if (newState == null) {
        DebugSimple.LogDev("Tentative de switch vers etat null: " + newState.ToString(), DebugSimple.FLAG_WARNING);

        return;
    }
        DebugSimple.LogDev("SwitchState to : " + newState.ToString(), DebugSimple.FLAG_INFO);
        CurrentState.ExitState();
        CurrentState = newState;
        CurrentState.EnterState();
    }

    public void HandleGoStarted()
    {
        DebugSimple.LogDev("On a clique sur GO", DebugSimple.FLAG_INFO);
        CurrentState.HandleGoStarted();
    }
    public void HandleStopStarted()
    {
        DebugSimple.LogDev("On a clique sur STOP", DebugSimple.FLAG_INFO);
        CurrentState.HandleStopStarted();
    }

}
