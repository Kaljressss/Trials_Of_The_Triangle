using UnityEngine;


[CreateAssetMenu(fileName = "DecayingKeyword", menuName = "Scriptable Objects/Keyword/DecayingKeyword")]
public class DecayingKeyword : Keyword
{
    public override void OnCombat(MonsterPlayingCard card, MonsterPlayingCard enemy)
    {
        Debug.Log("Damage");
        card.Damage(1);
    }
}