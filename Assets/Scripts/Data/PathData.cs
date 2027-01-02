using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// This Class is a scriptable object that holds the necessary data required to 
/// outline all the rooms in a path.
/// <para>
/// It is worth noting that room manager expects their to be a fight room at the start
/// and a boss room at the end. If these are not present an error will be thrown.
/// </para>
/// <para>
/// To whoever apart from me that creates these objects, do not add split rooms yourself,
/// this is done on loading in the room manager.
/// </para>
/// </summary>
/// <remarks>
/// Maintained by: Bailey Stewart
/// </remarks>

[CreateAssetMenu(fileName = "PathData", menuName = "Scriptable Objects/PathData")]

// Files should be created in a Paths folder in their respective area's resource folder

public class PathData : ScriptableObject
{
    public List<RoomType> rooms = new List<RoomType>();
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