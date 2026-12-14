using UnityEngine;
using System.Collections.Generic;

public class EnemyBehaviour : MonoBehaviour
{
    /// <summary>
    /// This list will hold the sequence of intentions for the enemy. Each intention is a list
    /// of BaseBattleAction objects that the enemy will execute in order. The enemy will loop through this sequence.
    /// </summary>
    /// <remarks>
    /// Maintained by: Michael Edems-Eze
    /// </remarks>
    public List<List<BaseBattleAction>> intentionSequence = new List<List<BaseBattleAction>>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        //TO DO: This is just a test, the intention sequence should be set able to be changed in the inspector, and should be set by the enemy's design, not hardcoded here.
        PlayerStats playerStats = FindObjectOfType<PlayerStats>();
        intentionSequence.Add(new List<BaseBattleAction>
        {
            new EnemyAttackBattleAction(playerStats, 5),
            new EnemyAttackBattleAction(playerStats, 3)
        });

        intentionSequence.Add(new List<BaseBattleAction>
        {
            new EnemyAttackBattleAction(playerStats, 10)
        });

        //This will make the enemy attack twice in the first turn, then once in the second turn, then repeat
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /// <summary>
    /// This method will be called to play the next intention in the enemy's sequence.
    /// This happens after the player's turn is over, and the start of enemy turn.
    /// </summary>
    public void PlayNextAction()
    {
        // If there are no actions in the intention sequence, do nothing
        if (intentionSequence.Count == 0)
            return;

        // Get the current intention
        List<BaseBattleAction> intention = intentionSequence[0];

        // Queue every action in that intention
        foreach (BaseBattleAction action in intention)
        {
            BattleManager.Instance.AddBattleAction(action);
        }

        intentionSequence.RemoveAt(0);
        intentionSequence.Add(intention);
    }
}
