using UnityEngine;

[CreateAssetMenu(fileName = "HealingItem", menuName = "Scriptable Objects/HealingItem")]
public class HealingItem : IslandInventoryItem
{
    [SerializeField] private int healAmt;
    //[SerializeField] private string targetTag = "";

    protected override void Use()
    {
        IslandInventory inventory = Object.FindFirstObjectByType<IslandInventory>();
        inventory.ModifyHP(healAmt);
    }
}
