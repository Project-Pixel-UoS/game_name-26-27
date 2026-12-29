using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "RoomData", menuName = "Scriptable Objects/RoomData")]

// Files should be named to be "Room1" or "Room2" and so on


/// <summary>
/// Stores data about each Room, such as which enemies can spawn
/// </summary>
/// <remarks>
/// Maintained by: Bailey Stewart
/// </remarks>
public class RoomData : ScriptableObject
{
    public RoomType roomType;

    public Sprite background; // The background of the room

    // Only read on combat rooms
    public List<GameObject> enemyTypes = new List<GameObject>();

    /// <summary>
    /// Returns room type as a string
    /// </summary>
    /// <returns>
    /// name of type as string
    /// </returns>
    public string getRoomType()
    {
        string type = roomType.ToString();
        return type;
    }
}

/// <summary>
/// an enum for different types of room
/// </summary>
public enum RoomType
{
    Healing,
    Combat,
    Lab

}