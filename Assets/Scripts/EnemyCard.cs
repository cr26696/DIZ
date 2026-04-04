using UnityEngine;

/// <summary>
/// 敌人卡牌 - 继承自Card基类，自动获得拖拽和接受拖拽的能力
/// </summary>
public class EnemyCard : Card
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 可以在这里设置敌人卡牌的特定属性
        Debug.Log($"[EnemyCard] 敌人卡牌初始化: {name}");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    /// <summary>
    /// 检查是否为敌人卡牌的方法（保留向后兼容）
    /// </summary>
    public new bool IsEnemyCard()
    {
        return true;
    }
}