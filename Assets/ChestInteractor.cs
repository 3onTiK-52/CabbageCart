using System.Collections.Generic;
using UnityEngine;

public class ChestInteractor : MonoBehaviour
{
    private readonly HashSet<Chest> nearbyChests = new HashSet<Chest>();

    private MerchantCart nearbyCart;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Chest chest))
        {
            nearbyChests.Add(chest);
        }

        if (other.TryGetComponent<MerchantCart>(out var cart))
        {
            nearbyCart = cart;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Chest chest))
        {
            nearbyChests.Remove(chest);
        }

        if (nearbyCart != null &&
    other.TryGetComponent<MerchantCart>(out var cart) &&
    cart == nearbyCart)
        {
            nearbyCart = null;
        }
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.E))
        {
            return;
        }

        TryGetComponent<PlayerInventory>(out var inventory);

        if (nearbyCart != null && inventory != null)
        {
            nearbyCart.Deliver(inventory);
            return;
        }

        Chest nearestChest = null;
        float nearestDistance = float.PositiveInfinity;

        foreach (Chest chest in nearbyChests)
        {
            if (chest == null)
            {
                continue;
            }

            float distance = Vector3.Distance(transform.position, chest.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestChest = chest;
            }
        }

        if (nearestChest == null)
        {
            return;
        }

        if (inventory != null)
        {
            nearestChest.Interact(inventory);
        }
        else
        {
            nearestChest.Open();
        }
    }
}
