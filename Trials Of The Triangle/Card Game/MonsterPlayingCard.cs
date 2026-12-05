using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class MonsterPlayingCard : PlayingCard
{
    Image cardImg;


    TextMeshProUGUI healthStat;
    TextMeshProUGUI atkStat;
    TextMeshProUGUI costStat;

    public bool invulnerable = false;
    
    public int atk { get; protected set; }

    public int hp { get; protected set; }

    public MonsterCard card;

    public void SetStats(int atk, int hp)
    {
        this.atk = atk;
        this.hp = hp;
    }

    public void SetCard(MonsterCard card) { this.card = card; }

    public void Damage(int amount)
    {
        if (!invulnerable)
        {
            amount = Math.Clamp(amount, 0, amount);
            hp -= amount;
        }
  
    }

    public void CombatTrigger(MonsterPlayingCard enemyCard)
    {
        Debug.Log("Combat");
        //if (enemyCard == null) return;
        card.Combat(this, enemyCard);
    }

    public void DeathTrigger()
    {
        card.Death(this);
    }

    public void EnterTrigger()
    {
        card.Play(this);
    }

    public void EndTrigger()
    {
        card.EndTurn(this);
    }

    private void Start()
    {
        cardImg = transform.Find("CardImg").GetComponent<Image>();
        Transform atkDisplay = cardImg.transform.Find("AttackStat");
        Transform hpDisplay = cardImg.transform.Find("HealthStat");
        Transform costDisplay = cardImg.transform.Find("CostStat");
        healthStat = hpDisplay.Find("Stat").GetComponent<TextMeshProUGUI>();
        atkStat = atkDisplay.Find("Stat").GetComponent<TextMeshProUGUI>();
        costStat = costDisplay.Find("Stat").GetComponent <TextMeshProUGUI>();

        hp = card.hp;
        atk = card.atk;
        cost = card.cost;
    }

    private void Update()
    {
        healthStat.text = hp.ToString();
        atkStat.text = atk.ToString();
        cardImg.sprite = card.cardImg;
        costStat.text = cost.ToString();
    }
}