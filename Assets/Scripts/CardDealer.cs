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
    [Tooltip("行动牌预制体")]
    public ActionCard actionCardPrefab;
    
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
        
        // 2. 生成各类型的行动卡各一张
        SpawnActionCardWithType(ActionType.Attack, "攻击行动卡");
        SpawnActionCardWithType(ActionType.Heal, "治疗行动卡");
        SpawnActionCardWithType(ActionType.Move, "移动行动卡");
        SpawnActionCardWithType(ActionType.Equip, "装备行动卡");
        
        Debug.Log($"已为本回合发放 4 张不同类型的行动卡");
    }

    /// <summary>
    /// 生成指定类型的行动卡
    /// </summary>
    private void SpawnActionCardWithType(ActionType actionType, string cardName)
    {
        if (actionCardPrefab == null)
        {
            Debug.LogError("ActionCard Prefab 未设置！");
            return;
        }
        
        // 实例化卡牌
        ActionCard newCard = Instantiate(actionCardPrefab, handAreaParent);
        
        // 重置局部坐标和旋转
        newCard.transform.localPosition = Vector3.zero;
        newCard.transform.localRotation = Quaternion.identity;
        newCard.transform.localScale = Vector3.one;
        
        // 初始化卡牌数据
        if (newCard.Data == null)
        {
            newCard.GetType().GetField("data", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(newCard, new ActionData());
        }
        
        var data = newCard.Data;
        data.CardId = $"action_{actionType.ToString().ToLower()}";
        data.CardName = cardName;
        data.ActionType = actionType;
        data.ApCost = 1;
        
        // 根据类型设置特定属性
        switch (actionType)
        {
            case ActionType.Attack:
                data.DamageValue = 5;
                break;
            case ActionType.Heal:
                data.HealValue = 3;
                break;
            case ActionType.Move:
                data.MoveRange = 3;
                break;
            case ActionType.Equip:
                data.EquipmentId = "equip_sword_001";
                break;
        }
        
        Debug.Log($"[CardDealer] 生成行动卡: {data.CardName}, 类型: {data.ActionType}");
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
}