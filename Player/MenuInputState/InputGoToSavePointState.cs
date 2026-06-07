using UnityEngine;

public class InputGoToSavePointState : InputBaseState
{
    public override void EnterState()
    {
        Debug.Log("On a bien reset la bille");
        PinballManager.Instance.ResetPinball();
        Debug.Log("et là on va dans le neutral");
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
