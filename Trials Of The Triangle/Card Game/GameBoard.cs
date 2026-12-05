using NUnit.Framework;
using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
public class GameBoard : MonoBehaviour
{
    [Serializable]
    struct PlayedCard<T> where T : PlayingCard
    {
        public T card;
        public RectTransform slot;
        public GameObject sacrificeMark;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] RectTransform[] playerMonsterSlots = new RectTransform[5];
    [SerializeField] RectTransform[] enemyMonsterSlots = new RectTransform[5];
    [SerializeField] PlayedCard<MonsterPlayingCard>[] playerMonsters = new PlayedCard<MonsterPlayingCard>[5];
    [SerializeField] PlayedCard<MonsterPlayingCard>[] enemyMonsters = new PlayedCard<MonsterPlayingCard>[5];


    [SerializeField] List<MonsterPlayingCard> playerGY = new List<MonsterPlayingCard>();

    

    [SerializeField] List<MonsterPlayingCard> enemyGY = new List<MonsterPlayingCard>();

    [SerializeField] GameObject sacrificeMark;

    [SerializeField] Transform fieldCard;

    [SerializeField] RectTransform playerSide;
    [SerializeField] RectTransform enemySide;


    [SerializeField] MonsterPlayingCard monsterPlayingCardPrefab;

    [SerializeField] RectTransform gyArea;

    const float gyDistance = 10f;
    [SerializeField] float gyMoveSpeed = 100f;

    public enum Side { ENEMY, PLAYER}


    // GameObject[] playerMonsterCards = new GameObject[5];

    public List<MonsterPlayingCard> GetPlayerMonsters()
    {
        var returnList = new List<MonsterPlayingCard>();
        foreach (var card in playerMonsters)
        {
            returnList.Add(card.card);
        }
        return returnList;
    }

    public List<MonsterPlayingCard> GetEnemyMonsters()
    {
        var returnList = new List<MonsterPlayingCard>();
        foreach (var card in enemyMonsters)
        {
            returnList.Add(card.card);
        }
        return returnList;
    }

    public RectTransform GetMonsterClickedSlot()
    {
        //RectTransform clickedSlot = null;
        foreach (RectTransform slot in playerMonsterSlots)
        {
            PanelClickCheck clickCheck = slot.GetComponent<PanelClickCheck>();
            if (clickCheck != null)
            {
                if (clickCheck.isClicked)
                    return slot;
            }
                
        }
        return null;
    }


