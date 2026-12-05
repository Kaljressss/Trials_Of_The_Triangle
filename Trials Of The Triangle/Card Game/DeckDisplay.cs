using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using TMPro;

public class DeckDisplay : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] GameObject cardPrefab;

    [SerializeField] float cardXOffset;

    CardDeck cardDeck;

    bool active = false;

    List<GameObject> displayedCards = new List<GameObject>();

    [SerializeField] int selectedIndex = 0;

    [SerializeField] TextMeshProUGUI descriptionText;

    Vector2 cardSize;

    void Start()
    {
        cardDeck = GameObject.FindAnyObjectByType<CardDeck>();

        for (int i = 0; i < cardDeck.startDeck.Count; i++)
        {
            GameObject newCard = Instantiate(cardPrefab);
            newCard.GetComponent<MonsterPlayingCard>().card = cardDeck.startDeck[i] as MonsterCard;
            RectTransform rect = newCard.GetComponent<RectTransform>();
            rect.SetParent(this.GetComponent<RectTransform>());
            rect.anchoredPosition = new Vector2(i * cardXOffset, 0);
            displayedCards.Add(newCard);
        }
        cardSize = cardPrefab.GetComponent<RectTransform>().sizeDelta;
       // cardSize = new Vector2(cardPrefab.GetComponent<RectTransform>().rect.width, cardPrefab.GetComponent<RectTransform>().rect.height);
    }

    void UpdateDisplayPos()
    {
        for (int i = 0; i < displayedCards.Count; i++)
        {
            GameObject card = displayedCards[i];
            RectTransform rect = card.transform.Find("CardImg").GetComponent<RectTransform>();
            card.GetComponent<RectTransform>().anchoredPosition = new Vector2((i - selectedIndex) * cardXOffset, 0);

            //rect.rect.width = rect.anchoredPosition.x;
            if (i == selectedIndex)
                rect.sizeDelta = cardSize * 1.2f;
            else
                rect.sizeDelta = cardSize * 0.8f;

            
        }

        descriptionText.text = displayedCards[selectedIndex].GetComponent<MonsterPlayingCard>().card.description;
    }

    // Update is called once per frame
    void Update()
    {


        if (InputSystem.actions["RightDisplayCard"].WasPressedThisFrame())
        {
            selectedIndex++;
        }
        if (InputSystem.actions["LeftDisplayCard"].WasPressedThisFrame())
        {
            selectedIndex--;
        }

        if (selectedIndex < 0 || selectedIndex >= displayedCards.Count)
        {
            return;
        }


        selectedIndex = Mathf.Clamp(selectedIndex, 0, displayedCards.Count - 1);

        UpdateDisplayPos();

    }
}
