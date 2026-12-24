using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections.Generic;

public class ShowEnemyInfo : MonoBehaviour
{

    [SerializeField] private GameObject enemyInfoPanel;

    private EventSystem eventSystem;
    private GraphicRaycaster raycaster;
    private PointerEventData pointerData;

    private float holdDuration = 0.6f;
    private float holdTimer = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyInfoPanel.SetActive(false);
        eventSystem = EventSystem.current;
        raycaster = gameObject.transform.GetChild(0).GetComponent<Canvas>().GetComponent<GraphicRaycaster>();
        pointerData = new PointerEventData(eventSystem);
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.isPressed)
        {
            if (IsPointerOverObject())
            {
                holdTimer += Time.deltaTime;
                

                if (holdTimer >= holdDuration)
                {
                    enemyInfoPanel.SetActive(true);
                    holdTimer = 0f;
                }
            }
        }
        else
        {
            holdTimer = 0f;
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (!EventSystem.current.IsPointerOverGameObject())
            {
                enemyInfoPanel.SetActive(false);
            }
        }
        
    }

    private bool IsPointerOverObject()
    {
        pointerData.position = Mouse.current.position.ReadValue();

        List<RaycastResult> results = new List<RaycastResult>();
        raycaster.Raycast(pointerData, results);
        

        foreach (RaycastResult result in results)
        {
            if (result.gameObject == gameObject.transform.GetChild(0).gameObject)
            {
                return true;
            }
        }

        return false;
    }
}
