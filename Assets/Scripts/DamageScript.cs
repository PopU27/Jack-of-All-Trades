using Fusion;
using UnityEngine;

public class DamageScript : NetworkBehaviour
{
    private Transform mainCameraTransform;
    [SerializeField] private float lifeTime;
    [Networked] private TickTimer destroyTimer { get; set; }

    public override void Spawned()
    {
        destroyTimer = TickTimer.CreateFromSeconds(Runner, lifeTime);
    }

    void Start()
    {
        if (Camera.main != null)
            {
                mainCameraTransform = Camera.main.transform;
            }
    }

    void LateUpdate()
        {
            if (mainCameraTransform != null)
            {
                transform.LookAt(transform.position + mainCameraTransform.rotation * Vector3.forward,
                                mainCameraTransform.rotation * Vector3.up);
            }
        }

        public override void FixedUpdateNetwork()
        {
            if (Object.HasStateAuthority)
            {
                if (destroyTimer.Expired(Runner))
                {
                    Runner.Despawn(Object);
                }
            }
        }
}
