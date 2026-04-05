/// <summary>
/// 能力组件与 CardData 的双向同步协议
/// </summary>
public interface IComponentDataBridge
{
    /// <summary>
    /// 从 CardData 同步到能力组件
    /// </summary>
    void SyncFromCardData(CardData data);

    /// <summary>
    /// 将能力组件状态回写到 CardData
    /// </summary>
    void SyncToCardData(CardData data);
}
