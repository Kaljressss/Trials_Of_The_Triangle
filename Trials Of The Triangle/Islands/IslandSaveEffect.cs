using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "IslandSaveEffect", menuName = "Scriptable Objects/IslandSaveEffect")]
public class IslandSaveEffect : InteractEffect
{
   // [SerializeField] string sceneName;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override bool Interact()
    {
        GameObject.FindFirstObjectByType<IslandDataStorage>().SaveIslandData();
        return true;
    }
}
