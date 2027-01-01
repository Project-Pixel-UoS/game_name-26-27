using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BossSet", menuName = "Scriptable Objects/BossSet")]
public class BossSet : ScriptableObject
{
    public List<GameObject> Bosses = new List<GameObject>();
}
