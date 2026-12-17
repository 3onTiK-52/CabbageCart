using UnityEngine;

public enum LootType
{
    Cabbage,
    RepairMaterial
}

[CreateAssetMenu(menuName = "Cabbage Cart/Loot Item")]
public class LootItem : ScriptableObject
{
    [SerializeField] private LootType type;
    [SerializeField, Min(1)] private int value = 1;

    public LootType Type => type;
    public int Value => value;
}
