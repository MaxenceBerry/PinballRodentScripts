using UnityEngine;

public class InputOpenStopMenuState : InputBaseState
{
    public override void EnterState()
    {
        UI_Display.Instance.DisplayMenuExit(true);
        UI_Display.Instance.RefreshGoStopText(PinballManager.Instance.IsOnSavePoint);

    }
    public override void UpdateState()
    {
    }
    public override void ExitState()
    {
    }
    public override void HandleGoStarted()
    {
        if (PinballManager.Instance.IsOnSavePoint)
        {
            MenuManager.Instance.SwitchState(MenuManager.Instance.InputExitTableState);

        }
        else
        {
            MenuManager.Instance.SwitchState(MenuManager.Instance.InputGoToSavePointState);
        }


    }

    public override void HandleStopStarted()
    {
        MenuManager.Instance.SwitchState(MenuManager.Instance.InputNeutralState);
    }
}
