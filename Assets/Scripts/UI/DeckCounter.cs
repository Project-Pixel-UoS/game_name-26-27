using UnityEngine;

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
        
    }

    private void SetCounter()
    {

    }

}
