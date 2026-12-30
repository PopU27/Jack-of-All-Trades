using Fusion;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : NetworkBehaviour
{
    [Networked] private Vector3 targetPos { get; set; }
    [Networked] private Quaternion targetRotation { get; set; }
    [Networked] private NetworkBool rotateOnSmoothMove { get; set; }
    [Networked] private NetworkBool hasTarget { get; set; }
    private GameObject playerCamera;
    private GameObject playerHead;
    public int playerNum;
    public Vector3 forwardScaler;
    private Vector2 maxTiltAngle = new Vector2(15f, 10f);
    private float smoothSpeed = 2.5f;
    private Quaternion cameraBaseRotation;

    public override void Spawned()
    {
        Vector3[] scalers = new Vector3[] {new Vector3(0, 0, 1), new Vector3(0, 1, 0), new Vector3(0, 0, -1), new Vector3(0, -1, 0)};
        forwardScaler = scalers[playerNum];
    }

    private void Start()
    {
        playerHead = transform.GetChild(0).gameObject;
        playerCamera = Camera.main.transform.gameObject;
        

        if (Object.HasInputAuthority)
        {
            if (playerCamera.transform.parent == null)
            {
                playerCamera.transform.parent = gameObject.transform;
                playerCamera.transform.localPosition = Vector3.zero;
                playerCamera.transform.localEulerAngles = Vector3.zero;
            }

            cameraBaseRotation = playerCamera.transform.localRotation;
        }
    }

    public override void Render()
    {
        if (!Object.HasInputAuthority) return;
        if (playerCamera == null || Mouse.current == null) return;
        if (playerHead == null || Mouse.current == null) return;

        float mouseXPercent = Mouse.current.position.ReadValue().x / Screen.width;
        float mouseYPercent = Mouse.current.position.ReadValue().y / Screen.height;

        float ndcX = (mouseXPercent * 2f) - 1f;
        float ndcY = (mouseYPercent * 2f) - 1f;

        float targetYaw = ndcX * maxTiltAngle.x;
        float targetPitch = -ndcY * maxTiltAngle.y;

        Quaternion targetRotation = cameraBaseRotation * Quaternion.Euler(targetPitch, targetYaw, 0f);

        playerCamera.transform.localRotation = Quaternion.Slerp(
            playerCamera.transform.localRotation, 
            targetRotation, 
            smoothSpeed * Time.deltaTime
        );
        playerHead.transform.localRotation = Quaternion.Slerp(
            playerCamera.transform.localRotation, 
            targetRotation, 
            smoothSpeed * Time.deltaTime
        );
    }

    public override void FixedUpdateNetwork()
    {
        if (hasTarget) 
        {
            transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed * Runner.DeltaTime);
            
            if (rotateOnSmoothMove) 
            {
                transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, smoothSpeed * Runner.DeltaTime);
            }
        }
    }

    public void Move(Vector3 inputPos, Quaternion inputRotation, bool rotate)
    {
        if (Object == null || !Object.HasStateAuthority) return;

        targetPos = inputPos;
        targetRotation = inputRotation;
        rotateOnSmoothMove = rotate;
        hasTarget = true; 
    }

}