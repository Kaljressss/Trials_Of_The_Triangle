using UnityEngine;

//[CreateAssetMenu(fileName = "IslandInventoryItem", menuName = "Scriptable Objects/IslandInventoryItem")]
public abstract class IslandInventoryItem : ScriptableObject
{
    public int consumeChances;
    public bool isConsumable;

    public IslandItemDetails details;

    public void UseItem()
    {
        Use();
        if (isConsumable)
        {
            //consumeChances--;
        }
    }
    protected abstract void Use();

    public bool IsDead()
    {
        //if (!isConsumable)
        //    return false;

        return (isConsumable);
    }
}
