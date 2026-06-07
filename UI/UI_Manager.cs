using UnityEngine;

public class UI_Manager : MonoBehaviour
{
    
    public PinballManager PinballManager;
    public UI_Display UI_Display;

    void Update()
    {
        UI_Display.DisplayCurrentSpeed(PinballManager.GetV2_currentSpeedPinBallFloat());
    }
}
