using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "MonsterCard", menuName = "Scriptable Objects/MonsterCard")]
public class MonsterCard : Card
{

    public int hp;
    public int atk;
    [SerializeField]
    List<Keyword> keywords = new List<Keyword>();

    private void OnEnable()
    {
        //foreach (var keyword in keywords)
        //{
        //    keyword.thisMonsterCard = this;
        //}
    }


    public override void Play(MonsterPlayingCard card)
    {
        OnEnter(card);
        foreach (var keyword in keywords)
        {
            keyword.OnEnter(card);
        }
    }



    public void Combat(MonsterPlayingCard card, MonsterPlayingCard enemyCard)
    {
        OnCombat(card);
        if (keywords.Count > 0)
        {
            
            foreach (var keyword in keywords)
            {
                if (keyword == null) continue;
                if (enemyCard != null)
                    keyword.OnCombat(card, enemyCard);
                else keyword.OnCombat(card, null);
            }
        }
    }
    public void Death(MonsterPlayingCard card)
    {
        OnDeath(card);
        foreach (var keyword in keywords)
        {
            if (keyword == null) continue;
            keyword.OnExit(card);
        }
    }

    public void EndTurn(MonsterPlayingCard card)
    {
        foreach (var keyword in keywords) {
            if (keyword != null) keyword.OnEnd(card);
        }
    }

    protected virtual void OnEnter(MonsterPlayingCard card)
    {

    }
    protected virtual void OnDeath(MonsterPlayingCard card)
    {
        
    }
    protected virtual void OnCombat(MonsterPlayingCard card)
    {

    }

}

