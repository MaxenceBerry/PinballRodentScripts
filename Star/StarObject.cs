using UnityEngine;

public class StarObject : MonoBehaviour
{
    [SerializeField]
    private string starID;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Guimauve"))
        {
            if (GameEvents.OnStarCollected != null)
            {
                GameEvents.OnStarCollected.Invoke(starID);
            }
            gameObject.SetActive(false);
        }
    }
}
