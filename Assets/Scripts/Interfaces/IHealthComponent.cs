using System;

/// <summary>
/// 生命值能力接口
/// </summary>
public interface IHealthComponent : IComponentDataBridge
{
    int CurrentHp { get; }
    int MaxHp { get; }

    event Action<int> HpChanged;
    event Action<int> MaxHpChanged;

    void ChangeHp(int amount);
    void SetCurrentHp(int value);
    void SetMaxHp(int value);
}
