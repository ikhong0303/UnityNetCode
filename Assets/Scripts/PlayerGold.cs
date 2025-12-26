using Unity.Netcode;
using UnityEngine;

public class PlayerGold : NetworkBehaviour
{
    private NetworkVariable<int> gold = new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public delegate void GoldChangedDelegate(int newGold);
    public event GoldChangedDelegate OnGoldChanged;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        // 골드 변경 이벤트 구독
        gold.OnValueChanged += OnGoldValueChanged;

        // 초기 이벤트 발생
        if (IsOwner)
        {
            OnGoldChanged?.Invoke(gold.Value);
        }
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        gold.OnValueChanged -= OnGoldValueChanged;
    }

    private void OnGoldValueChanged(int oldValue, int newValue)
    {
        if (IsOwner)
        {
            OnGoldChanged?.Invoke(newValue);
        }
    }

    public int GetGold()
    {
        return gold.Value;
    }

    // 서버에서만 호출
    public void AddGold(int amount)
    {
        if (IsServer)
        {
            gold.Value += amount;
        }
    }

    // 서버에서만 호출
    public bool SpendGold(int amount)
    {
        if (!IsServer) return false;

        if (gold.Value >= amount)
        {
            gold.Value -= amount;
            return true;
        }

        return false;
    }
}
