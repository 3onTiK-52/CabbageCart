using UnityEngine;

public class RotateObject : MonoBehaviour
{
    [SerializeField] private Vector3 degreesPerSecond = new Vector3(0f, 45f, 0f);
    [SerializeField] private Transform lookTarget;

    private void Update()
    {
        if (lookTarget == null)
        {
            transform.Rotate(degreesPerSecond * Time.deltaTime, Space.Self);
        }
    }

    private void LateUpdate()
    {
        if (lookTarget != null)
        {
            transform.LookAt(lookTarget);
        }
    }
}
