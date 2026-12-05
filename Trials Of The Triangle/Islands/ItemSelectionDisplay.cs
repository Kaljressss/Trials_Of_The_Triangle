using UnityEngine;
using UnityEngine.UI;
public class ItemSelectionDisplay : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] private Image spriteDisplay;
    [SerializeField] private Sprite appleImg;
    [SerializeField] private Sprite lightningImg;
    [SerializeField] private Sprite tableImg;

    Drawing drawing;
    void Start()
    {
        drawing = GetComponent<Drawing>();
    }

    // Update is called once per frame
    void Update()
    {
        int selected = drawing.selectedIndex;
        if (selected == 0)
        {
            spriteDisplay.sprite = appleImg;
        }
        else if (selected == 1)
        {
            spriteDisplay.sprite = lightningImg;
        }
        else { spriteDisplay.sprite = tableImg; };
    }
}
