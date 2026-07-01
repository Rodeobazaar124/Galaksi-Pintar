using UnityEngine;
using System.Diagnostics;

public class ScaleSpy : MonoBehaviour
{
    Vector3 lastScale;

    void Start()
    {
        lastScale = transform.localScale;
    }

    void Update()
    {
        if (transform.localScale != lastScale)
        {
            UnityEngine.Debug.Log($"Scale changed from {lastScale} to {transform.localScale}");

            // Pause the editor immediately
            UnityEngine.Debug.Break();

            lastScale = transform.localScale;
        }
    }
}