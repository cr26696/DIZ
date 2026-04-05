using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 卡牌对象提供者 - 根据卡牌数据提供对应的显示样式预制体并实例化
/// </summary>
public class CardObjectProvider : MonoBehaviour
{
    [Header("Card Prototypes")]
    [Tooltip("行动卡通用预制体")]
    public GameObject actionCardPrototype;
    
    [Tooltip("敌人卡通用预制体")]
    public GameObject enemyCardPrototype;
    
    [Tooltip("场景卡通用预制体")]
    public GameObject locationCardPrototype;
    
    private Dictionary<CardCategory, GameObject> _prototypeCache;
    
    /// <summary>
    /// 单例实例
    /// </summary>
    private static CardObjectProvider _instance;
    public static CardObjectProvider Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<CardObjectProvider>();
                if (_instance == null)
                {
                    Debug.LogError("CardObjectProvider 未找到！请确保场景中存在挂载该脚本的对象。");
                }
            }
            return _instance;
        }
    }

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        _instance = this;
        InitializePrototypeCache();
    }
    
    /// <summary>
    /// 初始化预制体缓存
    /// </summary>
    private void InitializePrototypeCache()
    {
        _prototypeCache = new Dictionary<CardCategory, GameObject>();
        
        if (actionCardPrototype != null)
            _prototypeCache[CardCategory.Action] = actionCardPrototype;
        
        if (enemyCardPrototype != null)
            _prototypeCache[CardCategory.Enemy] = enemyCardPrototype;
        
        if (locationCardPrototype != null)
            _prototypeCache[CardCategory.Location] = locationCardPrototype;
        
        Debug.Log($"[CardObjectProvider] 已缓存 {_prototypeCache.Count} 个卡牌原型");
    }
    
    /// <summary>
    /// 根据卡牌数据创建并返回一个已初始化的卡牌对象
    /// </summary>
    /// <param name="data">卡牌数据</param>
    /// <param name="parent">父节点</param>
    /// <returns>创建的卡牌组件，失败返回 null</returns>
    public Card CreateObject(CardData data, Transform parent)
    {
        if (data == null)
        {
            Debug.LogError("[CardObjectProvider] 卡牌数据为空");
            return null;
        }
        
        // 1. 根据类别获取预制体
        if (!_prototypeCache.TryGetValue(data.Category, out GameObject prototype))
        {
            Debug.LogError($"[CardObjectProvider] 未找到类别 {data.Category} 的预制体");
            return null;
        }
        
        // 2. 实例化预制体
        GameObject cardObj = Instantiate(prototype, parent);
        cardObj.name = $"{data.CardId}_Instance";
        
        // 3. 获取卡牌组件并注入数据
        Card cardComponent = cardObj.GetComponent<Card>();
        if (cardComponent == null)
        {
            Debug.LogError($"[CardObjectProvider] 预制体 {prototype.name} 缺少 Card 组件");
            Destroy(cardObj);
            return null;
        }
        
        // 4. 通过反射调用 InitializeWithData（因为 Card 是泛型基类）
        var methodInfo = cardComponent.GetType().GetMethod("InitializeWithData");
        if (methodInfo != null)
        {
            methodInfo.Invoke(cardComponent, new object[] { data });
        }
        
        // 5. 触发 UI 刷新
        var cardView = cardObj.GetComponent<CardView>();
        if (cardView != null)
        {
            cardView.Refresh(data);
        }
        else
        {
            Debug.LogWarning($"[CardObjectProvider] 卡牌 {data.CardId} 缺少 CardView 组件，UI 将不会显示");
        }
        
        return cardComponent;
    }
}
