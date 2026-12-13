using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// <remarks>
/// Code Maintained by Alvin Michael Bijo
/// </remarks>
/// Script to control the Card view
/// </summary>
public class CardCollectionUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject collectionPanel;
    [SerializeField] private Transform gridContentParent;

    // A temporary list of cards that are currently used to test
    [Header("Temporary Card List")]
    [SerializeField] private List<GameObject> ownedCardPrefabs = new List<GameObject>();
    [SerializeField] private float cardScale = 1f;

    private bool isPopulated = false;

    public void OpenCollection()
    {
        collectionPanel.SetActive(true);

        if (!isPopulated)
        {
            PopulateGrid();
            isPopulated = true;
        }
    }

    public void CloseCollection()
    {
        collectionPanel.SetActive(false);
    }

    // Method to display all the cards as a grid layout
    private void PopulateGrid()
    {
        foreach (Transform child in gridContentParent)
        {
            Destroy(child.gameObject);
        }

        foreach (GameObject cardPrefab in ownedCardPrefabs)
        {
            GameObject cardInstance = Instantiate(cardPrefab, gridContentParent);
            cardInstance.transform.localScale = new Vector3(cardScale, cardScale, 1f);
        }
    }
}