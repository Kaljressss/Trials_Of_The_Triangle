using UnityEngine;
[CreateAssetMenu(fileName = "InvulnerableKeyword", menuName = "Scriptable Objects/Keyword/InvulnerableKeyword")]
public class InvulnerableKeyword : Keyword
{
    //int turnsPassed = 0;
    [SerializeField] MonsterCard transformCard;
    //  [SerializeField] int evolveTimer;
    public override void OnEnter(MonsterPlayingCard card)
    {

        card.invulnerable = true;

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
