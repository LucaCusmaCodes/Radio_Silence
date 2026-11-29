
using UnityEngine;
using UnityEngine.InputSystem;

public class DestroyFoodOnE : MonoBehaviour
{
    private bool playerNearby = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.root.CompareTag("Player"))
        {
            playerNearby = true;
            Debug.Log("Player near food. Press E to collect.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.transform.root.CompareTag("Player"))
        {
            playerNearby = false;
            Debug.Log("Player left food.");
        }
    }

    private void Update()
    {
        if (playerNearby &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("E pressed! Food destroyed.");

            Destroy(gameObject);
        }
    }
}
