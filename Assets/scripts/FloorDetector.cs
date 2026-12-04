using UnityEngine;

public class FloorDetector : MonoBehaviour
{
    public BadmintonGame gameManager;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Floor") && gameManager != null)
        {
            gameManager.TriggerGameOver();
        }
    }
}
