using System.Collections;
using UnityEngine;

public class DoorMechanism : MonoBehaviour
{
    [SerializeField, Min(0f)] private float delay = 3f;
    [SerializeField, Min(0.05f)] private float turnDuration = 0.5f;
    [SerializeField] private float openAngle = 90f;

    private Quaternion closedRotation;
    private Coroutine motion;

    public bool IsWaiting { get; private set; }

    private void Awake()
    {
        closedRotation = transform.localRotation;
    }

    public void BeginOpening()
    {
        StopMotion();
        IsWaiting = true;
        motion = StartCoroutine(OpenAfterDelay());
    }

    public void ResetDoor()
    {
        StopMotion();
        IsWaiting = false;
        motion = StartCoroutine(CloseDoor());
    }

    private void StopMotion()
    {
        if (motion != null)
        {
            StopCoroutine(motion);
            motion = null;
        }
    }

    private IEnumerator OpenAfterDelay()
    {
        yield return new WaitForSeconds(delay);
        IsWaiting = false;

        Quaternion openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
        yield return RotateTo(openRotation);
        motion = null;
    }

    private IEnumerator CloseDoor()
    {
        yield return RotateTo(closedRotation);
        motion = null;
    }

    private IEnumerator RotateTo(Quaternion target)
    {
        Quaternion start = transform.localRotation;
        float elapsed = 0f;

        while (elapsed < turnDuration)
        {
            elapsed += Time.deltaTime;
            transform.localRotation = Quaternion.Slerp(start, target, elapsed / turnDuration);
            yield return null;
        }

        transform.localRotation = target;
    }
}
