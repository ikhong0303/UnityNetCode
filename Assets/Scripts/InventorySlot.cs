using System;
using Unity.Netcode;

[Serializable]
public struct InventorySlot : INetworkSerializable, IEquatable<InventorySlot>
{
    public int itemId;
    public int quantity;

    public InventorySlot(int itemId, int quantity)
    {
        this.itemId = itemId;
        this.quantity = quantity;
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref itemId);
        serializer.SerializeValue(ref quantity);
    }

    public bool Equals(InventorySlot other)
    {
        return itemId == other.itemId && quantity == other.quantity;
    }
}
