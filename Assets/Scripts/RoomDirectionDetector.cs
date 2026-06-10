using UnityEngine;
using System.Collections.Generic;

public class RoomDirectionDetector : MonoBehaviour
{
    public List<Transform> roomTargets;   // Add all rooms here
    public float maxDistance = 5f;
    public float angleThreshold = 30f;

    private Camera arCamera;

    void Start()
    {
        arCamera = Camera.main;
    }

    void Update()
    {
        Transform bestRoom = null;
        float bestAngle = angleThreshold;

        foreach (Transform room in roomTargets)
        {
            Vector3 dirToRoom = (room.position - arCamera.transform.position).normalized;

            float angle = Vector3.Angle(arCamera.transform.forward, dirToRoom);
            float distance = Vector3.Distance(arCamera.transform.position, room.position);

            if (angle < bestAngle && distance < maxDistance)
            {
                bestAngle = angle;
                bestRoom = room;
            }
        }

        if (bestRoom != null)
        {
            RoomUIManager.Instance.ShowRoomName(bestRoom.name);
        }
        else
        {
            RoomUIManager.Instance.HideRoomName();
        }
    }
}