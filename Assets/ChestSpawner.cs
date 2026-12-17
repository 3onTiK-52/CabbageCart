using System.Collections.Generic;
using UnityEngine;

public class ChestSpawner : MonoBehaviour
{
    [SerializeField] private Chest chestPrefab;
    [SerializeField] private MerchantCart cart;
    [SerializeField] private Transform player;
    [SerializeField] private LootItem cabbage;
    [SerializeField] private LootItem repairKit;

    [SerializeField, Min(1)] private int minChests = 5;
    [SerializeField, Min(1)] private int maxChests = 8;
    [SerializeField] private Vector2Int gridSize = new Vector2Int(7, 5);
    [SerializeField, Min(2f)] private float spacing = 3.5f;
    [SerializeField, Min(0f)] private float playerClearance = 3f;
    [SerializeField, Min(0f)] private float cartClearance = 5f;

    private void Start()
    {
        if (chestPrefab == null || cart == null || player == null ||
            cabbage == null || cabbage.Type != LootType.Cabbage || cabbage.Value <= 0 ||
            repairKit == null || repairKit.Type != LootType.RepairMaterial || repairKit.Value <= 0)
        {
            Debug.LogError("Проверь префаб, игрока, тележку и предметы в Chest Spawner.", this);
            return;
        }

        List<Vector3> positions = GetSpawnPositions();
        int requiredCabbageChests = (cart.CabbageGoal - 1) / cabbage.Value + 1;
        int minimum = Mathf.Max(minChests, requiredCabbageChests + 1);
        int maximum = Mathf.Min(maxChests, positions.Count);

        if (minimum > maximum)
        {
            Debug.LogError(
                $"Нужно хотя бы {minimum} сундуков, доступно до {maximum}. " +
                "Проверь размер сетки, цель по капусте и лимит сундуков.",
                this);
            return;
        }

        int chestCount = Random.Range(minimum, maximum + 1);

        for (int i = 0; i < chestCount; i++)
        {
            int index = Random.Range(i, positions.Count);
            Vector3 position = positions[index];
            positions[index] = positions[i];
            positions[i] = position;

            LootItem item = i < requiredCabbageChests ? cabbage : repairKit;

            // Сначала выделяем капусту для победы и один ремкомплект.
            // Содержимое остальных сундуков выбираем случайно.
            if (i > requiredCabbageChests && Random.value < 0.5f)
            {
                item = cabbage;
            }

            Chest chest = Instantiate(chestPrefab, position, Quaternion.identity, transform);
            chest.SetItem(item);
        }
    }

    private List<Vector3> GetSpawnPositions()
    {
        var positions = new List<Vector3>();
        Vector3 center = transform.position;
        float jitter = spacing * 0.1f;

        for (int x = 0; x < gridSize.x; x++)
        {
            for (int z = 0; z < gridSize.y; z++)
            {
                float offsetX = (x - (gridSize.x - 1) * 0.5f) * spacing;
                float offsetZ = (z - (gridSize.y - 1) * 0.5f) * spacing;
                offsetX += Random.Range(-jitter, jitter);
                offsetZ += Random.Range(-jitter, jitter);

                Vector3 position = center + new Vector3(offsetX, 0f, offsetZ);

                if (IsNear(position, player.position, playerClearance) ||
                    IsNear(position, cart.transform.position, cartClearance))
                {
                    continue;
                }

                positions.Add(position);
            }
        }

        return positions;
    }

    private static bool IsNear(Vector3 position, Vector3 target, float radius)
    {
        var offset = new Vector2(position.x - target.x, position.z - target.z);
        return offset.sqrMagnitude < radius * radius;
    }
}
