using UnityEngine;
using UnityEngine.UI;

public class IslandSelectedItemDisplay : MonoBehaviour
{

    [SerializeField] Image itemSlot;
    [SerializeField] IslandInventory inventory;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventory = Object.FindFirstObjectByType<IslandInventory>();
    }

    // Update is called once per frame
    void Update()
    {
        if (inventory.GetItem(inventory.selectedIndex) == null)
        {
            itemSlot.sprite = null;
            return;
        }
        itemSlot.sprite = inventory.GetItem(inventory.selectedIndex).details.sprite;
    }
}
