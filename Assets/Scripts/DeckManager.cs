using UnityEngine;
using System;
using Unity.VisualScripting;

public class DeckManager : MonoBehaviour
{
    // Temporary event, will be managed in battle manager
    public event Action onNewTurn;

    // Used to assign valid card types
    public TypeToPrefab[] typeToPrefabMapping = new TypeToPrefab[0];

    public void Awake()
    {
        
    }

    /// <summary>
    /// TEMPORARY FUNCTION
    /// Invokes the onNewTurn event.
    /// </summary>
    public void TriggerNewTurn()
    {
        onNewTurn.Invoke();
    }
}

public struct TypeToPrefab
{
    public CardType type;
    public GameObject Prefab;
    public int count;
}

public enum CardType
{
    Attack,
    Defend
}