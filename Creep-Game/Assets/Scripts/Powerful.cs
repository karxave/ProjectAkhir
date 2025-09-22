using UnityEngine;

public class Powerful : MonoBehaviour
{
    [SerializeField] private float powerDuration = 5f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Find all enemies and activate retreat
            Enemy[] enemies = FindObjectsOfType<Enemy>();
            foreach (Enemy enemy in enemies)
            {
                enemy.ActivateRetreat(powerDuration);
            }

            // Destroy the coin after pickup
            Destroy(gameObject);
        }
    }
}
