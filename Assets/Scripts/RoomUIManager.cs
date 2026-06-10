using UnityEngine;
using TMPro;

public class RoomUIManager : MonoBehaviour
{
    public static RoomUIManager Instance;

    public GameObject roomPanel;
    public TextMeshProUGUI roomText;

    void Awake()
    {
        Instance = this;
        roomPanel.SetActive(false);
    }

    public void ShowRoomName(string roomName)
    {
        roomPanel.SetActive(true);
        roomText.text = roomName;
    }

    public void HideRoomName()
    {
        roomPanel.SetActive(false);
    }
}