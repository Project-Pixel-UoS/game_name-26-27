using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ShowEnemyInfo : MonoBehaviour
{

    [SerializeField] private GameObject enemyInfoPanel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyInfoPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (!EventSystem.current.IsPointerOverGameObject())
            {
                enemyInfoPanel.SetActive(false);
            }
        }
        
    }

    public void showEnemyInfo()
    {
        enemyInfoPanel.SetActive(true);
    }

    public void hideEnemyInfo()
    {
        enemyInfoPanel.SetActive(false);
    }
}
