using UnityEngine;

public class PinballAreaCollision : MonoBehaviour
{
    public bool IsTouchingSavePoint { get; private set; }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("SavePoint"))
        {
            PinballManager.Instance.IsOnSavePoint = true;
            Debug.Log("Dans le SavePoint");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("SavePoint"))
        {
            PinballManager.Instance.IsOnSavePoint = false;
            Debug.Log("Sorti du SavePoint");
        }
    }
}
