using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A scriptable object to store area objects.
/// </summary>
[CreateAssetMenu(fileName = "AreasData", menuName = "Scriptable Objects/AreasData")]
public class AreasData : ScriptableObject
{
    public List<Area> areas = new List<Area>();
}

/// <summary>
/// The class that represents and individual area, linking a list of sequences, the backgrounds, the enemy sets and the
/// boss options for an area.
/// </summary>
[Serializable]
public class Area
{
    public SequencesData sequences;
    public EnemySets enemySetOptions;
    public BossSet bossOptions;
    public RoomBackgroundData backgroundOptions;
}
