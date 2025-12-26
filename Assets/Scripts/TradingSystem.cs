using Unity.Netcode;
using UnityEngine;
using System.Collections.Generic;

public class TradingSystem : NetworkBehaviour
{
    public static TradingSystem Instance { get; private set; }

    private NetworkList<TradeOffer> tradeOffers;
    private int nextOfferId = 0;

    public delegate void TradeOffersChangedDelegate();
    public event TradeOffersChangedDelegate OnTradeOffersChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            tradeOffers = new NetworkList<TradeOffer>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        tradeOffers.OnListChanged += OnTradeOfferListChanged;
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        tradeOffers.OnListChanged -= OnTradeOfferListChanged;
    }

    private void OnTradeOfferListChanged(NetworkListEvent<TradeOffer> changeEvent)
    {
        OnTradeOffersChanged?.Invoke();
    }

    // 거래 등록 (클라이언트 -> 서버)
    [Rpc(SendTo.Server)]
    public void CreateTradeOfferServerRpc(int slotIndex, int quantity, int price, RpcParams rpcParams = default)
    {
        ulong clientId = rpcParams.Receive.SenderClientId;

        // 판매자 찾기
        NetworkObject sellerObj = NetworkManager.Singleton.ConnectedClients[clientId].PlayerObject;
        if (sellerObj == null) return;

        PlayerInventory inventory = sellerObj.GetComponent<PlayerInventory>();
        if (inventory == null) return;

        InventorySlot slot = inventory.GetSlot(slotIndex);
        if (slot.itemId == -1 || slot.quantity < quantity) return;

        // 아이템 제거
        if (inventory.RemoveItem(slotIndex, quantity))
        {
            // 거래 등록
            TradeOffer offer = new TradeOffer(clientId, slot.itemId, quantity, price, nextOfferId++);
            tradeOffers.Add(offer);

            Debug.Log($"Trade offer created: {quantity}x Item#{slot.itemId} for {price} gold");
        }
    }

    // 거래 구매 (클라이언트 -> 서버)
    [Rpc(SendTo.Server)]
    public void PurchaseTradeOfferServerRpc(int offerId, RpcParams rpcParams = default)
    {
        ulong buyerId = rpcParams.Receive.SenderClientId;

        // 거래 찾기
        TradeOffer offer = default;
        int offerIndex = -1;

        for (int i = 0; i < tradeOffers.Count; i++)
        {
            if (tradeOffers[i].offerId == offerId)
            {
                offer = tradeOffers[i];
                offerIndex = i;
                break;
            }
        }

        if (offerIndex == -1)
        {
            Debug.Log("Trade offer not found");
            return;
        }

        // 자기 자신의 거래는 구매 불가
        if (offer.sellerId == buyerId)
        {
            Debug.Log("Cannot buy your own offer");
            return;
        }

        // 구매자 찾기
        if (!NetworkManager.Singleton.ConnectedClients.ContainsKey(buyerId))
        {
            Debug.Log("Buyer not found");
            return;
        }

        NetworkObject buyerObj = NetworkManager.Singleton.ConnectedClients[buyerId].PlayerObject;
        if (buyerObj == null) return;

        PlayerGold buyerGold = buyerObj.GetComponent<PlayerGold>();
        PlayerInventory buyerInventory = buyerObj.GetComponent<PlayerInventory>();

        if (buyerGold == null || buyerInventory == null) return;

        // 골드 확인 및 차감
        if (!buyerGold.SpendGold(offer.price))
        {
            Debug.Log("Not enough gold");
            return;
        }

        // 구매자 인벤토리에 아이템 추가
        if (buyerInventory.AddItem(offer.itemId, offer.quantity))
        {
            // 판매자에게 골드 추가
            if (NetworkManager.Singleton.ConnectedClients.ContainsKey(offer.sellerId))
            {
                NetworkObject sellerObj = NetworkManager.Singleton.ConnectedClients[offer.sellerId].PlayerObject;
                if (sellerObj != null)
                {
                    PlayerGold sellerGold = sellerObj.GetComponent<PlayerGold>();
                    if (sellerGold != null)
                    {
                        sellerGold.AddGold(offer.price);
                    }
                }
            }

            // 거래 제거
            tradeOffers.RemoveAt(offerIndex);

            Debug.Log($"Trade completed: {offer.quantity}x Item#{offer.itemId} for {offer.price} gold");
        }
        else
        {
            // 인벤토리가 가득 차서 실패한 경우 골드 환불
            buyerGold.AddGold(offer.price);
            Debug.Log("Buyer inventory is full");
        }
    }

    // 거래 취소 (클라이언트 -> 서버)
    [Rpc(SendTo.Server)]
    public void CancelTradeOfferServerRpc(int offerId, RpcParams rpcParams = default)
    {
        ulong clientId = rpcParams.Receive.SenderClientId;

        // 거래 찾기
        TradeOffer offer = default;
        int offerIndex = -1;

        for (int i = 0; i < tradeOffers.Count; i++)
        {
            if (tradeOffers[i].offerId == offerId)
            {
                offer = tradeOffers[i];
                offerIndex = i;
                break;
            }
        }

        if (offerIndex == -1 || offer.sellerId != clientId) return;

        // 판매자에게 아이템 반환
        NetworkObject sellerObj = NetworkManager.Singleton.ConnectedClients[clientId].PlayerObject;
        if (sellerObj != null)
        {
            PlayerInventory inventory = sellerObj.GetComponent<PlayerInventory>();
            if (inventory != null)
            {
                inventory.AddItem(offer.itemId, offer.quantity);
            }
        }

        // 거래 제거
        tradeOffers.RemoveAt(offerIndex);
    }

    public List<TradeOffer> GetAllOffers()
    {
        List<TradeOffer> offers = new List<TradeOffer>();
        foreach (var offer in tradeOffers)
        {
            offers.Add(offer);
        }
        return offers;
    }
}
