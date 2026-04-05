using System;

/// <summary>
/// 行动点消耗展示层通用数据源接口。
/// </summary>
public interface IActionCostPresentationSource
{
    int ApCost { get; }

    event Action<int> ApCostChanged;
}
