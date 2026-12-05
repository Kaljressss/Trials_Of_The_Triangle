using UnityEngine;

//[CreateAssetMenu(fileName = "Card", menuName = "Scriptable Objects/Card")]
public abstract class Card : ScriptableObject
{
   // public int quantity;
    public int cost;
    public Sprite cardImg;

    public string description;
    public abstract void Play(MonsterPlayingCard card);
}
    
