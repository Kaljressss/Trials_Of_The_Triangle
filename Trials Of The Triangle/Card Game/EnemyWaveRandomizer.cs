using UnityEngine;
using System.Collections.Generic;
[CreateAssetMenu(fileName = "EnemyWaveRandomizer", menuName = "Scriptable Objects/EnemyWaveRandomizer")]
public class EnemyWaveRandomizer : ScriptableObject
{
    [SerializeField] List<EnemyWave> waves;

    public EnemyWave GetRandomWave()
    {
        return waves[Random.Range(0, waves.Count)];
    }
}
