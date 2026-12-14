using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// This class will be used when enemies attack the player. 
/// It will handle the logic for the enemy's attack action, including calculating damage and applying it to the player's health.
/// </summary>
/// <remarks>
/// Maintained by: Michael Edems-Eze
/// </remarks>
[System.Serializable]
public class EnemyAttackBattleAction : BaseBattleAction
{
    private PlayerStats playerStats;
    private int damage;

    public EnemyAttackBattleAction(PlayerStats playerStats, int damage)
    {
        this.playerStats = playerStats;
        this.damage = damage;
    }

    public override IEnumerator Execute()
    {
        Debug.Log("Enemy is attacking the player for " + damage + " damage!!!");
        // Implement the attack logic here
        playerStats.UpdateCurrentHealth(-damage);
        yield return new WaitForSeconds(actionDelay); // Simulate delay for the attack
    }
}
