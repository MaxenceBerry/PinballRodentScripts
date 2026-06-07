using UnityEditor;
using UnityEngine;

public class InputNeutralState : InputBaseState
{
    public override void EnterState()
    {
        // cacher le panel qui Go et Stop
        UI_Display.Instance.DisplayMenuExit(false);

    }
    public override void UpdateState()
    {
    }
    public override void ExitState()
    {
    }
    public override void HandleGoStarted()
    {
        MenuManager.Instance.SwitchState(MenuManager.Instance.InputGoActivationState);
    }

    public override void HandleStopStarted()
    {
        MenuManager.Instance.SwitchState(MenuManager.Instance.InputOpenStopMenuState);
    }
}
