using System.Collections;
using UnityEngine;

/// <summary>
/// This class will be used when the player attacks an enemy.
/// This will used for single-target attacks, like those for the basic Strikes.
/// To use this, targetEnemy (from the BattleManager) and damage values will need to be set before calling Execute().
/// </summary>
/// <remarks>
/// Maintained by: Michael Edems-Eze
/// </remarks>
public class PlayerAttackBattleAction : BaseBattleAction
{   
    public EnemyHealth targetEnemy;
    public int damage;

    public override IEnumerator Execute()
    {
        if (targetEnemy == null)
        {
            Debug.LogError("Target enemy is null. Cannot perform attack.");
            yield break;
        }
        // Implement the attack logic here
        targetEnemy.TakeDamage(damage);
        yield return new WaitForSeconds(actionDelay); // Simulate delay for the attack
    }
}
