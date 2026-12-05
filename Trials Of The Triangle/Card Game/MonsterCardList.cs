using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "MonsterCardList", menuName = "Scriptable Objects/MonsterCardList")]
public class MonsterCardList : ScriptableObject
{
    [SerializeField] List<MonsterCard> monsterCards;

    public MonsterCard GetRandomCard() { return monsterCards[Random.Range(0, monsterCards.Count)]; }
}
