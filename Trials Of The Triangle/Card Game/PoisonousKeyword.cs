using UnityEngine;


[CreateAssetMenu(fileName = "PoisonousKeyword", menuName = "Scriptable Objects/Keyword/PoisonousKeyword")]
public class PoisonousKeyword : Keyword
{
    public override void OnCombat(MonsterPlayingCard card, MonsterPlayingCard enemyCard)
    {
        if (enemyCard == null)
            return;
        enemyCard.Damage(enemyCard.hp);
    }
}