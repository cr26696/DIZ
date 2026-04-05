using UnityEngine;

/// <summary>
/// 攻击敌人交互 - 处理攻击卡对敌人的攻击逻辑
/// </summary>
public class AttackOnEnemyInteraction : ICardInteraction
{
    public bool validateInteract(Card sourceCard, Card targetCard = null)
    {
        // 检查源卡牌是否为行动卡且类型为攻击
        if (!(sourceCard is ActionCard actionCard))
        {
            Debug.LogWarning("[AttackOnEnemyInteraction] 源卡牌不是行动卡");
            return false;
        }
        
        if (actionCard.Data.ActionType != ActionType.Attack)
        {
            Debug.LogWarning("[AttackOnEnemyInteraction] 源卡牌不是攻击卡");
            return false;
        }

        // 检查目标卡牌是否为敌人
        if (targetCard == null || !(targetCard is EnemyCard))
        {
            Debug.LogWarning("[AttackOnEnemyInteraction] 目标卡牌不是敌人卡");
            return false;
        }
        // 检查玩家AP是否足够
        if (GameManager.Instance == null )
        {
            Debug.LogError("[AttackOnEnemyInteraction] GameManager 或 PlayerCard 未找到");
            return false;
        }else if (GameManager.Instance.PlayerCard == null)
        {
            Debug.LogError("[AttackOnEnemyInteraction] PlayerCard 未找到");
            return false;
        }
        
        if (GameManager.Instance.PlayerCard.Data.CurrentAp < actionCard.Data.ApCost)
        {
            Debug.LogWarning($"[AttackOnEnemyInteraction] AP不足！需要 {actionCard.Data.ApCost}，当前 {GameManager.Instance.PlayerCard.Data.CurrentAp}");
            return false;
        }

        return true;
    }

    public bool ExecuteInteraction(Card sourceCard, Card targetCard = null)
    {
        // 前置校验：确保交互合法
        if (!validateInteract(sourceCard, targetCard))
        {
            Debug.LogError("[AttackOnEnemyInteraction] 尝试执行无效的攻击交互！");
            return false;
        }

        var actionCard = sourceCard as ActionCard;
        var enemyCard = targetCard as EnemyCard;

        // 消耗 AP
        GameManager.Instance.UpdatePlayerAP(-actionCard.Data.ApCost);
        
        // 对目标敌人卡牌造成伤害（直接修改enemy卡的数据）
        if (enemyCard != null && enemyCard.Data != null)
        {
            int damage = actionCard.Data.DamageValue;
            enemyCard.Data.CurrentHp -= damage;
            
            Debug.Log($"[AttackOnEnemyInteraction] 攻击成功: {actionCard.Data.CardName} -> {enemyCard.Data.CardName}, 伤害: {damage}, 剩余HP: {enemyCard.Data.CurrentHp}/{enemyCard.Data.MaxHp}");
            
            // 刷新敌人卡牌UI显示
            CardView enemyCardView = enemyCard.GetComponent<CardView>();
            if (enemyCardView != null)
            {
                enemyCardView.Refresh(enemyCard.Data);
            }
            else
            {
                Debug.LogWarning("[AttackOnEnemyInteraction] 未找到CardView组件，无法刷新UI");
            }
            
            // 添加战斗日志
            if (BattleLogPanel.Instance != null)
            {
                BattleLogPanel.Instance.AddLogEntry($"Player used {actionCard.Data.CardName}, dealt {damage} damage to {enemyCard.Data.CardName}!");
            }
            
            // 检查敌人是否被击败
            if (enemyCard.Data.CurrentHp <= 0)
            {
                Debug.Log($"敌人 {enemyCard.Data.CardName} 被击败！");
                
                if (BattleLogPanel.Instance != null)
                {
                    BattleLogPanel.Instance.AddLogEntry($"{enemyCard.Data.CardName} has been defeated!");
                }
                
                // TODO: 触发战斗胜利逻辑或移除该敌人卡
            }
        }
        else
        {
            Debug.LogError("[AttackOnEnemyInteraction] enemyCard 或 Data 为 null！");
            return false;
        }
        
        // 刷新 UI 显示
        // if (battleInfo.Instance != null)
        // {
        //     battleInfo.Instance.UpdateAllText();
        // }
        
        return true;
    }
}
