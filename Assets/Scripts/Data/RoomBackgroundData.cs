using UnityEngine;
using System.Collections.Generic;
using System;

[CreateAssetMenu(fileName = "RoomBackgroundData", menuName = "Scriptable Objects/RoomBackgroundData")]
public class RoomBackgroundData : ScriptableObject
{
    public List<RoomTypeToBackground> mapping = new List<RoomTypeToBackground>();
}

[Serializable]
public struct RoomTypeToBackground
{
    public RoomType roomType;
    public Sprite background;
}