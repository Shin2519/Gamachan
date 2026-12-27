using UnityEngine;
using System.Collections.Generic;
public class PoolManagement : MonoBehaviour
{
    public static PoolManagement Instance;

    [SerializeField] private Coin[] CoinPrefab;

    [SerializeField] private int InitialPoolSize;

    [SerializeField] Transform GamaPos;

    [SerializeField] Vector3 OffSet;

    private Dictionary<int, ObjectPool<Coin>> Pools = new();

    private void Awake()
    {
        Instance = this;
    }
    public void CoinInitialize()
    {
        foreach (var prefab in CoinPrefab)
        {
            int yen = prefab.Yen;
            Pools[yen] = new ObjectPool<Coin>(prefab, InitialPoolSize);
        }
    }
    public void Spawn(int yen)
    {
        if (!Pools.TryGetValue(yen, out var pool))
        {
            Debug.LogWarning($"���z {yen} �̃v�[��������܂���");
            return;
        }

        Coin coin = pool.Get();
        coin.transform.position = GamaPos.position + OffSet;
        coin.Initialize(c => OnCoinReturned(c, pool));
    }

    private void OnCoinReturned(Coin coin, ObjectPool<Coin> pool)
    {
        AudioManager.Instance.PlaySE(AudioManager.Instance.SE[5]);

        pool.Return(coin);
    }
}
