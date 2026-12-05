using Unity.VisualScripting;
using UnityEngine;
//using Unity.

[CreateAssetMenu(fileName = "IslandPickupItem", menuName = "Scriptable Objects/IslandPickupItem")]
public class IslandPickupEffect : InteractEffect
{

    // [SerializeField] private Image

    [SerializeField] IslandInventoryItem item;
    string targetTag = "Inventory";

    public override bool Interact()
    {
        GameObject inv = GameObject.FindWithTag(targetTag);
        IslandInventory inventory = GameObject.FindFirstObjectByType<IslandInventory>();
        if (inventory != null)
        {
            return inventory.AddItem(item);

        }
        else
            return false;
    }
}
