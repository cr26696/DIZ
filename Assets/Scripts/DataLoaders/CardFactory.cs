using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 卡牌工厂 - 负责根据 cardId 从数据源加载数据并实例化卡牌对象
/// </summary>
public class CardFactory
{
    private ICardDataSource _dataSource;
    private Dictionary<CardCategory, GameObject> _prefabCache = new Dictionary<CardCategory, GameObject>();
    
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="dataSource">数据源实例</param>
    public CardFactory(ICardDataSource dataSource)
    {
        _dataSource = dataSource;
        InitializePrefabCache();
    }
    
    /// <summary>
    /// 初始化预制体缓存
    /// </summary>
    private void InitializePrefabCache()
    {
        // TODO: 预制体路径待配置，当前使用占位路径
        // 实际使用时需确保预制体存在于 Resources/Prefabs/Cards/ 目录
        _prefabCache[CardCategory.Action] = Resources.Load<GameObject>("Prefabs/Cards/ActionCard");
        _prefabCache[CardCategory.Enemy] = Resources.Load<GameObject>("Prefabs/Cards/EnemyCard");
        _prefabCache[CardCategory.Location] = Resources.Load<GameObject>("Prefabs/Cards/LocationCard");
        
        // 验证预制体是否加载成功
        foreach (var kvp in _prefabCache)
        {
            if (kvp.Value == null)
            {
                Debug.LogWarning($"[CardFactory] 未找到预制体: Prefabs/Cards/{kvp.Key}Card");
            }
        }
    }
    
    /// <summary>
    /// 根据 cardId 创建卡牌对象
    /// </summary>
    /// <param name="cardId">卡牌唯一标识符</param>
    /// <param name="parent">父节点（可选）</param>
    /// <returns>创建的卡牌对象，失败返回 null</returns>
    public Card CreateCard(string cardId, Transform parent = null)
    {
        if (!_dataSource.HasCardData(cardId))
        {
            Debug.LogError($"[CardFactory] 卡牌数据不存在: {cardId}");
            return null;
        }
        
        // 1. 确定卡牌类别（通过 ID 前缀或查询数据）
        var category = DetermineCategory(cardId);
        
        // 2. 获取对应预制体
        if (!_prefabCache.ContainsKey(category) || _prefabCache[category] == null)
        {
            Debug.LogError($"[CardFactory] 预制体未配置: {category}");
            return null;
        }
        
        var prefab = _prefabCache[category];
        
        // 3. 实例化预制体
        var instance = Object.Instantiate(prefab, parent);
        instance.name = $"{cardId}_Instance";
        
        // 4. 重置 Transform
        instance.transform.localPosition = Vector3.zero;
        instance.transform.localRotation = Quaternion.identity;
        instance.transform.localScale = Vector3.one;
        
        // 5. 根据类别加载数据并初始化
        var card = instance.GetComponent<Card>();
        if (card == null)
        {
            Debug.LogError($"[CardFactory] 预制体缺少 Card 组件: {prefab.name}");
            Object.Destroy(instance);
            return null;
        }
        
        InitializeCardWithData(card, cardId, category);
        
        return card;
    }
    
    /// <summary>
    /// 根据 cardId 前缀确定卡牌类别
    /// </summary>
    private CardCategory DetermineCategory(string cardId)
    {
        if (cardId.StartsWith("action_"))
            return CardCategory.Action;
        else if (cardId.StartsWith("enemy_"))
            return CardCategory.Enemy;
        else if (cardId.StartsWith("scene_") || cardId.StartsWith("location_"))
            return CardCategory.Location;
        
        // 默认尝试从数据源查询
        Debug.LogWarning($"[CardFactory] 无法从 ID 判断类别: {cardId}，默认为 Action");
        return CardCategory.Action;
    }
    
    /// <summary>
    /// 根据类别初始化卡牌数据
    /// </summary>
    private void InitializeCardWithData(Card card, string cardId, CardCategory category)
    {
        switch (category)
        {
            case CardCategory.Action:
                var actionCard = card as ActionCard;
                if (actionCard != null)
                {
                    var data = _dataSource.LoadCardData<ActionData>(cardId);
                    if (data != null)
                    {
                        actionCard.InitializeWithData(data);
                    }
                }
                break;
                
            case CardCategory.Enemy:
                var enemyCard = card as EnemyCard;
                if (enemyCard != null)
                {
                    var data = _dataSource.LoadCardData<EnemyData>(cardId);
                    if (data != null)
                    {
                        enemyCard.InitializeWithData(data);
                    }
                }
                break;
                
            case CardCategory.Location:
                var locationCard = card as LocationCard;
                if (locationCard != null)
                {
                    var data = _dataSource.LoadCardData<SceneData>(cardId);
                    if (data != null)
                    {
                        locationCard.InitializeWithData(data);
                    }
                }
                break;
        }
    }
}
