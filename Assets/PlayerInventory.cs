using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField, Min(1)] private int capacity = 3;

    private readonly List<LootItem> items = new List<LootItem>();

    public int Count => items.Count;

    public bool TryAdd(LootItem item)
    {
        if (item == null || items.Count >= capacity)
        {
            return false;
        }

        items.Add(item);
        return true;
    }

    public void Unload(out int cabbage, out int repair)
    {
        cabbage = 0;
        repair = 0;

        foreach (LootItem item in items)
        {
            switch (item.Type)
            {
                case LootType.Cabbage:
                    cabbage += item.Value;
                    break;
                case LootType.RepairMaterial:
                    repair += item.Value;
                    break;
            }
        }

        items.Clear();
    }

    public int CountItems(LootType type)
    {
        int count = 0;

        foreach (LootItem item in items)
        {
            if (item.Type == type)
            {
                count++;
            }
        }

        return count;
    }
}
