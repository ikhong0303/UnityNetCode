using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;
using System.Linq;

public class ZombieAI : NetworkBehaviour
{
    private NavMeshAgent m_Agent;

    // 체력은 중요 데이터이므로 NetworkVariable로 동기화
    public NetworkVariable<int> HP = new NetworkVariable<int>(100);

    public override void OnNetworkSpawn()
    {
        m_Agent = GetComponent<NavMeshAgent>();
    }

    void FixedUpdate()
    {
        // AI 길찾기는 서버 연산 부하가 크므로 서버에서만 수행
        if (!IsServer) return;

        // 씬 내의 "Player" 태그를 가진 모든 오브젝트 검색
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");

        if (players.Length > 0)
        {
            // 가장 가까운 플레이어 찾기 (LINQ 사용)
            var target = players
                .OrderBy(p => Vector3.Distance(transform.position, p.transform.position))
                .FirstOrDefault();

            if (target != null && m_Agent.isOnNavMesh)
            {
                m_Agent.SetDestination(target.transform.position);
            }
        }
    }

    // 서버에서 호출되는 데미지 함수
    public void TakeDamage(int damage)
    {
        if (!IsServer) return;

        HP.Value -= damage;

        if (HP.Value <= 0)
        {
            // 추후 점수 시스템 등을 여기에 추가 가능
            GetComponent<NetworkObject>().Despawn();
        }
    }
}