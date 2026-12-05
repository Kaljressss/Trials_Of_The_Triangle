using NUnit;
using UnityEngine;

public class DeleteTarotItems : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] MapSpawn spawner;


    IslandInventory inv;

    void Start()
    {
        inv = GameObject.FindAnyObjectByType<IslandInventory>();

    }

    // Update is called once per frame
    void Update()
    {
        if (inv != null)
        {
            if (spawner.artifact != null) return;

            if (inv.inventory.Count <= inv.selectedIndex || inv.inventory[inv.selectedIndex] == null) return;

            if (inv.inventory[inv.selectedIndex] is TarotCardItem or RandomTarotItem)
            {
                inv.inventory.RemoveAt(inv.selectedIndex);
            }
        }
    }
}
