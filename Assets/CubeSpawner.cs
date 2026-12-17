using UnityEngine;

public class CubeSpawner : MonoBehaviour
{
    [SerializeField] private GameObject cubePrefab;
    [SerializeField, Min(0)] private int count = 5;
    [SerializeField, Min(0f)] private float spawnWidth = 8f;
    [SerializeField, Min(0f)] private float spawnDepth = 6f;

    private void Start()
    {
        if (cubePrefab == null)
        {
            Debug.LogError("Assign the Cube prefab in the Inspector.", this);
            return;
        }

        GameObject[] cubes = new GameObject[count];

        for (int i = 0; i < count; i++)
        {
            float x = Random.Range(-spawnWidth / 2f, spawnWidth / 2f);
            float z = Random.Range(-spawnDepth / 2f, spawnDepth / 2f);
            Vector3 position = transform.position + new Vector3(x, 0f, z);

            cubes[i] = Instantiate(cubePrefab, position, Quaternion.identity, transform);
        }

        for (int i = 0; i < cubes.Length; i++)
        {
            cubes[i].GetComponent<CubeLogger>().WriteLog(i);
        }
    }
}