    public void MarkForSacrifice(RectTransform slot)
    {
        for (int i = 0; i < playerMonsters.Length; i++)
        {
            if (playerMonsters[i].slot == slot && playerMonsters[i].card != null && playerMonsters[i].sacrificeMark == null)
            {
                GameObject sacMark = Instantiate(sacrificeMark);

                sacMark.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>());
                sacMark.GetComponent<RectTransform>().anchoredPosition = playerMonsters[i].slot.anchoredPosition + playerSide.anchoredPosition;

                playerMonsters[i].sacrificeMark = sacMark;

            }
        }
    }

    public void MarkForSacrifice(int index)
    {
        if (index < playerMonsters.Length && index >= 0)
        {
            if (playerMonsters[index].card != null && playerMonsters[index].sacrificeMark == null)
            {
                
                GameObject sacMark = Instantiate(sacrificeMark);
                
                sacMark.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>());
                sacMark.GetComponent<RectTransform>().anchoredPosition = playerMonsters[index].slot.anchoredPosition + playerSide.anchoredPosition;
                playerMonsters[index].sacrificeMark = sacMark; 
            }
        }
    }

    public void SacrificeMarked()
    {
        for (int i = 0; i < playerMonsters.Length; i++)
        {
            if (playerMonsters[i].sacrificeMark == null)
                continue;

            //playerGY.Add(playerMonsters[i].card);
            playerMonsters[i].card.gameObject.SetActive(false);
            // playerMonsters[i].card = null;
            DestroyMonster(playerMonsters[i].card, Side.PLAYER);
            Destroy(playerMonsters[i].sacrificeMark.gameObject);
            playerMonsters[i].sacrificeMark = null;
        }
    }

    public int GetNumMarked()
    {
        int amt = 0;
        foreach (var monster in playerMonsters)
        {
            if (monster.sacrificeMark != null)
                amt++;
        }
        return amt;
    }
    public void UnmarkSacrifices()
    {
        for (int i = 0; i < playerMonsters.Length; i++)
        {
            if (playerMonsters[i].sacrificeMark != null)
            {
                Destroy(playerMonsters[i].sacrificeMark.gameObject);
                playerMonsters[i].sacrificeMark = null;
            }
        }
            
    }

    public void SpawnEnemy(MonsterCard card, int index)
    {
        if (index >= enemyMonsters.Length || index < 0)
            return;
        MonsterPlayingCard newCard = Instantiate(monsterPlayingCardPrefab);
        newCard.card = card;
        enemyMonsters[index].card = newCard;
       // RectTransform rect = newCard.GetComponent<RectTransform>();
        //rect.SetParent(this.GetComponent<RectTransform>());
       // rect.anchoredPosition = enemyMonsters[index].slot.anchoredPosition;
        

    }

    public bool IsEnemyBoardEmpty()
    {
       // int amtEnemies = 0;
        foreach (PlayedCard<MonsterPlayingCard> card in enemyMonsters)
        {
            if (card.card != null)
                return false;
        }
        return true;
    }

    public RectTransform GetMonsterClicked(out int index)
    {
        for (int i = 0; i < playerMonsters.Length; ++i)
        {
            if (playerMonsters[i].card == null)
                continue;
            PanelClickCheck clickCheck = playerMonsters[i].card.GetComponent<PanelClickCheck>();
            if (clickCheck != null)
            {
                if (clickCheck.isClicked)
                {
                    index = i;
                    return playerMonsterSlots[i];
                }
            }
        }
        index = -1;
        return null;
    }

    public RectTransform GetMonsterClickedSlot(out int index)
    {
        //RectTransform clickedSlot = null;
        for (int i = 0; i < playerMonsterSlots.Length; ++i)
        {
            PanelClickCheck clickCheck = playerMonsterSlots[i].GetComponent<PanelClickCheck>();
            if (clickCheck != null)
            {
                if (clickCheck.isClicked)
                {
                    index = i;
                    return playerMonsterSlots[i];
                }
            }
        }
        index = -1;
        return null;
    }


    public void DestroyMonster(MonsterPlayingCard monster, Side side)
    {
        if (side == Side.PLAYER)
        {
            for (int i = 0; i < playerMonsters.Length; ++i)
            {
                if (playerMonsters[i].card == monster)
                {
                    playerGY.Add(monster);
                    playerMonsters[i].card = null;
                   // monster.gameObject.SetActive(false);
                }
            }
        }
        else
        {
            for (int i = 0; i < enemyMonsters.Length; ++i)
            {
                if (enemyMonsters[i].card == monster)
                {
                    enemyGY.Add(monster);
                    enemyMonsters[i].card = null;
                   // monster.gameObject.SetActive(false);
                }
            }
        }
    }

    public void MoveObjectToGY()
    {

        List<MonsterPlayingCard> playerMonsterToDie = new List<MonsterPlayingCard>();
        List<MonsterPlayingCard> enemyMonsterToDie = new List<MonsterPlayingCard>();
        foreach (MonsterPlayingCard monster in enemyGY)
        {
            if (!monster.gameObject.activeSelf)
                continue;
            RectTransform rectTransform = monster.GetComponent<RectTransform>();
            if ((rectTransform.anchoredPosition - gyArea.anchoredPosition).magnitude < gyDistance)
            {
              //  rectTransform.gameObject.SetActive(false);
                enemyMonsterToDie.Add(monster);
            }
            else
            {
                Vector2 dir = (gyArea.anchoredPosition - rectTransform.anchoredPosition).normalized;
                rectTransform.anchoredPosition += dir * gyMoveSpeed * Time.deltaTime;
            }
        }
        foreach (MonsterPlayingCard monster in playerGY)
        {
            if (!monster.gameObject.activeSelf)
                continue;
            RectTransform rectTransform = monster.GetComponent<RectTransform>();
            if ((rectTransform.anchoredPosition - gyArea.anchoredPosition).magnitude < gyDistance)
            {
                //rectTransform.gameObject.SetActive(false);
                playerMonsterToDie.Add(monster);
            }
            else
            {
                Vector2 dir = (gyArea.anchoredPosition - rectTransform.anchoredPosition).normalized;
                rectTransform.anchoredPosition += dir * gyMoveSpeed * Time.deltaTime;
            }
        }

        for (int i = 0; i < enemyMonsterToDie.Count; i++)
        {
            enemyGY.Remove(enemyMonsterToDie[i]);
            Destroy(enemyMonsterToDie[i].gameObject);
        }
        for (int i = 0; i < playerMonsterToDie.Count; i++)
        {
            playerGY.Remove(playerMonsterToDie[i]);
            Destroy(playerMonsterToDie[i].gameObject);
        }
    }


    public Vector2 GetHalfBoard()
    {
        Rect scale = this.GetComponent<RectTransform>().rect;
        return new Vector2(scale.width * 0.5f, scale.height * 0.5f);
    }

    public int NumPlayerMonsters()
    {
        int amt = 0;
        foreach (PlayedCard<MonsterPlayingCard> card in playerMonsters)
        {
            if (card.card != null)
            {
                amt++;
            }
        }
        return amt;
    }

    public void PlayPlayerMonsterCard(MonsterPlayingCard card, RectTransform location)
    {
        for (int i = 0; i < playerMonsters.Length; ++i)
        {
            if (playerMonsters[i].slot == location)
            {
                playerMonsters[i].card = card;
                card.EnterTrigger();
                break;
            }
        }
        
        //PlayedCard<MonsterPlayingCard> newCard = new PlayedCard<MonsterPlayingCard>();
        //newCard.card = card;
        //newCard.slot = location;
        //playerMonsters[Array.IndexOf(playerMonsterSlots, card)].card = card;
        

    }

    public void PlayPlayerMonsterCard(MonsterPlayingCard card, int index)
    {
        if (index >= playerMonsters.Length || index >= playerMonsterSlots.Length || index < 0)
            return;

        //PlayedCard<MonsterPlayingCard> newCard = new PlayedCard<MonsterPlayingCard>();
        //newCard.card = card;
        //newCard.slot = playerMonsterSlots[index];
        playerMonsters[index].card = card;


    }


    void Start()
    {
        for (int i = 0; i < playerMonsters.Length; i++)
        {
            playerMonsters[i].slot = playerMonsterSlots[i];
        }
        for (int i = 0; i < enemyMonsters.Length; i++)
        {
            enemyMonsters[i].slot = enemyMonsterSlots[i];
        }

        
    }

    // Update is called once per frame
    void Update()
    {
        RectTransform thisRect = this.GetComponent<RectTransform>();
        for (int i = 0; i < playerMonsters.Length; i++)
        {
            if (playerMonsters[i].card != null)
            {
                RectTransform rect = playerMonsters[i].card.GetComponent<RectTransform>();
                rect.SetParent(thisRect);
                rect.anchoredPosition = playerSide.anchoredPosition + playerMonsters[i].slot.anchoredPosition;
            }
            if (enemyMonsters[i].card != null)
            {
                RectTransform rect = enemyMonsters[i].card.GetComponent<RectTransform>();
                rect.SetParent(thisRect);
                rect.anchoredPosition = enemySide.anchoredPosition + enemyMonsters[i].slot.anchoredPosition;

            }

            MoveObjectToGY();
            //for (int i = 0; i < playerMonsters.Length; i++)
            //{
            //    if (playerMonsters[i] == null)
            //    {
            //        playerMonsterSlots[i].sprite = null;
            //        continue;
            //    }
            //    playerMonsterSlots[i].sprite = playerMonsters[i].cardImg;
            //}
        }
    }

    private void LateUpdate()
    {
        foreach (RectTransform slot in playerMonsterSlots)
        {
            PanelClickCheck clickCheck = slot.GetComponent<PanelClickCheck>();
            if (clickCheck != null)
            {
                clickCheck.isClicked = false;
            }
        }
        foreach (PlayedCard<MonsterPlayingCard> card in playerMonsters)
        {
            if (card.card == null)
                continue;
            
            PanelClickCheck clickCheck = card.card.GetComponent<PanelClickCheck>();
            if (clickCheck != null)
            {
                clickCheck.isClicked = false;
            }
            


        }
    }
}
