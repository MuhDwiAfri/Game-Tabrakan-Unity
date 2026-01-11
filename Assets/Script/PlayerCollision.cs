using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bus"))
        {
            // 1. Stop bus
            other.GetComponent<BusRun>().HentikanBus();

            // 2. Game Over
            GameManager.Instance.GameOver();
        }
    }
}
