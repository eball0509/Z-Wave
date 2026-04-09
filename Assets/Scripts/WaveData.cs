using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class WaveData
{
    public string waveName = "New Wave";
    public List<EnemyWaveDefinition> enemiesInWave = new List<EnemyWaveDefinition>();
}
