using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TradeOfferUI : MonoBehaviour
{
    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI quantityText;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private Button buyButton;
    [SerializeField] private Button cancelButton;

    private TradeOffer tradeOffer;
    private ulong localPlayerId;

    public void Setup(TradeOffer offer, ulong playerId)
    {
        tradeOffer = offer;
        localPlayerId = playerId;

        ItemData itemData = ItemDatabase.Instance.GetItemById(offer.itemId);
        if (itemData != null)
        {
            if (itemIcon != null) itemIcon.sprite = itemData.icon;
            if (itemNameText != null) itemNameText.text = itemData.itemName;
            if (quantityText != null) quantityText.text = $"x{offer.quantity}";
            if (priceText != null) priceText.text = $"{offer.price}G";
        }

        // 자신의 거래인지 확인
        bool isOwnOffer = offer.sellerId == localPlayerId;

        if (buyButton != null)
        {
            buyButton.gameObject.SetActive(!isOwnOffer);
            buyButton.onClick.RemoveAllListeners();
            buyButton.onClick.AddListener(OnBuyButtonClicked);
        }

        if (cancelButton != null)
        {
            cancelButton.gameObject.SetActive(isOwnOffer);
            cancelButton.onClick.RemoveAllListeners();
            cancelButton.onClick.AddListener(OnCancelButtonClicked);
        }
    }

    private void OnBuyButtonClicked()
    {
        if (TradingSystem.Instance != null)
        {
            TradingSystem.Instance.PurchaseTradeOfferServerRpc(tradeOffer.offerId);
        }
    }

    private void OnCancelButtonClicked()
    {
        if (TradingSystem.Instance != null)
        {
            TradingSystem.Instance.CancelTradeOfferServerRpc(tradeOffer.offerId);
        }
    }
}
