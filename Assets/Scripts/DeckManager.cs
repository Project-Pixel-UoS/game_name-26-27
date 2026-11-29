using UnityEngine;
using System;

public class DeckManager : MonoBehaviour
{
    // Temporary event, will be managed in battle manager
    public event Action onNewTurn;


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

