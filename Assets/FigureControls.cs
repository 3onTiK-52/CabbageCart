using UnityEngine;

public class FigureControls : MonoBehaviour
{
    [SerializeField] private Camera gameCamera;
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float cameraSpeed = 4f;
    [SerializeField] private Vector3 cameraOffset = new Vector3(0f, 4f, -9f);

    private void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(horizontal, 0f, vertical);
        direction = Vector3.ClampMagnitude(direction, 1f);

        transform.position += direction * moveSpeed * Time.deltaTime;
    }

    private void LateUpdate()
    {
        if (gameCamera == null)
        {
            return;
        }

        float side = (Input.GetKey(KeyCode.RightArrow) ? 1f : 0f)
                   - (Input.GetKey(KeyCode.LeftArrow) ? 1f : 0f);
        float depth = (Input.GetKey(KeyCode.UpArrow) ? 1f : 0f)
                    - (Input.GetKey(KeyCode.DownArrow) ? 1f : 0f);

        cameraOffset += new Vector3(side, 0f, depth) * cameraSpeed * Time.deltaTime;
        cameraOffset.z = Mathf.Clamp(cameraOffset.z, -14f, -3f);

        gameCamera.transform.position = transform.position + cameraOffset;
    }
}
