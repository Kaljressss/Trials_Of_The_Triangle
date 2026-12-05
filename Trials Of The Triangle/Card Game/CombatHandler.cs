using UnityEngine;

public class CombatHandler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] GameBoard gameBoard;
    [SerializeField] ProgressHandler progressHandler;

    [ContextMenu("Combat")]
    public void Combat()
    {
        var playerMonsters = gameBoard.GetPlayerMonsters();
        var enemyMonsters = gameBoard.GetEnemyMonsters();

        for (int i = 0; i < playerMonsters.Count; i++)
        {
            Fight(playerMonsters[i], enemyMonsters[i]);
        }
    }

    void Fight(MonsterPlayingCard card1, MonsterPlayingCard card2) //card1 is player 2 is enemy
    {
        if (card1 == null && card2 == null) return;
        if (card1 != null)
            card1.CombatTrigger(card2);
        if (card2 != null)
            card2.CombatTrigger(card1);


        if (card1 != null && card2 != null)
        {
            card1.Damage(card2.atk);
            card2.Damage(card1.atk);
        }
        else
        {
            if (card1 != null) progressHandler.Damage(card1.atk, ProgressHandler.Side.PLAYER);
            if (card2 != null) progressHandler.Damage(card2.atk, ProgressHandler.Side.ENEMY);
        }
        if (card1 != null && card1.hp <= 0)
        {
            gameBoard.DestroyMonster(card1, GameBoard.Side.PLAYER);
            card1 = null;
        }
        if (card2 != null && card2.hp <= 0)
        {
            gameBoard.DestroyMonster(card2, GameBoard.Side.ENEMY);
            card2 = null;
        }
        if (card1 != null)
            card1.EndTrigger();
        if (card2 != null) card2.EndTrigger();
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
