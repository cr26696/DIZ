using UnityEngine;

/// <summary>
/// 卡牌交互接口 - 定义卡牌交互的基本协议
/// </summary>
public interface ICardInteraction
{
    /// <summary>
    /// 检查两个卡牌之间是否可以进行交互（包含所有验证，如AP检查）
    /// </summary>
    /// <param name="sourceCard">源卡牌</param>
    /// <param name="targetCard">目标卡牌（可能为空）</param>
    /// <returns>是否可以交互</returns>
    bool ValidateInteract(Card sourceCard, Card targetCard = null);
    
    /// <summary>
    /// 执行卡牌交互（假设已通过CanInteract验证）
    /// </summary>
    /// <param name="sourceCard">源卡牌</param>
    /// <param name="targetCard">目标卡牌（可能为空）</param>
    /// <returns>是否执行成功</returns>
    bool ExecuteInteraction(Card sourceCard, Card targetCard = null);
}