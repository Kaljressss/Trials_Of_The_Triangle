using UnityEngine;

[CreateAssetMenu(fileName = "TarotCard", menuName = "Scriptable Objects/TarotCard")]
public class TarotCardItem : IslandInventoryItem
{
    [SerializeField] SearchPrompt prompt;
    //[SerializeField] private string targetTag = "";

    protected override void Use()
    {
        MapDisabledDrawing triggerNarrow = Object.FindFirstObjectByType<MapDisabledDrawing>();
        if (triggerNarrow != null)
        {
            triggerNarrow.UpdateMap(prompt.InReq);
        }
    }

    public SearchPrompt GetSearchPrompt() {  return prompt; }
}
