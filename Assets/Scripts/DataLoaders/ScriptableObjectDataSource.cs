using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ScriptableObject 数据源实现
/// 从 Resources 目录加载 CardSO 资产，构建缓存字典
/// </summary>
public class ScriptableObjectDataSource : ICardDataSource
{
    private Dictionary<string, CardData> _cache = new Dictionary<string, CardData>();
    
    /// <summary>
    /// 预加载所有 SO 资产到缓存
    /// </summary>
    public void PreloadAll()
    {
        Debug.Log("[ScriptableObjectDataSource] 开始预加载卡牌数据...");
        _cache.Clear();
        
        // 加载所有 ActionCardSO
        var actionSOs = Resources.LoadAll<ActionCardSO>("CardData/Actions");
        foreach (var so in actionSOs)
        {
            if (so.Data != null && !string.IsNullOrEmpty(so.Data.CardId))
            {
                // 强制修正 Category，确保与 SO 类型一致
                so.Data.Category = CardCategory.Action;
                _cache[so.Data.CardId] = so.Data;
            }
        }
        
        // 加载所有 EnemyCardSO
        var enemySOs = Resources.LoadAll<EnemyCardSO>("CardData/Enemies");
        foreach (var so in enemySOs)
        {
            if (so.Data != null && !string.IsNullOrEmpty(so.Data.CardId))
            {
                // 强制修正 Category
                so.Data.Category = CardCategory.Enemy;
                _cache[so.Data.CardId] = so.Data;
            }
        }
        
        // 加载所有 SceneCardSO
        var sceneSOs = Resources.LoadAll<SceneCardSO>("CardData/Locations");
        foreach (var so in sceneSOs)
        {
            if (so.Data != null && !string.IsNullOrEmpty(so.Data.CardId))
            {
                // 强制修正 Category
                so.Data.Category = CardCategory.Location;
                _cache[so.Data.CardId] = so.Data;
            }
        }
        // TODO add Map SO
        Debug.Log($"[ScriptableObjectDataSource] 预加载完成，共 {_cache.Count} 张卡牌");
    }
    
    /// <summary>
    /// 根据 ID 加载单个卡牌数据
    /// </summary>
    public T LoadCardData<T>(string cardId) where T : CardData
    {
        if (!_cache.ContainsKey(cardId))
        {
            Debug.LogWarning($"[ScriptableObjectDataSource] 未找到卡牌: {cardId}");
            return null;
        }
        
        var data = _cache[cardId];
        if (data is T typedData)
        {
            return typedData;
        }
        
        Debug.LogError($"[ScriptableObjectDataSource] 卡牌 {cardId} 类型不匹配，期望 {typeof(T).Name}，实际 {data.GetType().Name}");
        return null;
    }
    
    /// <summary>
    /// 加载指定类别的所有卡牌数据
    /// </summary>
    public List<T> LoadAllCardsByCategory<T>(CardCategory category) where T : CardData
    {
        var result = new List<T>();
        
        foreach (var kvp in _cache)
        {
            if (kvp.Value.Category == category && kvp.Value is T typedData)
            {
                result.Add(typedData);
            }
        }
        
        return result;
    }
    
    /// <summary>
    /// 检查卡牌数据是否存在
    /// </summary>
    public bool HasCardData(string cardId)
    {
        return _cache.ContainsKey(cardId);
    }
}
