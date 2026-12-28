using System.Collections;
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// This class will be used when the player attacks an enemy.
/// This will used for single-target attacks, like those for the basic Strikes.
/// To use this, damage values will need to be set before calling Execute().
/// </summary>
/// <remarks>
/// Maintained by: Michael Edems-Eze
/// </remarks>
[System.Serializable]
public class PlayerAttackBattleAction : BaseBattleAction
{   
    public GameObject targetEnemy;
    public int damage = 0;
    
    public PlayerAttackBattleAction(int damage)
    {
        this.damage = damage;
    }
    public override IEnumerator Execute()
    {
        // Get the targeted enemy from the BattleManager when about to attack, in case it has changed since the action was queued.
        this.targetEnemy = BattleManager.Instance.targetedEnemy.gameObject;

        if (targetEnemy == null)
        {
            Debug.LogError("Target enemy is null. Cannot perform attack.");
            yield break;
        }
        // Implement the attack logic here
        targetEnemy.GetComponent<EnemyHealth>().TakeDamage(damage);
        yield return new WaitForSeconds(actionDelay); // Simulate delay for the attack
    }
}
