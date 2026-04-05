using System;
using UnityEngine;

/// <summary>
/// 生命值能力组件：作为运行时 HP 的唯一写入入口
/// </summary>
public class HealthComponent : MonoBehaviour, IHealthComponent, IComponentDataBridge
{
    [SerializeField] private int maxHp = 1;
    [SerializeField] private int currentHp = 1;

    public int CurrentHp => currentHp;
    public int MaxHp => maxHp;

    public event Action<int> HpChanged;
    public event Action<int> MaxHpChanged;

    public void ChangeHp(int amount)
    {
        SetCurrentHp(currentHp + amount);
    }

    public void SetCurrentHp(int value)
    {
        int clamped = Mathf.Clamp(value, 0, maxHp);
        if (clamped == currentHp)
        {
            return;
        }

        currentHp = clamped;
        HpChanged?.Invoke(currentHp);
    }

    public void SetMaxHp(int value)
    {
        int clampedMax = Mathf.Max(1, value);
        if (clampedMax == maxHp)
        {
            return;
        }

        maxHp = clampedMax;
        MaxHpChanged?.Invoke(maxHp);

        int clampedCurrent = Mathf.Clamp(currentHp, 0, maxHp);
        if (clampedCurrent != currentHp)
        {
            currentHp = clampedCurrent;
            HpChanged?.Invoke(currentHp);
        }
    }

    public void SyncFromCardData(CardData data)
    {
        switch (data)
        {
            case PlayerData playerData:
                maxHp = Mathf.Max(1, playerData.MaxHp);
                currentHp = Mathf.Clamp(playerData.CurrentHp, 0, maxHp);
                break;

            case EnemyData enemyData:
                maxHp = Mathf.Max(1, enemyData.MaxHp);
                currentHp = Mathf.Clamp(enemyData.CurrentHp, 0, maxHp);
                break;

            default:
                return;
        }

        MaxHpChanged?.Invoke(maxHp);
        HpChanged?.Invoke(currentHp);
    }

    public void SyncToCardData(CardData data)
    {
        switch (data)
        {
            case PlayerData playerData:
                playerData.MaxHp = maxHp;
                playerData.CurrentHp = currentHp;
                break;

            case EnemyData enemyData:
                enemyData.MaxHp = maxHp;
                enemyData.CurrentHp = currentHp;
                break;
        }
    }
}
