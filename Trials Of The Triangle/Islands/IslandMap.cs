using NUnit.Framework;
using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class IslandMap : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] GameObject map;
    [SerializeField] Vector2 amtDivides;
    [SerializeField] Transform player;
    [SerializeField] RawImage mapDisplay;
    [SerializeField] Image playerSprite;

    [SerializeField] GameObject itemPrefab;
    [SerializeField] GameObject mapDividePrefab;

    [SerializeField] GameObject objectMarkerPrefab;
    [SerializeField] MapSpawn spawner;
    

    private Vector3 mapSize;
    private Vector3 mapUIGridSize;
    Vector2 tileSize;

    Vector2 playerIndex;

    public Vector2 AmtDivides() {  return amtDivides; }

   // byte DisplayTile

    public Vector2 TileSize() { return tileSize; }

    public Vector2 PlayerIndex() { return playerIndex; }

    void Update()
    {
        Vector2 playerPosMap = new Vector3((int) Math.Round(player.position.x / tileSize.x,MidpointRounding.AwayFromZero), (int) Math.Round(player.position.y / tileSize.x, MidpointRounding.AwayFromZero));

        playerIndex = playerPosMap;
        //Vector3 playerPosMap = new Vector3((int)Math.Round(player.position.x / tileSize.x), (int)Math.Round(player.position.y / tileSize.x), 0);
       // Vector3 playerPosMap = new Vector3((int)(player.position.x / tileSize.x), (int)(player.position.y / tileSize.y), 0);

        //Debug.Log(mapUIGridSize);

        playerPosMap.x = Mathf.Clamp(playerPosMap.x, -amtDivides.x * 0.5f + 0.5f, amtDivides.x * 0.5f - 0.5f);

        playerPosMap.y = Mathf.Clamp(playerPosMap.y, -amtDivides.y * 0.5f + 0.5f, amtDivides.y * 0.5f - 0.5f);

        //if (playerPosMap.x < -mapSize.x || playerPosMap.x >= mapSize.x || playerPosMap.y < -mapSize.y || playerPosMap.y >= mapSize.y)
        //    return;

        playerSprite.rectTransform.anchoredPosition = new Vector3(playerPosMap.x * mapUIGridSize.x, playerPosMap.y * mapUIGridSize.y, 0);


        //playerSprite.rectTransform.anchoredPosition = new Vector3(playerPosMap.x * mapUIGridSize.x + mapUIGridSize.x * 0.5f, playerPosMap.y * mapUIGridSize.y + mapUIGridSize.y * 0.5f, 0);
    }



    void Start()
    {
        tileSize = new Vector3(map.transform.localScale.x / amtDivides.x, map.transform.localScale.y / amtDivides.y);
        mapUIGridSize = new Vector3(mapDisplay.rectTransform.rect.width / amtDivides.x, mapDisplay.rectTransform.rect.height / amtDivides.y);

        mapSize = new Vector3(Mathf.FloorToInt(map.transform.localScale.x / tileSize.x), Mathf.FloorToInt(map.transform.localScale.y / tileSize.y), 0);

        for (int i = 0; i <= amtDivides.x; i++)
        {
            RawImage newDivide = Instantiate(mapDividePrefab).GetComponent<RawImage>();
            newDivide.rectTransform.SetParent(mapDisplay.rectTransform);
            newDivide.rectTransform.anchoredPosition = new Vector3(mapUIGridSize.x * (i - amtDivides.x * 0.5f), 0, 0);
            newDivide.rectTransform.sizeDelta = new Vector3(mapUIGridSize.x * 0.1f, mapDisplay.rectTransform.rect.height, 0);
        }
        for (int i = 0; i <= amtDivides.y; i++)
        {
            RawImage newDivide = Instantiate(mapDividePrefab).GetComponent<RawImage>();
            newDivide.rectTransform.SetParent(mapDisplay.rectTransform);
            newDivide.rectTransform.anchoredPosition = new Vector3(0, mapUIGridSize.x * (i - amtDivides.x * 0.5f), 0);
            newDivide.rectTransform.sizeDelta = new Vector3(mapDisplay.rectTransform.rect.width, mapUIGridSize.y * 0.1f, 0);
        }


        var statueLocations = spawner.statueLocations;
        for (int i = 0; i < statueLocations.Count; ++i)
        {
            var location = statueLocations[i];
            GameObject newMarker = Instantiate(objectMarkerPrefab);
            RectTransform rect = newMarker.GetComponent<RectTransform>();

            rect.SetParent(mapDisplay.rectTransform);

            Vector2 statueIndex;
            statueIndex = new Vector3((int)Math.Round(location.position.x / tileSize.x, MidpointRounding.AwayFromZero), (int)Math.Round(location.position.y / tileSize.x, MidpointRounding.AwayFromZero));

            statueIndex.x = Mathf.Clamp(statueIndex.x, -amtDivides.x * 0.5f + 0.5f, amtDivides.x * 0.5f - 0.5f);

            statueIndex.y = Mathf.Clamp(statueIndex.y, -amtDivides.y * 0.5f + 0.5f, amtDivides.y * 0.5f - 0.5f);

            rect.anchoredPosition = new Vector3(statueIndex.x * mapUIGridSize.x, statueIndex.y * mapUIGridSize.y, 0);

            rect.sizeDelta = new Vector2(tileSize.x, tileSize.y);
        }
    }


}

