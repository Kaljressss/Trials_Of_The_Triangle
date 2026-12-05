using UnityEngine;


[CreateAssetMenu(fileName = "RandomTarotItem", menuName = "Scriptable Objects/RandomTarotItem")]
public class RandomTarotItem : IslandInventoryItem
{
    [SerializeField] TarotEffectStorage prompts;
    //[SerializeField] private string targetTag = "";

    protected override void Use()
    {
        //IslandInventory inventory = Object.FindFirstObjectByType<IslandInventory>();
        //if (inventory != null)
        //{
        //    Debug.Log("Inventory woah");
        //    int randomIndex = Random.Range(0, prompts.promptList.Count - 1);
        //    inventory.AddItemToQueue(prompts.promptList[randomIndex]);
        //}

        TarotSelection selection = Object.FindFirstObjectByType<TarotSelection>(FindObjectsInactive.Include);
        if (selection != null)
        {
            TarotCardItem leftItem = prompts.promptList[Random.Range(0, prompts.promptList.Count)];
            Debug.Log(prompts.promptList.Count);
            selection.leftCard = leftItem;
            int randomIndex;
            do
            {
                randomIndex = Random.Range(0, prompts.promptList.Count);
            } while (prompts.promptList[randomIndex] == leftItem);
            selection.rightCard = prompts.promptList[randomIndex];
            selection.gameObject.SetActive(true);
        }
    }
}
