using UnityEngine;

public class ProgressHandler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] GameObject progressIndicatorPrefab;
    [SerializeField] float indicatorOffset;
    [SerializeField] RectTransform indicator;
    [SerializeField] GameObject pointerPrefab;
    GameObject pointer;

    [SerializeField] int winProgress = 0;
    const int PROGRESS_LIMIT = 4;

    public enum Side
    {
        ENEMY,
        PLAYER
    }

    public enum SideWon
    {
        NONE,
        ENEMY,
        PLAYER
    }

    public SideWon GetWinProgress() {
        if (winProgress <= -PROGRESS_LIMIT)
            return SideWon.ENEMY;
        else if (winProgress >= PROGRESS_LIMIT)
            return SideWon.PLAYER;
        return SideWon.NONE;
    }

    public void Damage(int amount, Side side)
    {
        if (side == Side.ENEMY)
        {
            winProgress -= amount;
        }
        else
            winProgress += amount;
    }


    void Start()
    {
        for (int i = -PROGRESS_LIMIT; i <= PROGRESS_LIMIT; ++i)
        {
            GameObject newIndicator = Instantiate(progressIndicatorPrefab);
            newIndicator.GetComponent<RectTransform>().SetParent(indicator);
            newIndicator.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, indicatorOffset * i);
        }
        pointer = Instantiate(pointerPrefab);
        pointer.GetComponent<RectTransform>().SetParent(indicator);
        pointer.GetComponent<RectTransform>().anchoredPosition = new Vector2(-40, winProgress * indicatorOffset);
    }

    // Update is called once per frame
    void Update()
    {
        winProgress = Mathf.Clamp(winProgress, -PROGRESS_LIMIT, PROGRESS_LIMIT);
        pointer.GetComponent<RectTransform>().anchoredPosition = new Vector2(-40, winProgress * indicatorOffset);
    }
}
