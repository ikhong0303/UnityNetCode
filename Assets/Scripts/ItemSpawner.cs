using Unity.Netcode;
using UnityEngine;

public class ItemSpawner : NetworkBehaviour
{
    [SerializeField] private GameObject itemPrefab;
    [SerializeField] private float spawnInterval = 5f;
    [SerializeField] private Vector3 spawnAreaMin = new Vector3(-10, 0.5f, -10);
    [SerializeField] private Vector3 spawnAreaMax = new Vector3(10, 0.5f, 10);
    [SerializeField] private int maxItems = 10;

    private float nextSpawnTime;
    private int currentItemCount = 0;

    private void Update()
    {
        // 서버에서만 아이템 스폰
        if (!IsServer) return;

        if (Time.time >= nextSpawnTime && currentItemCount < maxItems)
        {
            SpawnItem();
            nextSpawnTime = Time.time + spawnInterval;
        }
    }

    private void SpawnItem()
    {
        Vector3 randomPos = new Vector3(
            Random.Range(spawnAreaMin.x, spawnAreaMax.x),
            Random.Range(spawnAreaMin.y, spawnAreaMax.y),
            Random.Range(spawnAreaMin.z, spawnAreaMax.z)
        );

        GameObject item = Instantiate(itemPrefab, randomPos, Quaternion.identity);
        NetworkObject netObj = item.GetComponent<NetworkObject>();
        if (netObj != null)
        {
            netObj.Spawn();
            currentItemCount++;

            // 아이템이 제거될 때 카운트 감소
            item.GetComponent<NetworkObject>().OnDespawn += () => currentItemCount--;
        }
    }

    private void OnDrawGizmosSelected()
    {
        // 스폰 영역 표시
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(
            (spawnAreaMin + spawnAreaMax) / 2,
            spawnAreaMax - spawnAreaMin
        );
    }
}
