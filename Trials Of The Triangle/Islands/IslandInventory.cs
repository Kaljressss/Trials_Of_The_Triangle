using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
public class IslandInventory : MonoBehaviour
{

    public int selectedIndex = 0;
    public const int MAX_SIZE = 3;

    const int MAX_HP = 20;
    int hp = MAX_HP;

   // public int selectedItem = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public List<IslandInventoryItem> inventory = new List<IslandInventoryItem>();

    public List<IslandInventoryItem> itemQueue = new List<IslandInventoryItem>();
    void Start()
    {
        
    }

    private void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
    }

    public void ModifyHP(int hp)
    {
        this.hp += hp;
    }

    public void AddItemToQueue(IslandInventoryItem item)
    {
        itemQueue.Add(item);
    }

    public void RemoveItem(IslandInventoryItem item)
    {
        inventory.Remove(item);
    }

    // Update is called once per frame
    void Update()
    {
        if (InputSystem.actions["ConsumeIslandItem"].WasPressedThisFrame())
        {
            if (selectedIndex < inventory.Count)
            {
                UseItem(selectedIndex);
                selectedIndex = Mathf.Clamp(selectedIndex, 0, inventory.Count);
            }

        }
    }

    void UseItem(int index)
    {
        inventory[index].UseItem();
        if (inventory[index].IsDead())
        {
            RemoveItem(inventory[index]);
        }

        foreach(var item in itemQueue)
        {
            inventory.Add(item);
        }
        itemQueue.Clear();
    }

    public IslandInventoryItem GetItem(int index)
    {
        if (inventory.Count <= 0) return null;
        Mathf.Clamp(index, 0, inventory.Count - 1);
        return inventory[index];
    }

    public IslandInventoryItem GetFirstItem(string typeName)
    {
        foreach (var item in inventory)
        {
            Debug.Log(item.GetType().ToString());
            if (item.GetType().ToString().Equals(typeName))
            {
                return item;
            }
        }
        return null;
    }

    public bool AddItem(IslandInventoryItem item)
    {
        if (inventory.Count >= MAX_SIZE)
        {
            return false;
        }
        inventory.Add(item);
        return true;
    }

    public void RemoveItem(string typeName)
    {
        foreach (var item in inventory)
        {
            if (item.GetType().ToString() == typeName)
            {
                inventory.Remove(item);
                break;
            }
        }
    }
   // public void RemoveItemByType(string typeName) { }
}
