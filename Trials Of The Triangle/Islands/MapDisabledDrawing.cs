using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MapDisabledDrawing : MonoBehaviour
{
    public List<SearchPrompt> prompts = new List<SearchPrompt>();
    public GameObject player;

    [SerializeField] private MapSpawn spawner;

    //[SerializeField] GameObject objectMarkerPrefab;

    public Transform artifact = null;

    // List<bool> promptsVisible = new List<bool>();

    private Texture2D tex;


    Byte[] tileData;

    bool[] availableMap;

    [SerializeField] IslandMap map;

    public static readonly List<int> DISABLED_BYTE_DATA = new List<int>{255, 128, 0, 0};
    public static readonly List<int> ENABLED_BYTE_DATA = new List<int> { 0, 0, 0, 0 };

    public void SetAvailabkeMap(bool[] map)
    {
        availableMap = map;
        UpdateByteMap();
        LoadTexture();
    }

    public bool[] GetAvailableMap() { return availableMap; }


    void ResetTileData()
    {
        for (int i = 0; i < tileData.Length; i++)
        {
            tileData[i] = 0;
        }
    }

    void LoadTexture()
    {
        tex.LoadRawTextureData(tileData);
        tex.Apply();
    }

    void ResetAvailableMap()
    {
        for (int i = 0; i < availableMap.Length; i++)
        {
            availableMap[i] = true;
        }
    }

    void UpdateByteMap()
    {
        Debug.Log(availableMap.Length);


        if (availableMap.Length * 4 != tileData.Length)
        {
            Debug.Log("availableMap not equal tileData length");
            return;
        }
        for (int i = 0; i < availableMap.Length; i++)
        {
           // Debug.Log("AvailMap" + i.ToString());
            if (availableMap[i])
            {
                for (int f = 0; f < 4; f++)
                {
                    tileData[(i * 4) + f] = (byte)ENABLED_BYTE_DATA[f];
                    //Debug.Log(i * 4 + f);

                }
            }
            else
            {
                for (int f = 0; f < 4; f++)
                {
                    tileData[(i * 4) + f] = (byte)DISABLED_BYTE_DATA[f];
                    //Debug.Log(i * 4 + f);
                }
            }
        }
    }

    public Vector2 PosToIndex(Vector3 pos, Vector2 tileSize)
    {
        return new Vector3((int)Math.Round(pos.x / tileSize.x, MidpointRounding.AwayFromZero), (int)Math.Round(pos.y / tileSize.x, MidpointRounding.AwayFromZero));
    }

    public void UpdateMap(Func<Vector2, Vector2, bool> inReq)
    {
        var returnVal = availableMap;

        Vector2 mapSize = map.AmtDivides();

        Vector2 middle = map.AmtDivides() * 0.5f;

        Vector2 artifIndex = PosToIndex(artifact.position, map.TileSize());

        bool artifInReq = inReq(artifIndex + middle, map.PlayerIndex() + middle);


        for (int y = 0; y < mapSize.y; y++)
        {
            for (int x = 0; x < mapSize.x; x++)
            {
                if (returnVal[(int)(y * mapSize.y + x)] == true)
                {
                    if (artifInReq)
                        returnVal[(int)(y * mapSize.y + x)] = inReq(new Vector2(x, y), map.PlayerIndex() + middle);
                    else
                        returnVal[(int)(y * mapSize.y + x)] = !inReq(new Vector2(x, y), map.PlayerIndex() + middle);
                }
            }
        }
        availableMap = returnVal;
        UpdateByteMap();
        LoadTexture();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {

        // Debug.Log(artifact);
        //map = GetComponent<IslandMap>();
        //artifact = GameObject.FindWithTag("Artifact").transform;
        availableMap = new bool[(int)(map.AmtDivides().x * map.AmtDivides().y)];
        ResetAvailableMap();
        
        tileData = new byte[(int)(map.AmtDivides().x * map.AmtDivides().y) * 4];

        tex = new Texture2D((int)map.AmtDivides().x, (int)map.AmtDivides().y, TextureFormat.ARGB32, false);
        tex.filterMode = FilterMode.Point;

        ResetTileData();
        LoadTexture();

        this.GetComponent<RawImage>().texture = tex;



    }

    // Update is called once per frame
    void Update()
    {

        if (artifact == null && spawner.artifact != null)
            artifact = spawner.artifact.transform;
        //if (InputSystem.actions["Test"].WasPressedThisFrame())
        //{
        //    UpdateMap(prompts[0].InReq);
        //}
        //if (InputSystem.actions["Test2"].WasPressedThisFrame())
        //{
        //    UpdateMap(prompts[1].InReq);
        //}
        //if (InputSystem.actions["Test3"].WasPressedThisFrame())
        //{
        //    UpdateMap(prompts[2].InReq);
        //}
    }
}
