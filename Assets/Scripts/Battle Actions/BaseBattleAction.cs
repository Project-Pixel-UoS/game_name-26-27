using UnityEngine;
using System.Collections;

public abstract class BaseBattleAction
{
    public float actionDelay = 1f;
    public abstract IEnumerator Execute();
}

public class DebugBattleAction : BaseBattleAction
{
    public override IEnumerator Execute()
    {
        Debug.Log("Executing DebugBattleAction");
        // Implement the action logic here
        yield return new WaitForSeconds(actionDelay);
    }
}