using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyWave", menuName = "Scriptable Objects/EnemyWave")]
public class EnemyWave : ScriptableObject
{

    [System.Serializable]
    public struct MonsterPos
    {
        public int position;
        public MonsterCard card;
    }

    [System.Serializable]
    public  struct WaveData
    {
        public List<MonsterPos> list;
    }


    [SerializeField]
    List<WaveData> monsterPlayingCards = new List<WaveData>();

    public List<WaveData> GetWaves() { return monsterPlayingCards; }
}
