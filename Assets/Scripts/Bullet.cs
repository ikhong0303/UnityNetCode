using Unity.Netcode;
using UnityEngine;

public class Bullet : NetworkBehaviour
{
    public float Speed = 20f;
    public int Damage = 20;

    public override void OnNetworkSpawn()
    {
        // 물리 이동 및 충돌 판정은 서버에서만 담당합니다 (Server Authoritative)
        if (IsServer)
        {
            Destroy(gameObject, 2f); // 2초 뒤 자동 삭제
        }
    }

    void Update()
    {
        // 이동은 시각적인 부분이므로 클라이언트에서도 실행하여 부드럽게 보이게 합니다.
        // 단, 실제 판정은 서버의 위치를 기준으로 합니다.
        transform.Translate(Vector3.forward * Speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        // 충돌 처리는 오직 서버에서만! (중복 데미지 방지)
        if (!IsServer) return;

        // "Enemy" 태그를 가진 좀비만 피격
        if (other.CompareTag("Enemy"))
        {
            var zombie = other.GetComponent<ZombieAI>();
            if (zombie != null)
            {
                zombie.TakeDamage(Damage);
            }
            // 총알 소멸 (Despawn)
            GetComponent<NetworkObject>().Despawn();
        }
        else if (other.CompareTag("Wall")) // 벽에 닿으면 삭제
        {
            GetComponent<NetworkObject>().Despawn();
        }
    }
}