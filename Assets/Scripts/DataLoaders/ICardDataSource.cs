using System.Collections.Generic;

/// <summary>
/// 卡牌数据源接口 - 抽象数据来源，实现数据与加载逻辑解耦
/// </summary>
public interface ICardDataSource
{
    /// <summary>
    /// 根据 ID 加载单个卡牌数据
    /// </summary>
    /// <typeparam name="T">卡牌数据类型（必须是 CardData 的子类）</typeparam>
    /// <param name="cardId">卡牌唯一标识符</param>
    /// <returns>卡牌数据对象，未找到则返回 null</returns>
    T LoadCardData<T>(string cardId) where T : CardData;
    
    /// <summary>
    /// 加载指定类别的所有卡牌数据
    /// </summary>
    /// <typeparam name="T">卡牌数据类型（必须是 CardData 的子类）</typeparam>
    /// <param name="category">卡牌大类（Enemy/Action/Scene）</param>
    /// <returns>该类别下所有卡牌数据列表</returns>
    List<T> LoadAllCardsByCategory<T>(CardCategory category) where T : CardData;
    
    /// <summary>
    /// 检查卡牌数据是否存在
    /// </summary>
    /// <param name="cardId">卡牌唯一标识符</param>
    /// <returns>存在返回 true，否则返回 false</returns>
    bool HasCardData(string cardId);
    
    /// <summary>
    /// 预加载所有数据到缓存（可选，用于性能优化）
    /// </summary>
    void PreloadAll();
}
