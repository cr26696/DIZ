using UnityEngine;

/// <summary>
/// 卡牌交互接口 - 定义卡牌交互的基本协议
/// </summary>
public interface ICardInteraction
{
    /// <summary>
    /// 检查两个卡牌之间是否可以进行交互
    /// </summary>
    /// <param name="sourceCard">源卡牌</param>
    /// <param name="targetCard">目标卡牌（可能为空）</param>
    /// <returns>是否可以交互</returns>
    bool CanInteract(Card sourceCard, Card targetCard = null);
    
    /// <summary>
    /// 执行卡牌交互
    /// </summary>
    /// <param name="sourceCard">源卡牌</param>
    /// <param name="targetCard">目标卡牌（可能为空）</param>
    void ExecuteInteraction(Card sourceCard, Card targetCard = null);
}

/// <summary>
/// 卡牌验证接口 - 验证卡牌交互的有效性
/// </summary>
public interface ICardValidator
{
    /// <summary>
    /// 验证卡牌交互是否有效
    /// </summary>
    /// <param name="sourceCard">源卡牌</param>
    /// <param name="targetCard">目标卡牌（可能为空）</param>
    /// <returns>是否验证通过</returns>
    bool Validate(Card sourceCard, Card targetCard = null);
    
    /// <summary>
    /// 获取验证错误信息
    /// </summary>
    /// <param name="card">卡牌（可选，用于获取AP消耗等信息）</param>
    /// <returns>错误信息字符串</returns>
    string GetValidationErrorMessage(Card card = null);
}