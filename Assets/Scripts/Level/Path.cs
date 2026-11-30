
using UnityEngine;

public class Path : MonoBehaviour
{
    // Variables
    private Transform[] route;
    private static float[] cumulativeDistances;
    public static float totalLength;

    // Getters and Setters
    public Transform[] GetRoute()
    {
        return route;
    }

    // Unity methods
    private void Awake()
    {
        CalculateRoute();

        CalculateTotalLenght();
    }

    // Public methods
        // Static Methods
    public static float GetPercentage(int currentSegment, float lastPointTraveled)
    {
        if (cumulativeDistances == null || totalLength <= Mathf.Epsilon) return 0f;

        return (cumulativeDistances[currentSegment] + lastPointTraveled) * 100f / totalLength;
    }

    public Vector3 GetSpawnPoint()
    {
        return route[0].position;
    }

    // Private methods
    private void CalculateRoute()
    {
        int childCount = transform.childCount;

        route = new Transform[childCount];

        for (int i = 0; i < childCount; i++)
        {
            route[i] = transform.GetChild(i);
        }
    }

    private void CalculateTotalLenght()
    {
        if (route == null || route.Length < 2)
        {
            cumulativeDistances = null;
            totalLength = 0f;
            return;
        }

        cumulativeDistances = new float[route.Length];

        cumulativeDistances[0] = 0f;

        for (int i = 1; i < route.Length; i++)
        {
            float segmentLength = Vector2.Distance(route[i - 1].position, route[i].position);

            cumulativeDistances[i] = cumulativeDistances[i - 1] + segmentLength;
        }

        totalLength = cumulativeDistances[route.Length - 1];
    }
}
