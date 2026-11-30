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
    public List<CardObject> cardsOwned { get; private set; } = new List<CardObject>(); 

    public List<CardObject> discardPile { get; private set; } = new List<CardObject>();
    public List<CardObject> exhaustPile { get; private set; } = new List<CardObject>();
    public List<PlayerHandCardView> playerHand { get; private set; } = new List<PlayerHandCardView>();
    public List<CardObject> drawPile { get; private set; } = new List<CardObject>();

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
                CardObject obj = new CardObject(mapping.data);
                cardsOwned.Add(obj);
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
    public void Discard(PlayerHandCardView card)
    {

    }

    /// <summary>
    /// Exhausts this card by removing it from UI and player's hand
    /// </summary>
    /// <param name="card">The card to be exhausted</param>
    public void Exhaust(PlayerHandCardView card)
    {

    }

    /// <summary>
    /// Add a new card to the cards owned pile. For lab rooms
    /// </summary>
    public void AddOwned(CardObject card)
    {
        cardsOwned.Add(card);
    }

    /// <summary>
    /// Refills the draw pile from cards owned and shuffles
    /// </summary>
    /// <param name="roomType">The type of room loaded</param>
    public void ResetDrawPile()
    {
        drawPile.AddRange(cardsOwned);

        Shuffle<CardObject>(drawPile);
    }

    /// <summary>
    /// Deals out a HAND_SIZE amount of cards to the player's hand, reshuffles discard in if necessary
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

        if (last < 0) { return; }

        CardObject card = drawPile[last];
        drawPile.RemoveAt(last);

        PlayerHandCardView UICard =  handUI.AddCard(card);
        playerHand.Add(UICard);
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
    public CardData data;
    public int count;
}

/// <summary>
/// Allows unique identification of elements within deck arrays
/// </summary>
public class CardObject
{
    public CardData data { get; private set; }

    public CardObject(CardData data)
    {
        this.data = data;
    }
}