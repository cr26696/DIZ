using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 发牌管理器 - 负责在每回合向手牌区域发放卡牌
/// </summary>
public class CardDealer : MonoBehaviour
{
    [Header("References")]
    [Tooltip("手牌区域的父节点（BottomPanel_HandAreat）")]
    public Transform handAreaParent;
    
    [Header("Card Prefabs")]
    [Tooltip("攻击牌预制体")]
    public Card attackCardPrefab;
    
    [Tooltip("行动牌预制体")]
    public Card actionCardPrefab;
    
    [Tooltip("支援牌预制体")]
    public Card supportCardPrefab;
    
    [Header("Deal Settings")]
    [Tooltip("每回合发放的卡牌数量")]
    public int cardsPerTurn = 3;
    
    /// <summary>
    /// 单例实例
    /// </summary>
    private static CardDealer _instance;
    public static CardDealer Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<CardDealer>();
                if (_instance == null)
                {
                    Debug.LogError("CardDealer 未找到！请确保场景中存在 CardDealer 对象。");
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
    }

    void Start()
    {
        // 游戏开始时发一次牌
        DealCardsForTurn();
    }

    /// <summary>
    /// 为当前回合发放卡牌（调用此方法会先清空手牌）
    /// </summary>
    public void DealCardsForTurn()
    {
        if (handAreaParent == null)
        {
            Debug.LogError("Hand Area Parent 未设置！请在 Inspector 中指定 BottomPanel_HandAreat 节点。");
            return;
        }
        
        // 1. 清空现有手牌
        ClearHandArea();
        
        // 2. 收集所有可用的卡牌预制体
        List<Card> availableCardPrefabs = new List<Card>();
        
        if (attackCardPrefab != null) availableCardPrefabs.Add(attackCardPrefab);
        if (actionCardPrefab != null) availableCardPrefabs.Add(actionCardPrefab);
        if (supportCardPrefab != null) availableCardPrefabs.Add(supportCardPrefab);
        
        if (availableCardPrefabs.Count == 0)
        {
            Debug.LogError("没有设置任何卡牌预制体！请至少设置一种卡牌类型。");
            return;
        }
        
        // 3. 随机发放指定数量的卡牌
        for (int i = 0; i < cardsPerTurn; i++)
        {
            // 从可用预制体中随机选择一个
            Card randomCardPrefab = availableCardPrefabs[Random.Range(0, availableCardPrefabs.Count)];
            SpawnCard(randomCardPrefab);
        }
        
        Debug.Log($"已为本回合发放 {cardsPerTurn} 张随机卡牌");
    }

    /// <summary>
    /// 在手牌区域生成一张卡牌
    /// </summary>
    private void SpawnCard(Card cardPrefab)
    {
        // 实例化卡牌预制体
        Card newCard = Instantiate(cardPrefab, handAreaParent);
        
        // 重置局部坐标和旋转（符合 Unity UI 动态布局规范）
        newCard.transform.localPosition = Vector3.zero;
        newCard.transform.localRotation = Quaternion.identity;
        newCard.transform.localScale = Vector3.one;
        
        // 确保卡牌的父对象是手牌区域
        newCard.transform.SetParent(handAreaParent, false);
    }

    /// <summary>
    /// 清空手牌区域的所有卡牌
    /// </summary>
    public void ClearHandArea()
    {
        if (handAreaParent == null) return;
        
        // 遍历所有子对象并销毁
        for (int i = handAreaParent.childCount - 1; i >= 0; i--)
        {
            Transform child = handAreaParent.GetChild(i);
            
            // 如果是运行时生成的卡牌，则销毁
            #if UNITY_EDITOR
            if (!UnityEditor.PrefabUtility.IsPartOfPrefabAsset(child.gameObject))
            {
                Destroy(child.gameObject);
            }
            #else
            Destroy(child.gameObject);
            #endif
        }
        
        Debug.Log("手牌区域已清空");
    }

    /// <summary>
    /// 手动添加一张指定类型的卡牌到当前手牌（不清空现有手牌）
    /// </summary>
    public void AddCardToHand(Card.CardType type)
    {
        Card cardPrefab = GetCardPrefab(type);
        if (cardPrefab != null)
        {
            SpawnCard(cardPrefab);
        }
    }

    /// <summary>
    /// 根据卡牌类型获取对应的预制体
    /// </summary>
    private Card GetCardPrefab(Card.CardType type)
    {
        switch (type)
        {
            case Card.CardType.Attack:
                return attackCardPrefab;
            case Card.CardType.Action:
                return actionCardPrefab;
            case Card.CardType.Support:
                return supportCardPrefab;
            default:
                return attackCardPrefab;
        }
    }
}