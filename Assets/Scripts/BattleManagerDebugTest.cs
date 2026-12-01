using UnityEngine;

public class BattleManagerDebugTest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void AddDebugAction()
    {
        BattleManager.Instance.AddBattleAction(new DebugBattleAction());
    }
}
