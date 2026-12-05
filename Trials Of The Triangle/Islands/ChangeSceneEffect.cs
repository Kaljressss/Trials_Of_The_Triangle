using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "IslandChangeScene", menuName = "Scriptable Objects/IslandChangeScene")]
public class ChangeSceneEffect : InteractEffect
{
    [SerializeField] string sceneName;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override bool Interact()
    {
        SceneManager.LoadScene(sceneName);
        return true;
    }
}
