using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class EnemySpawner : NetworkBehaviour
{
    [Header("Settings")]
    public GameObject ZombiePrefab;
    public Transform[] SpawnPoints;
    public float SpawnInterval = 3f;

    public override void OnNetworkSpawn()
    {
        // 스폰은 게임의 규칙이므로 오직 서버(Host)에서만 실행합니다.
        if (IsServer)
        {
            StartCoroutine(SpawnRoutine());
        }
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(SpawnInterval);

            if (SpawnPoints.Length > 0 && ZombiePrefab != null)
            {
                // 랜덤한 위치 선택
                int index = Random.Range(0, SpawnPoints.Length);
                Transform pt = SpawnPoints[index];

                // 좀비 생성 (Instantiate)
                GameObject zombie = Instantiate(ZombiePrefab, pt.position, Quaternion.identity);

                // ★ 중요: 네트워크 오브젝트로 등록하여 모든 클라이언트에 등장시킴
                zombie.GetComponent<NetworkObject>().Spawn();
            }
        }
    }
}