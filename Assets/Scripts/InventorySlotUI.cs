using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI quantityText;
    [SerializeField] private Button sellButton;

    private int slotIndex;
    private PlayerInventory playerInventory;

    public void Setup(int index, PlayerInventory inventory)
    {
        slotIndex = index;
        playerInventory = inventory;

        if (sellButton != null)
        {
            sellButton.onClick.AddListener(OnSellButtonClicked);
        }
    }

    public void UpdateSlot(InventorySlot slot)
    {
        if (slot.itemId == -1)
        {
            // 빈 슬롯
            if (iconImage != null) iconImage.enabled = false;
            if (quantityText != null) quantityText.text = "";
            if (sellButton != null) sellButton.gameObject.SetActive(false);
        }
        else
        {
            // 아이템이 있는 슬롯
            ItemData itemData = ItemDatabase.Instance.GetItemById(slot.itemId);
            if (itemData != null)
            {
                if (iconImage != null)
                {
                    iconImage.enabled = true;
                    iconImage.sprite = itemData.icon;
                }

                if (quantityText != null)
                {
                    quantityText.text = slot.quantity > 1 ? slot.quantity.ToString() : "";
                }

                if (sellButton != null)
                {
                    sellButton.gameObject.SetActive(true);
                }
            }
        }
    }

    private void OnSellButtonClicked()
    {
        if (playerInventory != null)
        {
            InventorySlot slot = playerInventory.GetSlot(slotIndex);
            if (slot.itemId != -1)
            {
                // 1개만 판매
                playerInventory.SellItemServerRpc(slotIndex, 1);
            }
        }
    }
}
