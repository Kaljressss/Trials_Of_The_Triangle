using UnityEngine;
using UnityEngine.InputSystem;
public class WishArtifactHandler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] Drawing canvas;
    [SerializeField] IslandInventory inventory;
    [SerializeField] PlayerInventory playerInventory;
    [SerializeField] MonsterCardList cardList;

    PersistentData data;
    void Start()
    {
        inventory = GameObject.FindFirstObjectByType<IslandInventory>();
        playerInventory = GameObject.FindFirstObjectByType<PlayerInventory>();
        data = GameObject.FindFirstObjectByType<PersistentData>();
    }

    // Update is called once per frame
    void Update()
    {


        if (InputSystem.actions["SubmitCanvas"].WasPressedThisFrame() && inventory.GetFirstItem("WishArtifactItem") != null)
        {
            //add ltr
            if (canvas.gameObject.activeSelf)
            {
                if (canvas.selectedIndex == 0)
                {
                    for (int i = 0; i < 5; ++i)
                        GameObject.FindAnyObjectByType<CardDeck>().AddCardToDeck(cardList.GetRandomCard());
                }
                if (data != null)
                {
                    if (canvas.selectedIndex == 1)
                    {
                        data.gasCanCount += 5;
                    }
                    if (canvas.selectedIndex == 2)
                    {
                        data.plankCount += 5;
                    }
                }
                canvas.gameObject.SetActive(false);
                inventory.RemoveItem("WishArtifactItem");
            }
        }
    }
}
