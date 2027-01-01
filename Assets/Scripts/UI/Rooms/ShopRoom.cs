using UnityEngine;
using UnityEngine.UI;

public class ShopRoom : RoomCompletedCaller
{
    [SerializeField] private Button nextRoomButton;

    void Start()
    {
        nextRoomButton.onClick.AddListener(FinishRoom);
    }

    private void FinishRoom()
    {
        InvokeCompleted();
        NextRoom();
    }
}
