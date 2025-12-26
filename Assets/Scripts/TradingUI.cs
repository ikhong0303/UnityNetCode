using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using Unity.Netcode;

public class TradingUI : MonoBehaviour
{
    [Header("Trading Panel")]
    [SerializeField] private GameObject tradingPanel;
    [SerializeField] private GameObject offerPrefab;
    [SerializeField] private Transform offerContainer;
    [SerializeField] private KeyCode toggleKey = KeyCode.T;

    [Header("Sell Panel")]
    [SerializeField] private GameObject sellPanel;
    [SerializeField] private TMP_InputField slotIndexInput;
    [SerializeField] private TMP_InputField quantityInput;
    [SerializeField] private TMP_InputField priceInput;
    [SerializeField] private Button createOfferButton;

    private PlayerInventory playerInventory;
    private List<GameObject> offerUIList = new List<GameObject>();

    private void Start()
    {
        if (tradingPanel != null)
        {
            tradingPanel.SetActive(false);
        }

        if (sellPanel != null)
        {
            sellPanel.SetActive(false);
        }

        if (createOfferButton != null)
        {
            createOfferButton.onClick.AddListener(OnCreateOfferButtonClicked);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleTrading();
        }
    }

    public void Initialize(PlayerInventory inventory)
    {
        playerInventory = inventory;

        if (TradingSystem.Instance != null)
        {
            TradingSystem.Instance.OnTradeOffersChanged += UpdateTradeOffers;
            UpdateTradeOffers();
        }
    }

    private void OnDestroy()
    {
        if (TradingSystem.Instance != null)
        {
            TradingSystem.Instance.OnTradeOffersChanged -= UpdateTradeOffers;
        }
    }

    private void UpdateTradeOffers()
    {
        // 기존 UI 제거
        foreach (GameObject offerUI in offerUIList)
        {
            Destroy(offerUI);
        }
        offerUIList.Clear();

        if (TradingSystem.Instance == null || offerContainer == null || offerPrefab == null)
            return;

        // 새 거래 UI 생성
        List<TradeOffer> offers = TradingSystem.Instance.GetAllOffers();
        ulong localPlayerId = NetworkManager.Singleton.LocalClientId;

        foreach (TradeOffer offer in offers)
        {
            GameObject offerUI = Instantiate(offerPrefab, offerContainer);
            TradeOfferUI offerUIScript = offerUI.GetComponent<TradeOfferUI>();
            if (offerUIScript != null)
            {
                offerUIScript.Setup(offer, localPlayerId);
            }
            offerUIList.Add(offerUI);
        }
    }

    private void OnCreateOfferButtonClicked()
    {
        if (playerInventory == null || TradingSystem.Instance == null) return;

        // 입력값 파싱
        if (!int.TryParse(slotIndexInput.text, out int slotIndex)) return;
        if (!int.TryParse(quantityInput.text, out int quantity)) return;
        if (!int.TryParse(priceInput.text, out int price)) return;

        if (quantity <= 0 || price <= 0) return;

        // 거래 등록 요청
        TradingSystem.Instance.CreateTradeOfferServerRpc(slotIndex, quantity, price);

        // 입력 필드 초기화
        slotIndexInput.text = "";
        quantityInput.text = "";
        priceInput.text = "";

        // 판매 패널 닫기
        if (sellPanel != null)
        {
            sellPanel.SetActive(false);
        }
    }

    public void ToggleTrading()
    {
        if (tradingPanel != null)
        {
            tradingPanel.SetActive(!tradingPanel.activeSelf);
        }
    }

    public void ToggleSellPanel()
    {
        if (sellPanel != null)
        {
            sellPanel.SetActive(!sellPanel.activeSelf);
        }
    }
}
