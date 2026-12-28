using UnityEngine;

public class BattleManagerDebugTest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void AddDebugAction()
    {
        BattleManager.Instance.AddBattleAction(new DebugBattleAction());
    }

    public void AddPlayerAttackAction()
    {
        int damage = 10; // Example damage value, you can set this based on your game logic

        PlayerAttackBattleAction playerAttackAction = new PlayerAttackBattleAction(damage);
        BattleManager.Instance.AddBattleAction(playerAttackAction);
    }

    public void AddEnemyAttackAction()
    {
        PlayerStats playerStats = FindObjectOfType<PlayerStats>();
        int damage = 200; // Example damage value, you can set this based on your game logic
        EnemyAttackBattleAction enemyAttackAction = new EnemyAttackBattleAction(playerStats, damage);
        BattleManager.Instance.AddBattleAction(enemyAttackAction);
    }
}
