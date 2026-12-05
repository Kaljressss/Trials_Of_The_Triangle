using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class PlayerTurnHandler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] CardDeck playerDeck;
    [SerializeField] MonsterCard resourceMonster;


    [SerializeField] MonsterPlayingCard monsterCardPrefab;


    [SerializeField] GameBoard gameBoard;

    [SerializeField] RectTransform playerSide;

 //   [SerializeField] List<Card> playerHand = new List<Card>();

    [SerializeField] RectTransform playerHandArea;
    [SerializeField] int startingHandSize = 5;

    List<PlayingCard> handCardDisplay = new List<PlayingCard>();

    PlayingCard selectedCard = null;
    bool playingCard = false;

    bool drawable = true;


    public void EnableDraw() { drawable = true; }


    [Serializable]
    public enum DeckType
    {
        RESOURCE,
        BASE
    }

    public void LimitDraw(DeckType deckType)
    {
        if (!drawable)
        {
            ErrorMsg msg = GameObject.FindFirstObjectByType<ErrorMsg>();
            if (msg != null)
            {
                msg.SetText("Unable to draw now");
            }
            return;
        }
        DrawCard(deckType);
        drawable = false;
    }

    public void LimitDrawResource() => LimitDraw(DeckType.RESOURCE);
    public void LimitDrawBase() => LimitDraw(DeckType.BASE);




    void UpdateHandCardPos()
    {
        for (int i = 0; i < handCardDisplay.Count; i++)
        {
            handCardDisplay[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(i * handCardDisplay[i].GetComponent<RectTransform>().rect.width * 1.2f, 0);
        }
    }

    public void StartHand()
    {
        for (int i = 0; i < startingHandSize; ++i)
        {
            DrawCard();
        }
    }

    void ChooseCard()
    {
        PanelClickCheck clickCheck;
        foreach (PlayingCard card in handCardDisplay)
        {
            clickCheck = card.GetComponent<PanelClickCheck>();
            if (clickCheck != null)
            {
                if (clickCheck.isClicked)
                {
                    clickCheck.isClicked = false;

                    selectedCard = card;
                    UpdateHandCardPos();
                }
            }
        }
    }

    void Start()
    {

        playerDeck = GameObject.FindFirstObjectByType<CardDeck>();
        StartHand();   
        DrawCard(DeckType.RESOURCE);
    }

    void UnselectCard()
    {

       


        if (gameBoard.GetNumMarked() > 0)
            gameBoard.UnmarkSacrifices();
        playingCard = false;
        selectedCard.GetComponent<RectTransform>().SetParent(playerHandArea);
        selectedCard.SetRaycastTarget(true);
        selectedCard = null;

        
        UpdateHandCardPos();
    }

    // Update is called once per frame
    void Update()
    {
        ChooseCard();

        foreach (PlayingCard card in handCardDisplay)
        {
            if (card != selectedCard && selectedCard != null)
            {
                card.gameObject.SetActive(false);
            }
            else
            {
                card.gameObject.SetActive(true);
            }
        }

        if (selectedCard != null) {
            RectTransform cardTransform = selectedCard.GetComponent<RectTransform>();
            cardTransform.SetParent(gameBoard.GetComponent<RectTransform>());

            bool cancel = false;
            if (InputSystem.actions["CancelSummon"].WasPressedThisFrame() && (selectedCard.cost == 0 || !playingCard))
            {
                UnselectCard();

                cancel = true;
            }


            if (!playingCard && !cancel)
            {

                
                cardTransform.anchoredPosition = Vector2.zero;
                int numMarked = gameBoard.GetNumMarked();
                if (numMarked < selectedCard.cost)
                {
                    PaySacCost();
                }
                else
                {
                    if (numMarked > 0)
                    {
                        gameBoard.SacrificeMarked();
                    }

                    playingCard = true;
                }
            }

        }


        if (playingCard)
        {
            selectedCard.SetRaycastTarget(false);
            
            // selectedCard.GetComponent<RectTransform>().SetParent(null)
            selectedCard.GetComponent<RectTransform>().anchoredPosition = PosOnBoard(Mouse.current.position.ReadValue());
            Debug.Log(Mouse.current.position.ReadValue());

            if (selectedCard is MonsterPlayingCard)
            {
                RectTransform clickedMonsterSlot = gameBoard.GetMonsterClickedSlot();
                if (clickedMonsterSlot != null)
                {
                   // selectedCard.GetComponent<RectTransform>().anchoredPosition = PosOnBoard(new Vector3(clickedMonsterSlot.position.x, clickedMonsterSlot.position.y, 0));
                    gameBoard.PlayPlayerMonsterCard((MonsterPlayingCard)selectedCard, clickedMonsterSlot);
                    selectedCard.SetRaycastTarget(true);
                    //selectedCard.GetComponent<RectTransform>().parent = playerSide;
                    handCardDisplay.Remove(selectedCard);
                   // selectedCard.GetComponent<RectTransform>().anchoredPosition =  
                    selectedCard = null;
                    playingCard = false;
                    UpdateHandCardPos();
                }
            }
        }


    }


    void PaySacCost()
    {
        RectTransform clickedMonsterSlot = gameBoard.GetMonsterClicked(out int index);
        if (clickedMonsterSlot != null)
        {
            gameBoard.MarkForSacrifice(index);
        }
    }


    [ContextMenu("Draw card")]
    void DrawCardTest()
    {
        DrawCard();
    }

    [ContextMenu("Draw resource")]
    void DrawResourceTest()
    {
        DrawCard(DeckType.RESOURCE);
    }




    Vector2 PosOnBoard(Vector2 pos)
    {
        return pos - gameBoard.GetHalfBoard();
    }


    void DrawCard(DeckType deckType = DeckType.BASE)
    {
        Card drawnCard;
        if (deckType == DeckType.BASE)
        {
            drawnCard = playerDeck.DrawCard();
        }
        else
        {
            drawnCard = resourceMonster;
        }

        if (drawnCard != null)
        {
            AddCardToHand(drawnCard);
           
        }
    }
    void AddCardToHand(Card card)
    {
       // playerHand.Add(card);
        PlayingCard newCard = null;
        if (card is MonsterCard)
        {
            newCard = Instantiate(monsterCardPrefab, playerHandArea);

            RectTransform rectTransform = newCard.GetComponent<RectTransform>();
            rectTransform.SetParent(playerHandArea);
           // Debug.Log(handCardDisplay.Count * rectTransform.rect.width * 1.5f);
            rectTransform.anchoredPosition = new Vector3(handCardDisplay.Count * rectTransform.rect.width * 1.2f, 0, -1);
            MonsterPlayingCard monsterCard = (MonsterPlayingCard)newCard;
            monsterCard.SetCard((MonsterCard)card);
        }
        if (newCard != null)
        {
            handCardDisplay.Add(newCard);
        }
    
    }

    void RemoveCardFromHand(PlayingCard card)
    {
        handCardDisplay.Remove(card);
        Destroy(card.gameObject);
    }
}
