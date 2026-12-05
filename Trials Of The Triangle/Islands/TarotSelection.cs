using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class TarotSelection : MonoBehaviour
{


    [SerializeField] GameObject leftSelection;
    [SerializeField] GameObject rightSelection;

    public TarotCardItem leftCard;
    public TarotCardItem rightCard;

    PanelClickCheck leftCheck;
    PanelClickCheck rightCheck;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        leftCheck = leftSelection.transform.Find("Panel").GetComponent<PanelClickCheck>();
        rightCheck = rightSelection.transform.Find("Panel").GetComponent<PanelClickCheck>();
    }

    private void OnEnable()
    {
        ParticleSystem leftParticle = leftSelection.transform.Find("Particle System").GetComponent<ParticleSystem>();
        if (leftParticle != null ) leftParticle.Play();

        ParticleSystem rightParticle = rightSelection.transform.Find("Particle System").GetComponent<ParticleSystem>();
        if (rightParticle != null) rightParticle.Play();

    }

    // Update is called once per frame
    void Update()
    {
        GameObject selected = leftSelection;
        if (selected != null)
        {
            GameObject cardImg = selected.transform.Find("TarotSprite").gameObject;
            GameObject cardText = selected.transform.Find("TarotDesc").gameObject;
            Image img = cardImg.GetComponent<Image>();
            if (img != null)
            {
                img.sprite = leftCard.details.sprite;
            }
            // TextMesh
            TextMeshProUGUI tmp = cardText.GetComponent<TextMeshProUGUI>();
            if (tmp != null)
            {
                tmp.text = leftCard.details.description;
            }
        }

        selected = rightSelection;
        if (selected != null)
        {
            GameObject cardImg = selected.transform.Find("TarotSprite").gameObject;
            GameObject cardText = selected.transform.Find("TarotDesc").gameObject;
            Image img = cardImg.GetComponent<Image>();
            if (img != null)
            {
                img.sprite = rightCard.details.sprite;
            }
            TextMeshProUGUI tmp = cardText.GetComponent<TextMeshProUGUI>();
            if (tmp != null)
            {
                tmp.text = rightCard.details.description;
            }
        }

        if (leftCheck.isClicked)
        {
            leftCheck.isClicked = false;
            IslandInventory inventory = Object.FindFirstObjectByType<IslandInventory>();
            if (inventory != null)
            {
                inventory.AddItem(leftCard);
            }
            this.gameObject.SetActive(false);
        }
        else if (rightCheck.isClicked)
        {
            rightCheck.isClicked = false;
            IslandInventory inventory = Object.FindFirstObjectByType<IslandInventory>();
            if (inventory != null)
            {
                inventory.AddItem(rightCard);
            }
            this.gameObject.SetActive(false);
        }

    }
}
