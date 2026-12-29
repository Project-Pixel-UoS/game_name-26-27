using UnityEngine;

/// <summary>
/// Manages all the card counters
/// </summary>
/// <remarks>
/// 
/// </remarks>
public class DeckCounter : MonoBehaviour
{
    // References to all the counters for each list of cards

    [SerializeField] private TMPro.TextMeshProUGUI deckText;
    [SerializeField] private TMPro.TextMeshProUGUI ownedCardsText;
    [SerializeField] private TMPro.TextMeshProUGUI discardText;
    [SerializeField] private TMPro.TextMeshProUGUI exhaustText;
    [SerializeField] private TMPro.TextMeshProUGUI handText;

    public void Update()
    {
        SetCounter(deckText, "Draw: ", DeckManager.instance.drawPile.Count);
        SetCounter(ownedCardsText, "Own: ", DeckManager.instance.cardsOwned.Count);
        SetCounter(discardText, "Dis: ", DeckManager.instance.discardPile.Count);
        SetCounter(exhaustText, "Exh: ", DeckManager.instance.exhaustPile.Count);
        SetCounter(handText, "Hand: ", DeckManager.instance.playerHand.Count);

    }

    /// <summary>
    /// Updates the text of a counter with the current card count
    /// </summary>
    private void SetCounter(TMPro.TextMeshProUGUI text, string defaultText, int count)
    {
        text.text = defaultText + count.ToString();
    }

}
