using UnityEngine;

public class WinManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] GameObject winScreen;
    [SerializeField] GameObject loseScreen;

    [SerializeField] IslandInventoryItem winReward;

    [SerializeField] ProgressHandler progressHandler;

    bool rewardGiven = false;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (progressHandler == null) return;

        ProgressHandler.SideWon sideWon = progressHandler.GetWinProgress();

        if (sideWon == ProgressHandler.SideWon.ENEMY)
        {
            winScreen.SetActive(false);
            loseScreen.SetActive(true);


        }
        if (sideWon == ProgressHandler.SideWon.PLAYER)
        {
            winScreen.SetActive(true);
            loseScreen.SetActive(false);

            if (!rewardGiven)
            {

                IslandInventory inventory = GameObject.FindFirstObjectByType<IslandInventory>();
                inventory.AddItem(winReward);
                rewardGiven = true;
            }
        }


    }
}
