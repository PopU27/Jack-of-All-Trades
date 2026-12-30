using Fusion;
using UnityEngine;

public class Floaty : NetworkBehaviour
{
    [Header("Float Settings")]
    [SerializeField] private Vector3 movementRange = new Vector3(0.5f, 0.5f, 0.5f);
    [SerializeField] private float speed = 1.0f;

    [Networked] private float timeOffset { get; set; }
    private Vector3 lastAppliedOffset = Vector3.zero;
    
    public override void Spawned()
    {
        if (Object.HasStateAuthority)
        {
            timeOffset = Random.Range(0f, 100f);
        }
    }

    public override void FixedUpdateNetwork()
    {
         transform.position -= lastAppliedOffset;

        float t = (Runner.SimulationTime * speed) + timeOffset;

        float x = (Mathf.PerlinNoise(t, 0f) - 0.5f) * 2f;
        float y = (Mathf.PerlinNoise(0f, t + 10f) - 0.5f) * 2f;
        float z = (Mathf.PerlinNoise(t + 20f, t + 20f) - 0.5f) * 2f;

        Vector3 offset = new Vector3(
            x * movementRange.x,
            y * movementRange.y,
            z * movementRange.z
        );

        transform.position += lastAppliedOffset;
    }
}
