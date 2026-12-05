using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]

public class PlayingCard : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public int cost { get; protected set; }

    public void SetRaycastTarget(bool raycastTarget)
    {
        CanvasGroup cardGroup = GetComponent<CanvasGroup>();
        if (cardGroup != null)
        {
            cardGroup.blocksRaycasts = raycastTarget;
        }
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
