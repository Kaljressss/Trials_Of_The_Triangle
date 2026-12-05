using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class RandomizeEnemyWaves : MonoBehaviour {

    [SerializeField] EnemyWaveRandomizer randomizer;
    [SerializeField] EnemyMonsterSpawn spawner;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawner.wave = randomizer.GetRandomWave();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
