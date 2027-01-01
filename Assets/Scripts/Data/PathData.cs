using UnityEngine;

[CreateAssetMenu(fileName = "PathData", menuName = "Scriptable Objects/PathData")]
public class PathData : ScriptableObject
{
    
}

/// <summary>
/// an enum for different types of room
/// </summary>
public enum RoomType
{
    Healing,
    Combat,
    Shop,
    Split,
    Boss,
    None
}