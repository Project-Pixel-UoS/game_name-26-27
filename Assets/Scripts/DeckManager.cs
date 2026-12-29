using UnityEngine;
using System;
using System.Collections.Generic;

/// <summary>
/// Handles all card arrays and the interactions between them
/// </summary>
/// <remarks>
/// Maintained by: Bailey Stewart
/// </remarks>
/// <todo>
/// change to use owned cards from player list. So remove owned card managing
/// </todo>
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

    // For testing turns
    private bool turn = false;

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

    /// <summary>
    /// Discards the supplied card by removing it from UI and player's hand
    /// </summary>
    /// <param name="card">The card to be discarded</param>
    public void Discard(PlayerHandCardView viewCard)
    {
        playerHand.Remove(viewCard);
        handUI.RemoveCard(viewCard);
        discardPile.Add(viewCard.cardObj);
    }

    /// <summary>
    /// Exhausts this card by removing it from UI and player's hand
    /// </summary>
    /// <param name="card">The card to be exhausted</param>
    public void Exhaust(PlayerHandCardView viewCard)
    {
        playerHand.Remove(viewCard);
        handUI.RemoveCard(viewCard);
        exhaustPile.Add(viewCard.cardObj);
    }

    /// <summary>
    /// Add a new card to the cards owned pile. For lab rooms
    /// </summary>
    public void AddOwned(CardObject card)
    {
        cardsOwned.Add(card);
    }

    /// <summary>
    /// Resets all piles to initial state for a new room
    /// temporarily prepare new turn too
    /// </summary>
    public void ResetDecks()
    {
        ResetDrawPile();
        DiscardHand();
        EmptyDiscard();
        EmptyExhaust();

        turn = false;
        NewTurn();
    }

    /// <summary>
    /// Empties the hand by discarding all cards left in it and clearing the UI
    /// </summary>
    public void DiscardHand()
    {
        foreach (PlayerHandCardView viewCard in playerHand)
        {
            handUI.RemoveCard(viewCard);
            discardPile.Add(viewCard.cardObj);
        }

        playerHand = new List<PlayerHandCardView>();
    }

    /// <summary>
    /// Draws the next card and adds it to the player hand and UI hand.
    /// </summary>
    public void DrawCard()
    {  

        // First 'pop' card from deck
        int last = drawPile.Count - 1;

        // shuffle discard in required
        if (last < 0 && discardPile.Count > 0) {
            ReshuffleDiscardInToDraw();
            last = drawPile.Count - 1;
        }
       
        CardObject card = drawPile[last];
        drawPile.Remove(card);

        PlayerHandCardView UICard =  handUI.AddCard(card);
        playerHand.Add(UICard);
    }

    /// <summary>
    /// Draws a given number of cards
    /// </summary>
    /// <param name="num"></param>
    public void DrawCards(int num)
    {
        int cardsAvailable = drawPile.Count + discardPile.Count;
        int cardsToDeal = num <= cardsAvailable ? num : cardsAvailable;

        // Add Hand size to player Hand
        for (int i = 0; i < cardsToDeal; i++)
        {
            DrawCard();
        }
    }

    /// <summary>
    /// Refills the draw pile from cards owned and shuffles
    /// </summary>
    /// <param name="roomType">The type of room loaded</param>
    private void ResetDrawPile()
    {
        foreach (CardObject card in cardsOwned)
        {
            drawPile.Add(card.Clone());
        }

        Shuffle<CardObject>(drawPile);
        // DebugList(cardsOwned);
        // DebugList(drawPile);
    }

    /// <summary>
    /// Deals out a HAND_SIZE amount of cards to the player's hand, reshuffles discard in if necessary
    /// </summary>
    /// <todo>
    /// Add psuedo randomness once there is a better card type system.
    /// </todo>
    private void DealHand()
    {
        DrawCards(HAND_SIZE);

        // In future this will not just call Draw Cards
        // It will handle selecting a certain amount of each
        // Type of card for psuedorandomness by making a temp hash map from draw pile
    }

    private void ReshuffleDiscardInToDraw()
    {
        Debug.Log("Shuffling in Discard");
        // DebugList(discardPile);

        Shuffle<CardObject>(discardPile);
        // DebugList(discardPile);
        drawPile.AddRange(discardPile);
        EmptyDiscard();
    }

    private void EmptyDiscard()
    {
        discardPile = new List<CardObject>(0);
    }

    private void EmptyExhaust()
    {
        exhaustPile = new List<CardObject>(0);
    }

    /// <summary>
    /// Shuffles a given list in place
    /// </summary>
    /// <typeparam name="T">The type of the elements</typeparam>
    /// <param name="list">The list to be shuffled</param>
    private void Shuffle<T>(List<T> list)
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
        turn = false;
    }

    public void NewTurn()
    {
        //Begins new turn by dealing to Player
        if (!turn)
        {
            DealHand();
            turn = true;
        } else
        {
            Debug.LogWarning("End your turn first before starting a new one.");
        }
    }

    /// <summary>
    /// Show the order of the given list for to check shuffle works
    /// </summary>
    /// <param name="list"></param>
    public void DebugList(List<CardObject> list)
    {
        string s = "";
        foreach (CardObject cardObj in list)
        {
            s += (cardObj.data.cardName + ", ");
        }

        Debug.Log(s);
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

    public CardObject Clone()
    {
        return new CardObject(this.data);
    }
}