using Unity.Netcode;
using UnityEngine;

public class ItemPickup : NetworkBehaviour
{
    [SerializeField] private int itemId = 1;
    [SerializeField] private int quantity = 1;
    [SerializeField] private float rotationSpeed = 50f;

    private void Update()
    {
        // 아이템이 회전하는 효과
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // 서버에서만 처리
        if (!IsServer) return;

        // 플레이어와 충돌 확인
        if (other.CompareTag("Player"))
        {
            PlayerInventory inventory = other.GetComponent<PlayerInventory>();
            if (inventory != null)
            {
                // 인벤토리에 아이템 추가
                if (inventory.AddItem(itemId, quantity))
                {
                    // 성공적으로 추가되면 아이템 제거
                    GetComponent<NetworkObject>().Despawn();
                    Destroy(gameObject);
                }
            }
        }
    }
}
