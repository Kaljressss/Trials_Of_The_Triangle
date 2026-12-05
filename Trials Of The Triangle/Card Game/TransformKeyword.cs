using UnityEngine;
[CreateAssetMenu(fileName = "TransformKeyword", menuName = "Scriptable Objects/Keyword/TransformKeyword")]
public class TransformKeyword : Keyword
{
    //int turnsPassed = 0;
    [SerializeField] MonsterCard transformCard;
  //  [SerializeField] int evolveTimer;
    public override void OnEnd(MonsterPlayingCard card)
    {

        card.card = transformCard;
        card.SetStats(transformCard.atk, transformCard.hp);
        
    }
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
