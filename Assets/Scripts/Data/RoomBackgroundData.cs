using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "RoomBackgroundData", menuName = "Scriptable Objects/RoomBackgroundData")]
public class RoomBackgroundData : ScriptableObject
{
    [SerializeField] public List<RoomTypeToBackground> mapping { get; private set; } 
}

public struct RoomTypeToBackground
{
    public RoomType roomType;
    public Sprite background;
}