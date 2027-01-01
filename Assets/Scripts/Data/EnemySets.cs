using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A set of sets for each enemy combination that could be spawned in a 
/// combat room.
/// </summary>
[CreateAssetMenu(fileName = "EnemySets", menuName = "Scriptable Objects/EnemySets")]

public class EnemySets : ScriptableObject
{
    public List<EnemySet> enemyOptions = new List<EnemySet>();
}

/// <summary>
/// The wrapper class that stores an individual enemy combination for a combat
/// room.
/// </summary>
[Serializable]
public class EnemySet
{
    public List<GameObject> enemyOption = new List<GameObject>();
}