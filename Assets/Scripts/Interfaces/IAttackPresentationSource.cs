using System;

/// <summary>
/// 攻击力展示层通用数据源接口。
/// </summary>
public interface IAttackPresentationSource
{
    int Attack { get; }

    event Action<int> AttackChanged;
}
