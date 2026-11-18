
using UnityEngine;

public class Path : MonoBehaviour
{

    [SerializeField] private Transform[] route;
    private static float[] cumulativeDistances;
    public static float totalLength;
    
    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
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

    public Transform[] GetRoute()
    {
        return route;
    }

    public static float GetPercentage(int currentSegment, float lastPointTraveled)
    {
        if (cumulativeDistances == null || totalLength <= Mathf.Epsilon) return 0f;

        return (cumulativeDistances[currentSegment] + lastPointTraveled) * 100f / totalLength;


    }
}
