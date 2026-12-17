using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class DoorButton : MonoBehaviour
{
    [SerializeField] private SphereCollider playerCollider;
    [SerializeField] private UnityEvent onPressed = new UnityEvent();
    [SerializeField] private UnityEvent onReset = new UnityEvent();

    private bool playerNearby;
    private bool activated;

    private void OnTriggerEnter(Collider other)
    {
        if (other == playerCollider)
        {
            playerNearby = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other == playerCollider)
        {
            playerNearby = false;
        }
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (!playerNearby || keyboard == null || !keyboard.eKey.wasPressedThisFrame)
        {
            return;
        }

        activated = !activated;
        if (activated)
        {
            onPressed.Invoke();
        }
        else
        {
            onReset.Invoke();
        }
    }
}
