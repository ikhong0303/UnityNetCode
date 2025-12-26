using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private GameObject slotPrefab;
    [SerializeField] private Transform slotContainer;
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private KeyCode toggleKey = KeyCode.I;

    private PlayerInventory playerInventory;
    private PlayerGold playerGold;
    private List<InventorySlotUI> slotUIList = new List<InventorySlotUI>();

    private void Start()
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleInventory();
        }
    }

    public void Initialize(PlayerInventory inventory, PlayerGold gold)
    {
        playerInventory = inventory;
        playerGold = gold;

        // 인벤토리 슬롯 생성
        CreateInventorySlots();

        // 이벤트 구독
        playerInventory.OnInventoryChanged += UpdateInventoryUI;
        if (playerGold != null)
        {
            playerGold.OnGoldChanged += UpdateGoldUI;
            UpdateGoldUI(playerGold.GetGold());
        }

        // 초기 UI 업데이트
        UpdateInventoryUI();
    }

    private void OnDestroy()
    {
        if (playerInventory != null)
        {
            playerInventory.OnInventoryChanged -= UpdateInventoryUI;
        }

        if (playerGold != null)
        {
            playerGold.OnGoldChanged -= UpdateGoldUI;
        }
    }

    private void CreateInventorySlots()
    {
        if (slotContainer == null || slotPrefab == null) return;

        // 기존 슬롯 제거
        foreach (Transform child in slotContainer)
        {
            Destroy(child.gameObject);
        }
        slotUIList.Clear();

        // 새 슬롯 생성
        int inventorySize = playerInventory.GetInventorySize();
        for (int i = 0; i < inventorySize; i++)
        {
            GameObject slotObj = Instantiate(slotPrefab, slotContainer);
            InventorySlotUI slotUI = slotObj.GetComponent<InventorySlotUI>();
            if (slotUI != null)
            {
                slotUI.Setup(i, playerInventory);
                slotUIList.Add(slotUI);
            }
        }
    }

    private void UpdateInventoryUI()
    {
        for (int i = 0; i < slotUIList.Count; i++)
        {
            InventorySlot slot = playerInventory.GetSlot(i);
            slotUIList[i].UpdateSlot(slot);
        }
    }

    private void UpdateGoldUI(int newGold)
    {
        if (goldText != null)
        {
            goldText.text = $"Gold: {newGold}";
        }
    }

    public void ToggleInventory()
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(!inventoryPanel.activeSelf);
        }
    }
}
