using System;

/// <summary>
/// AP 展示层通用数据源接口。
/// </summary>
public interface IApPresentationSource
{
    int CurrentAp { get; }
    int MaxAp { get; }

    event Action<int> ApChanged;
    event Action<int> MaxApChanged;
}
