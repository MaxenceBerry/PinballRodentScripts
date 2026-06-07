using UnityEngine;
using UnityEngine.SceneManagement;


public class InputExitTableState : InputBaseState
{
    public override void EnterState()
    {
        SceneManager.LoadScene(GameConstante.STR_NAME_SELECT_SCENE_MAIN_MENU);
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
