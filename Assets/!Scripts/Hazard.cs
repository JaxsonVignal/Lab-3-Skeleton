// Gives access to MonoBehaviour and Collider
using UnityEngine;

// Sends the player back to the start when they touch this trigger
public class Hazard : MonoBehaviour
{
    // Runs once when something enters this trigger
    private void OnTriggerEnter(Collider other)
    {
        // Only the player respawns
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerController>().Respawn();
        }
    }
}