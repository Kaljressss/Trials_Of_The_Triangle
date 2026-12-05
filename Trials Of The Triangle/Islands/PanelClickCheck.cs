using UnityEngine;
using UnityEngine.EventSystems;

public class PanelClickCheck : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{

    public bool isClicked = false;

    public bool isHovering { get; private set; }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;
       
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
       
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Clicked");
       isClicked = true;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
