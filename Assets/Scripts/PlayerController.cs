using Unity.Netcode;
using UnityEngine;

public class PlayerController : NetworkBehaviour
{
    [Header("Settings")]
    public float MoveSpeed = 8f;
    public float RotationSpeed = 20f;
    public GameObject BulletPrefab; // 총알 프리팹
    public Transform FirePoint;     // 총구 위치
    public float FireRate = 0.2f;

    private Rigidbody m_Rb;
    private Camera m_Cam;
    private float m_LastFireTime;

    public override void OnNetworkSpawn()
    {
        m_Rb = GetComponent<Rigidbody>();

        // 내 캐릭터일 때만 카메라를 찾고 연결합니다.
        if (IsOwner)
        {
            m_Cam = Camera.main;
            var camScript = m_Cam.GetComponent<CameraFollow>();
            if (camScript) camScript.SetTarget(this.transform);
        }
    }

    void Update()
    {
        // 내 캐릭터가 아니면 입력을 받지 않습니다.
        if (!IsOwner) return;

        HandleMovement();
        HandleRotation();
        HandleShooting();
    }

    void HandleMovement()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 moveDir = new Vector3(h, 0, v).normalized;

        // ClientNetworkTransform 덕분에 클라이언트에서 직접 위치를 옮겨도 동기화됩니다.
        if (moveDir.magnitude > 0.1f)
        {
            // Rigidbody를 사용하여 물리 충돌을 유지하며 이동
            Vector3 nextPos = m_Rb.position + moveDir * MoveSpeed * Time.deltaTime;
            m_Rb.MovePosition(nextPos);
        }
    }

    void HandleRotation()
    {
        if (m_Cam == null) return;

        // 마우스 위치로 레이캐스트하여 바라보는 방향 결정
        Ray ray = m_Cam.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

        if (groundPlane.Raycast(ray, out float enter))
        {
            Vector3 hitPoint = ray.GetPoint(enter);
            Vector3 lookDir = hitPoint - transform.position;
            lookDir.y = 0;

            if (lookDir != Vector3.zero)
            {
                Quaternion targetRot = Quaternion.LookRotation(lookDir);
                // 부드럽게 회전
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * RotationSpeed);
            }
        }
    }

    void HandleShooting()
    {
        if (Input.GetButton("Fire1") && Time.time > m_LastFireTime + FireRate)
        {
            m_LastFireTime = Time.time;
            // 발사는 중요한 게임 로직이므로 서버에게 요청(RPC)합니다.
            FireServerRpc(FirePoint.position, FirePoint.rotation);
        }
    }

    [Rpc(SendTo.Server)]
    void FireServerRpc(Vector3 pos, Quaternion rot)
    {
        // 서버에서 총알 생성 및 스폰 (모든 클라이언트에게 복제됨)
        GameObject bullet = Instantiate(BulletPrefab, pos, rot);
        bullet.GetComponent<NetworkObject>().Spawn();
    }
}