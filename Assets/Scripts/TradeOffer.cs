using System;
using Unity.Netcode;

[Serializable]
public struct TradeOffer : INetworkSerializable, IEquatable<TradeOffer>
{
    public ulong sellerId;
    public int itemId;
    public int quantity;
    public int price;
    public int offerId;

    public TradeOffer(ulong sellerId, int itemId, int quantity, int price, int offerId)
    {
        this.sellerId = sellerId;
        this.itemId = itemId;
        this.quantity = quantity;
        this.price = price;
        this.offerId = offerId;
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref sellerId);
        serializer.SerializeValue(ref itemId);
        serializer.SerializeValue(ref quantity);
        serializer.SerializeValue(ref price);
        serializer.SerializeValue(ref offerId);
    }

    public bool Equals(TradeOffer other)
    {
        return sellerId == other.sellerId &&
               itemId == other.itemId &&
               quantity == other.quantity &&
               price == other.price &&
               offerId == other.offerId;
    }
}
