/// <summary>
/// 能力组件从 CardData 初始化的同步协议
/// </summary>
public interface IComponentDataBridge
{
    /// <summary>
    /// 从 CardData 同步到能力组件
    /// </summary>
    void SyncFromCardData(CardData data);
}
