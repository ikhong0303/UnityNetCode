using Unity.Netcode;
using UnityEngine;

public class PlayerUIManager : NetworkBehaviour
{
    [SerializeField] private InventoryUI inventoryUI;
    [SerializeField] private TradingUI tradingUI;

    private PlayerInventory playerInventory;
    private PlayerGold playerGold;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (!IsOwner) return;

        // 플레이어 컴포넌트 가져오기
        playerInventory = GetComponent<PlayerInventory>();
        playerGold = GetComponent<PlayerGold>();

        // UI가 씬에 있는 경우 찾기
        if (inventoryUI == null)
        {
            inventoryUI = FindAnyObjectByType<InventoryUI>();
        }

        if (tradingUI == null)
        {
            tradingUI = FindAnyObjectByType<TradingUI>();
        }

        // UI 초기화
        if (inventoryUI != null && playerInventory != null && playerGold != null)
        {
            inventoryUI.Initialize(playerInventory, playerGold);
        }

        if (tradingUI != null && playerInventory != null)
        {
            tradingUI.Initialize(playerInventory);
        }
    }
}
