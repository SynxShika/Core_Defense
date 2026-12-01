using System;
using UnityEngine;

public class ScrapWallet : MonoBehaviour
{
    [SerializeField] private int startingScrap = 100;
    [SerializeField] private int waveClearBonus = 20;
    [SerializeField] private int bonusPerWave = 5;

    public int Scrap { get; private set; }

    public event Action<int> OnScrapChanged;

    private void Awake()
    {
        Scrap = startingScrap;
    }

    private void OnEnable()
    {
        GameEvents.EnemyKilled += HandleEnemyKilled;
        GameEvents.WaveCleared += HandleWaveCleared;
    }

    private void OnDisable()
    {
        GameEvents.EnemyKilled -= HandleEnemyKilled;
        GameEvents.WaveCleared -= HandleWaveCleared;
    }

    public void Add(int amount)
    {
        if (amount <= 0) return;
        Scrap += amount;
        OnScrapChanged?.Invoke(Scrap);
    }

    public bool TrySpend(int amount)
    {
        if (amount < 0 || amount > Scrap) return false;
        Scrap -= amount;
        OnScrapChanged?.Invoke(Scrap);
        return true;
    }

    private void HandleEnemyKilled(Enemy enemy)
    {
        Add(enemy.ScrapReward);
    }

    private void HandleWaveCleared(int wave)
    {
        Add(waveClearBonus + bonusPerWave * wave);
    }
}
