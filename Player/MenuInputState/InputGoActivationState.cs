using UnityEngine;

public class InputGoActivationState : InputBaseState
{
    public override void EnterState()
    {
        MenuManager.Instance.SwitchState(MenuManager.Instance.InputNeutralState);
    }
    public override void UpdateState()
    {
    }
    public override void ExitState()
    {
    }
    public override void HandleGoStarted()
    {
    }

    public override void HandleStopStarted()
    {
    }
}
