
using UnityEngine;

public class FinishLine : MonoBehaviour
{
    public GameTimer gameTimer;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameTimer.FinishGame();
        }
    }
}
