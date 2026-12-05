using UnityEngine;
using UnityEngine.SceneManagement;


public class ChangeIslandScene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    [ContextMenu("Change to Island")]
    public void ChangeToIsland()
    {
        SceneManager.LoadScene("IslandScene");
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
