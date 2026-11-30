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

    public static DeckManager instance; // For Singleton

    public PlayerHandView handUI;

    // Used to assign owned card types and amounts in cardsOwned
    [SerializeField] private AmountOfType[] typeToPrefabMapping;

    // Data structure will probably be changed when pseudorandomness is added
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

    /// <summary>
    /// Add a new card to the cards owned pile. For lab rooms
    /// </summary>
    public void AddOwned()
    {

    }

    /// <summary>
    /// Refills the draw pile from cards owned and shuffles
    /// </summary>
    /// <param name="roomType">The type of room loaded</param>
    public void ResetDrawPile()
    {
        drawPile.AddRange(cardsOwned);

        Shuffle<GameObject>(drawPile);
    }

    /// <summary>
    /// Deals out a HAND_SIZE amount of cards to the player's hand
    /// </summary>
    /// <todo>
    /// Add psuedo randomness once there is a better card type system.
    /// </todo>
    public void DealHand()
    {
        // Add Hand size to player Hand
        for (int i = 0; i < HAND_SIZE; i++)
        {
            DrawCard();
        }
    }

    /// <summary>
    /// Empties the hand by discarding all cards left in it and clearing the UI
    /// </summary>
    public void DiscardHand()
    {

    }

    /// <summary>
    /// Draws the next card and adds it to the player hand and UI hand.
    /// </summary>
    public void DrawCard()
    {
        // First 'pop' card from deck
        int last = drawPile.Count - 1;
        var card = drawPile[last];
        drawPile.RemoveAt(last);

        playerHand.Add(card);
        handUI.AddCard(card);

    }

    public void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    // Testing functions =============================================

    public void EndTurn()
    {
        // Ends turn by discarding cards
        DiscardHand();
    }

    public void NewTurn()
    {
        //Begins new turn by dealing to Player
        DealHand();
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