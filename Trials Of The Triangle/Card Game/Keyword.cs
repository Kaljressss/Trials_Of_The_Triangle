using UnityEngine;

[CreateAssetMenu(fileName = "Keyword", menuName = "Scriptable Objects/Keyword")]
public abstract class Keyword : ScriptableObject
{
    public string keywordName;
  //  public Sprite keywordSprite;
   // public MonsterCard thisMonsterCard;
    public virtual void OnEnter(MonsterPlayingCard card) { }
    public virtual void OnExit(MonsterPlayingCard card) { }
    public virtual void OnCombat(MonsterPlayingCard card, MonsterPlayingCard enemyCard) { }

    public virtual void OnEnd(MonsterPlayingCard card) { }
}
