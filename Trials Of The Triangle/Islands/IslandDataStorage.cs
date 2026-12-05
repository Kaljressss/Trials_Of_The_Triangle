using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class IslandDataStorage : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] Vector2 playerLoc = Vector2.zero;

    bool[] availableMap;

    bool loadIsland = false;

    Vector2 artifactLoc;

    List<Vector2> statuePositions = new List<Vector2>();

    public void SaveIslandData()
    {
        MapDisabledDrawing map = GameObject.FindFirstObjectByType<MapDisabledDrawing>();
        if (map != null)
            availableMap = map.GetAvailableMap();
        else
            Debug.LogError("Map not loaded");

            playerLoc = GameObject.Find("Player").transform.position;
        loadIsland = true;

        artifactLoc = GameObject.Find("Artifact(Clone)").transform.position;

    }


    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "IslandScene" && loadIsland)
        {
            GameObject player = GameObject.Find("Player");
            if (player != null)
            {
                player.transform.position = playerLoc;
            }

            MapDisabledDrawing drawing = GameObject.FindFirstObjectByType<MapDisabledDrawing>();
            if (drawing != null)
            {
                drawing.SetAvailabkeMap(availableMap);
            }
            loadIsland = false;

            GameObject artifact = GameObject.Find("Artifact(Clone)");
            artifact.transform.position = artifactLoc;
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
