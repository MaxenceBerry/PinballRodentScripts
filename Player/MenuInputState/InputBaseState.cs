using UnityEngine;

public abstract class InputBaseState
{
    public abstract void EnterState();
    public abstract void UpdateState();
    public abstract void ExitState();
    public abstract void HandleGoStarted();
    public abstract void HandleStopStarted();
}
