using System.Collections.Generic;
using UnityEngine;

public class MapSpawn : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] LayerMask obstacleLayer;
    [SerializeField] GameObject artifactPrefab;

    [SerializeField] GameObject statueCardFightPrefab;
    [SerializeField] int numStatues;
    [SerializeField] float minDist;

    [SerializeField] float lenientRadius = 0.45f;

    public GameObject artifact = null;

    public bool statueSpawn = true;

    public readonly List<Transform> statueLocations = new List<Transform>();

    [SerializeField] Vector2 maxLoc;

    void SpawnObject()
    {
        Debug.Log(this.gameObject.name);
        if (GameObject.Find("Artifact(Clone)") == null)
        {
            GameObject spawnItem = Instantiate(artifactPrefab);

            artifact = spawnItem;
            Vector3 spawnPos = Vector3.zero;

            spawnPos.x = Random.Range(0f, 1f) - 0.5f;

            spawnPos.y = Random.Range(0f, 1f) - 0.5f;
            spawnPos *= maxLoc;
            int attempts = 0;
            do {
                attempts++;
                spawnPos.x = Random.Range(0f, 1f) - 0.5f;

                spawnPos.y = Random.Range(0f, 1f) - 0.5f;
                spawnPos *= maxLoc;
                Debug.Log($"Generating artifact {spawnPos.ToString()}");
            } while (attempts < 5 && Physics2D.OverlapCircle(spawnPos, lenientRadius, obstacleLayer));

            spawnItem.transform.position = spawnPos;
        }
    }

    void SpawnStatues()
    {
        for (int i = 0; i < numStatues; ++i)
        {
            GameObject newStatue = Instantiate(statueCardFightPrefab);

            Vector3 spawnPos = Vector3.zero;
            int attempts = 0;
            do {
                attempts++;
                spawnPos.x = Random.Range(0f, 1f) - 0.5f;

                spawnPos.y = Random.Range(0f, 1f) - 0.5f;
                spawnPos *= maxLoc;
                Debug.Log($"Generating position {spawnPos.ToString()}");
            } while (attempts < 5 && Physics2D.OverlapCircle(spawnPos, lenientRadius, obstacleLayer));

            newStatue.transform.position = spawnPos;

            statueLocations.Add(newStatue.transform);
        }
    }

    void Awake()
    {
        SpawnObject();
        if (statueSpawn)
            SpawnStatues();
    }

    private void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
