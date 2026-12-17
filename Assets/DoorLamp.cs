using UnityEngine;

[RequireComponent(typeof(Light))]
public class DoorLamp : MonoBehaviour
{
    [SerializeField] private DoorMechanism door;
    [SerializeField, Min(0.05f)] private float blinkInterval = 0.25f;

    private Light bulb;
    private bool activated;
    private float blinkTime;

    private void Awake()
    {
        bulb = GetComponent<Light>();
        ResetLamp();
    }

    public void Activate()
    {
        activated = true;
        blinkTime = 0f;
        bulb.enabled = true;
    }

    public void ResetLamp()
    {
        activated = false;
        bulb.enabled = false;
    }

    private void Update()
    {
        if (!activated)
        {
            return;
        }

        if (door == null || !door.IsWaiting)
        {
            bulb.enabled = true;
            return;
        }

        blinkTime += Time.deltaTime;
        bulb.enabled = Mathf.Repeat(blinkTime, 2f * blinkInterval) < blinkInterval;
    }
}
