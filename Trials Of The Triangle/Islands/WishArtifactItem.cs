using UnityEngine;

[CreateAssetMenu(fileName = "WishArtifact", menuName = "Scriptable Objects/WishArtifact")]
public class WishArtifactItem : IslandInventoryItem
{

    //[SerializeField] private string targetTag = "";

    protected override void Use()
    {
        Drawing drawing = Object.FindFirstObjectByType<Drawing>(FindObjectsInactive.Include);
        drawing.gameObject.SetActive(!drawing.gameObject.activeSelf);
    }
}
