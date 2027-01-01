using System.Collections.Generic;
using System;
using UnityEngine;

/// <summary>
/// Stores a list of the sequences available in an area as SequencePaths structs.
/// </summary>
/// <remarks>
/// Maintained by: Bailey Stewart
/// </remarks>
[CreateAssetMenu(fileName = "Sequence", menuName = "Scriptable Objects/Sequence")]
public class SequencesData : ScriptableObject
{
    public List<SequencePaths> Sequences = new List<SequencePaths>();
}

/// <summary>
/// A struct that stores two paths that are chosen between in the split room. Paths
/// must be the same length otherwise an error will be thrown.
/// </summary>
[Serializable]
public struct SequencePaths
{
    public PathData first;
    public PathData second;

}