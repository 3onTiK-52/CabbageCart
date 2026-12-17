using UnityEngine;

public class Chest : MonoBehaviour
{
    [SerializeField] private LootItem item;
    public LootItem Item => item;

    public void SetItem(LootItem newItem)
    {
        item = newItem;
    }
    public void Open()
    {
        if (item == null)
        {
            Debug.LogError("Назначь предмет в поле Item у сундука.", this);
            return;
        }

        Debug.Log($"Сундук открыт. Предмет: {item.name}, ценность: {item.Value}.", this);
        Destroy(gameObject);
    }

    [SerializeField] private Animator lidAnimator;

    private static readonly int IsOpen = Animator.StringToHash("IsOpen");

    private bool isOpen;
    private bool itemTaken;

    public void Interact(PlayerInventory inventory)
    {
        isOpen = !isOpen;

        if (lidAnimator != null)
        {
            lidAnimator.SetBool(IsOpen, isOpen);
        }

        if (!isOpen || itemTaken || item == null)
        {
            return;
        }

        if (inventory.TryAdd(item))
        {
            itemTaken = true;
            Debug.Log($"Взято: {item.name}. Предметов в инвентаре: {inventory.Count}.", this);
        }
        else
        {
            Debug.Log("Инвентарь заполнен. Предмет остался в сундуке.", this);
        }
    }
}
