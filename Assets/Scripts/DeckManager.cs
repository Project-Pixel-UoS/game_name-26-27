using UnityEngine;
using System;
using System.Collections.Generic;

/// <summary>
/// Handles all card arrays and the interactions between them
/// </summary>
/// <remarks>
/// Maintained by: Bailey Stewart
/// </remarks>
public class DeckManager : MonoBehaviour
{

    public static DeckManager instance;

    // Used to assign owned card types and amounts in cardsOwned
    [SerializeField] private AmountOfType[] typeToPrefabMapping;

    public List<GameObject> cardsOwned { get; private set; } = new List<GameObject>();
    public List<GameObject> discardPile { get; private set; } = new List<GameObject>();
    public List<GameObject> exhaustPile { get; private set; } = new List<GameObject>();
    public List<GameObject> playerHand { get; private set; } = new List<GameObject>();
    public List<GameObject> drawPile { get; private set; } = new List<GameObject>();

    public const int HAND_SIZE = 6;

    public void Awake()
    {
        if (instance != this && instance != null)
        {
            Destroy(this);
        } else
        {
            instance = this;
        }

        // Load prefabs into the cardsOwned list
        foreach (AmountOfType mapping in typeToPrefabMapping)
        {
            for (int i = 0; i < mapping.count; i++)
            {
                cardsOwned.Add(mapping.Prefab);
            }
        }
    }

    public void Start()
    {
        ResetDrawPile();
        NewTurn();
    }

    /// <summary>
    /// Refills the draw pile from cards owned and shuffles
    /// </summary>
    /// <param name="roomType">The type of room loaded</param>
    public void ResetDrawPile()
    {
        // Refill
        // Shuffle in place
    }

    /// <summary>
    /// Deals out a HAND_SIZE amount of cards to the player's hand
    /// </summary>
    public void DealHand()
    {
         // Add Hand size to player Hand
    }

    /// <summary>
    /// Draws the next card and adds it to the player hand and UI hand.
    /// </summary>
    public void DrawCard()
    {

    }

    /// <summary>
    /// Add a new card to the cards owned pile.
    /// </summary>
    public void AddOwned()
    {

    }

    /// <summary>
    /// Empties the hand by discarding all cards left in it and clearing the UI
    /// </summary>
    public void DiscardHand()
    {

    }

    /// <summary>
    /// Discards the supplied card by removing it from UI and player's hand
    /// </summary>
    /// <param name="card">The card to be discarded</param>
    public void Discard(GameObject card)
    {

    }

    /// <summary>
    /// Exhausts this card by removing it from UI and player's hand
    /// </summary>
    /// <param name="card">The card to be exhausted</param>
    public void Exhaust(GameObject card)
    {

    }

    // Testing functions +++++++++++++++++++

    public void EndTurn()
    {
        // Ends turn by discarding cards
    }

    public void NewTurn()
    {
        //Begins new turn by dealing to Player
        
    }
}

/// <summary>
/// Allows serialization of card prefabs to their respective card types
/// </summary>
[System.Serializable]
public struct AmountOfType
{
    public GameObject Prefab;
    public int count;
}