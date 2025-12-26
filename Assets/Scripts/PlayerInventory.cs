using Unity.Netcode;
using UnityEngine;

public class PlayerInventory : NetworkBehaviour
{
    [SerializeField] private int inventorySize = 20;

    private NetworkList<InventorySlot> inventory;

    public delegate void InventoryChangedDelegate();
    public event InventoryChangedDelegate OnInventoryChanged;

    private void Awake()
    {
        inventory = new NetworkList<InventorySlot>();
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        // 서버에서 인벤토리 초기화
        if (IsServer)
        {
            for (int i = 0; i < inventorySize; i++)
            {
                inventory.Add(new InventorySlot(-1, 0)); // 빈 슬롯
            }
        }

        // 인벤토리 변경 이벤트 구독
        inventory.OnListChanged += OnInventoryListChanged;
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        inventory.OnListChanged -= OnInventoryListChanged;
    }

    private void OnInventoryListChanged(NetworkListEvent<InventorySlot> changeEvent)
    {
        // UI 업데이트
        OnInventoryChanged?.Invoke();
    }

    // 아이템 추가 (서버에서만 호출)
    public bool AddItem(int itemId, int quantity = 1)
    {
        if (!IsServer) return false;

        ItemData itemData = ItemDatabase.Instance.GetItemById(itemId);
        if (itemData == null) return false;

        // 같은 아이템이 있는 슬롯 찾기
        for (int i = 0; i < inventory.Count; i++)
        {
            if (inventory[i].itemId == itemId && inventory[i].quantity < itemData.maxStackSize)
            {
                int newQuantity = Mathf.Min(inventory[i].quantity + quantity, itemData.maxStackSize);
                inventory[i] = new InventorySlot(itemId, newQuantity);

                int remaining = quantity - (newQuantity - inventory[i].quantity);
                if (remaining > 0)
                {
                    return AddItem(itemId, remaining); // 남은 수량 재귀 처리
                }
                return true;
            }
        }

        // 빈 슬롯 찾기
        for (int i = 0; i < inventory.Count; i++)
        {
            if (inventory[i].itemId == -1)
            {
                int addQuantity = Mathf.Min(quantity, itemData.maxStackSize);
                inventory[i] = new InventorySlot(itemId, addQuantity);

                int remaining = quantity - addQuantity;
                if (remaining > 0)
                {
                    return AddItem(itemId, remaining);
                }
                return true;
            }
        }

        Debug.Log("Inventory is full!");
        return false;
    }

    // 아이템 제거 (서버에서만 호출)
    public bool RemoveItem(int slotIndex, int quantity = 1)
    {
        if (!IsServer) return false;
        if (slotIndex < 0 || slotIndex >= inventory.Count) return false;

        InventorySlot slot = inventory[slotIndex];
        if (slot.itemId == -1) return false;

        if (slot.quantity >= quantity)
        {
            int newQuantity = slot.quantity - quantity;
            if (newQuantity <= 0)
            {
                inventory[slotIndex] = new InventorySlot(-1, 0); // 슬롯 비우기
            }
            else
            {
                inventory[slotIndex] = new InventorySlot(slot.itemId, newQuantity);
            }
            return true;
        }

        return false;
    }

    // 인벤토리 슬롯 가져오기
    public InventorySlot GetSlot(int index)
    {
        if (index < 0 || index >= inventory.Count)
            return new InventorySlot(-1, 0);

        return inventory[index];
    }

    public int GetInventorySize()
    {
        return inventory.Count;
    }

    // 클라이언트에서 서버로 아이템 판매 요청
    [Rpc(SendTo.Server)]
    public void SellItemServerRpc(int slotIndex, int quantity)
    {
        if (slotIndex < 0 || slotIndex >= inventory.Count) return;

        InventorySlot slot = inventory[slotIndex];
        if (slot.itemId == -1) return;

        ItemData itemData = ItemDatabase.Instance.GetItemById(slot.itemId);
        if (itemData == null) return;

        if (RemoveItem(slotIndex, quantity))
        {
            int earnedGold = itemData.sellPrice * quantity;
            // 골드 추가 (PlayerGold 컴포넌트가 있다고 가정)
            PlayerGold goldComponent = GetComponent<PlayerGold>();
            if (goldComponent != null)
            {
                goldComponent.AddGold(earnedGold);
            }

            Debug.Log($"Sold {quantity}x {itemData.itemName} for {earnedGold} gold");
        }
    }
}
