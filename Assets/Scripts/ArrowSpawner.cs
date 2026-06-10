using System.Collections.Generic;
using UnityEngine;

public class ArrowSpawner : MonoBehaviour
{
    public List<Transform> waypoints;
    public GameObject arrowPrefab;

    // 🚫 Do nothing at start
    void Start()
    {
        // Arrows will spawn only after localization success
    }

    // ✅ Call this after localization success
    public void StartNavigation()
    {
        SpawnArrows();
    }

    void SpawnArrows()
    {
        for (int i = 0; i < waypoints.Count - 1; i++)
        {
            Vector3 start = waypoints[i].position;
            Vector3 end = waypoints[i + 1].position;

            Vector3 direction = (end - start).normalized;
            float distance = Vector3.Distance(start, end);

            int arrowCount = Mathf.FloorToInt(distance);

            for (int j = 0; j < arrowCount; j++)
            {
                Vector3 pos = start + direction * j;

                GameObject arrow = Instantiate(
                    arrowPrefab,
                    pos,
                    Quaternion.LookRotation(direction)
                );

                // Optional: make arrows slightly above ground
                arrow.transform.position += new Vector3(0, 0.05f, 0);
            }
        }
    }
}