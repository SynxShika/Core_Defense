using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AchievementTracker : MonoBehaviour
{
    [SerializeField] private TMP_Text killsText;
    [SerializeField] private TMP_Text toastText;
    [SerializeField] private float toastDuration = 3f;

    private readonly HashSet<string> _unlocked = new HashSet<string>();
    private int _kills;
    private int _turretsPlaced;
    private float _toastEndTime;

    private void OnEnable()
    {
        GameEvents.EnemyKilled += HandleEnemyKilled;
        GameEvents.WaveCleared += HandleWaveCleared;
        GameEvents.TurretPlaced += HandleTurretPlaced;
    }

    private void OnDisable()
    {
        GameEvents.EnemyKilled -= HandleEnemyKilled;
        GameEvents.WaveCleared -= HandleWaveCleared;
        GameEvents.TurretPlaced -= HandleTurretPlaced;
    }

    private void Start()
    {
        RefreshKills();
        if (toastText != null) toastText.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (toastText != null && toastText.gameObject.activeSelf && Time.unscaledTime >= _toastEndTime)
            toastText.gameObject.SetActive(false);
    }

    private void HandleEnemyKilled(Enemy enemy)
    {
        _kills++;
        RefreshKills();

        if (_kills == 1) Unlock("First Blood");
        if (_kills == 25) Unlock("Pest Control - 25 kills");
        if (_kills == 100) Unlock("Exterminator - 100 kills");
    }

    private void HandleTurretPlaced()
    {
        _turretsPlaced++;

        if (_turretsPlaced == 1) Unlock("Engineer - first turret");
        if (_turretsPlaced == 8) Unlock("Fortress - 8 turrets built");
    }

    private void HandleWaveCleared(int wave)
    {
        if (wave == 5) Unlock("Halfway There");
        if (GameManager.HasInstance && wave >= GameManager.Instance.TotalWaves) Unlock("Core Defender");
    }

    private void RefreshKills()
    {
        if (killsText != null) killsText.text = $"Kills: {_kills}";
    }

    private void Unlock(string title)
    {
        if (!_unlocked.Add(title)) return;
        if (toastText == null) return;

        toastText.text = $"Achievement unlocked: {title}";
        toastText.gameObject.SetActive(true);
        _toastEndTime = Time.unscaledTime + toastDuration;
    }
}
