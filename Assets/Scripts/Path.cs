
using UnityEngine;

public class Path : MonoBehaviour
{

    [SerializeField] private Transform[] route;

    public Transform[] GetRoute() { return route; }

}
