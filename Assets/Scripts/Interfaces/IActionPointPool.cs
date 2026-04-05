/// <summary>
/// 行动点资源池接口。
/// 供可消耗/恢复 AP 的实体实现。
/// </summary>
public interface IActionPointPool
{
    int CurrentAp { get; }
    int MaxAp { get; }

    bool TrySpendAp(int amount);
    void GainAp(int amount);
}
