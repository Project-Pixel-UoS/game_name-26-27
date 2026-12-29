using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// This is the script that will be used to manage the battle system. 
/// It's main responsibility will be to manage the battle flow. 
/// It'll do this by executing BattleActions objects.
/// A BattleAction is a class that will be used for all the actions that can happen in a battle,
/// like attacking, defending, healing, etc. By calling the Execute() method of a BattleAction, the action will be executed and the battle flow will continue.
/// This script manages the order of these BattleActions, as well as their timings, and other important battle data.
/// </summary>
/// <remarks>
/// Maintained by: Michael Edems-Eze
/// </remarks>
/// <todo>
/// Implement turn changing, enemy targeting, and other battle flow logic.
/// </todo>
public class BattleManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private bool isBattleActive = true;
    private bool canPlayerAct = false;
    private int currentTurnNumber = 0;
    private bool isProcessingActions = false;

    //All the enemies that are currently active in the battle, taken from EnemySpawner.cs
    public List<GameObject> activeEnemies = new List<GameObject>(0);
    //The enemy that will be hit by single-target attacks, like the basic Strike.
    public GameObject targetedEnemy; 

    /// <summary>
    /// This is the queue of BattleActions that will be executed in order.
    /// </summary>
    private List<BaseBattleAction> actionQueue = new List<BaseBattleAction>();
    public static BattleManager Instance { get; private set; }

    void Awake()
    {
        // Ensure that there is only one instance of the BattleManager in the scene.
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        //Only perform battle actions if the battle is active, and if there are actions in the queue to perform.
        if (isBattleActive && !isProcessingActions && actionQueue.Count > 0)
        {
            StartCoroutine(ExecuteNextAction());
        }
    }

    /// <summary>
    /// This method will be called to add a BattleAction to the list of actions that will be executed in order.
    /// </summary>
    /// <param name="action">The BattleAction to add.</param>
    public void AddBattleAction(BaseBattleAction action)
    {
        actionQueue.Add(action);
    }

    private IEnumerator ExecuteNextAction()
    {
        isProcessingActions = true;

        BaseBattleAction action = actionQueue[0];
        actionQueue.RemoveAt(0);

        yield return new WaitForSeconds(action.actionDelay);

        yield return StartCoroutine(action.Execute());        

        isProcessingActions = false;
    }

    /// <summary>
    /// This method will be called to start the battle. 
    /// </summary>
    public void StartBattle()
    {
        Debug.Log("Battle Manager says that a Battle Started");
        isBattleActive = true;
        currentTurnNumber = 1;
    }

    public void EndBattle()
    {
        isBattleActive = false;
        currentTurnNumber = 0;
        actionQueue.Clear();
        Debug.Log("Battle Manager says that a Battle Ended");
        activeEnemies.Clear();
        targetedEnemy = null;
    }

    /// <summary>
    /// This method will be called to add an enemy to the list of active enemies.
    /// </summary>
    /// <param name="enemy"> The enemy GameObject to add. </param>
    public void AddEnemy(GameObject enemy)
    {
        if (enemy == null || activeEnemies.Contains(enemy))
            return;

        activeEnemies.Add(enemy);

        if (targetedEnemy == null)
            targetedEnemy = enemy;
    }

    /// <summary>
    ///  This method will be called to remove an enemy from the list of active enemies.
    /// </summary>
    /// <param name="enemy"> The enemy GameObject to remove. </param>
    public void RemoveEnemy(GameObject enemy)
    {
        activeEnemies.Remove(enemy);

        // If the removed enemy was the targeted enemy, set the targeted enemy to null or to another active enemy if available
        if (targetedEnemy == enemy)
        {
            targetedEnemy = activeEnemies.Count > 0
                ? activeEnemies[0]
                : null;
        }
    }

    /// <summary>
    /// This method will be called to set the targeted enemy.
    /// </summary>
    /// <param name="enemy"> The enemy GameObject to target. </param>
    public void SetTargetEnemy(GameObject enemy)
    {
        if (activeEnemies.Contains(enemy))
            targetedEnemy = enemy;
    }

    /// <summary>
    /// Allow enemies to play their actions.
    /// </summary>
    public void PlayEnemyActions()
    {
        Debug.Log("Battle Manager says that the enemies are playing their actions");
        foreach (GameObject enemy in activeEnemies)
        {
            if (enemy == null)
                continue;

            EnemyBehaviour enemyBehaviour = enemy.GetComponent<EnemyBehaviour>();

            if (enemyBehaviour != null)
            {
                enemyBehaviour.PlayNextAction();
            }
        }
    }

}
