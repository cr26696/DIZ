using UnityEngine;

/// <summary>
/// 记录动作卡使用的通用效果。
/// </summary>
public sealed class LogActionUseEffect : ICardEffect
{
    private readonly string messagePrefix;

    public LogActionUseEffect(string messagePrefix)
    {
        this.messagePrefix = string.IsNullOrWhiteSpace(messagePrefix) ? "Action" : messagePrefix;
    }

    public bool Apply(CardUseContext context)
    {
        if (context == null)
        {
            Debug.LogError("[LogActionUseEffect] 结算上下文无效");
            return false;
        }

        Debug.Log($"[LogActionUseEffect] {messagePrefix}: {context.ActionName}");

        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry($"{messagePrefix}: {context.ActionName}");
        }

        return true;
    }
}