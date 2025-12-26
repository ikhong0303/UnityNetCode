using Unity.Netcode;
using UnityEngine;

public class TopDownPlayerController : NetworkBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Visual")]
    [SerializeField] private GameObject visualModel;

    private Rigidbody rb;
    private Camera mainCamera;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        rb = GetComponent<Rigidbody>();

        if (IsOwner)
        {
            mainCamera = Camera.main;

            // 카메라 설정
            if (mainCamera != null)
            {
                CameraFollow camFollow = mainCamera.GetComponent<CameraFollow>();
                if (camFollow != null)
                {
                    camFollow.SetTarget(transform);
                }
            }
        }
    }

    private void Update()
    {
        if (!IsOwner) return;

        HandleMovement();
        HandleRotation();
    }

    private void HandleMovement()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 moveDirection = new Vector3(horizontal, 0, vertical).normalized;

        if (moveDirection.magnitude > 0.1f)
        {
            Vector3 newPosition = rb.position + moveDirection * moveSpeed * Time.deltaTime;
            rb.MovePosition(newPosition);
        }
    }

    private void HandleRotation()
    {
        if (mainCamera == null) return;

        // 마우스 위치로 회전
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

        if (groundPlane.Raycast(ray, out float enter))
        {
            Vector3 hitPoint = ray.GetPoint(enter);
            Vector3 lookDirection = hitPoint - transform.position;
            lookDirection.y = 0;

            if (lookDirection != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
            }
        }
    }
}
