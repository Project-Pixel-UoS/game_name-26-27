using System.Collections.Generic;
using System;
using UnityEngine;

/// <summary>
/// Stores a list of the sequences available in an area as SequencePaths structs.
/// </summary>
/// <remarks>
/// Maintained by: Bailey Stewart
/// </remarks>
[CreateAssetMenu(fileName = "SequencesData", menuName = "Scriptable Objects/Sequences")]
public class SequencesData : ScriptableObject
{
    public List<Sequence> sequencesList = new List<Sequence>();
}

/// <summary>
/// A struct that stores two paths that are chosen between in the split room. Paths
/// must be the same length otherwise an error will be thrown.
/// </summary>
[Serializable]
public class Sequence
{
    public PathData first;
    public PathData second;

}