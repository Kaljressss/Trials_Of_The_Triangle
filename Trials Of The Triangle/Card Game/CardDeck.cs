using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class CardDeck : MonoBehaviour
{

    public List<Card> startDeck;

    public List<Card> currentDeck = new List<Card>();

    
   // public List<Card> graveyard;
    public void AddCardToDeck(MonsterCard card)
    {
        startDeck.Add(card);
        ResetCurrDeck();
    }

    public Card DrawCard()
    {
        if (currentDeck.Count <= 0)
        {
            ResetCurrDeck();
        }
        int randomIndex = Random.Range(0, currentDeck.Count);
        Card card = currentDeck[randomIndex];
        currentDeck.RemoveAt(randomIndex);
        return card;
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ResetCurrDeck();
    }

    void ResetCurrDeck()
    {
        currentDeck.Clear();
        foreach (Card card in startDeck)
        {
            currentDeck.Add(card);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
