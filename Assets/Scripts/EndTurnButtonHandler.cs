using UnityEngine;

/// <summary>
/// 回合结束按钮管理器
/// 直接挂载到 Button 对象上，通过 Inspector 的 OnClick 事件调用
/// </summary>
public class EndTurnButtonHandler : MonoBehaviour
{
    /// <summary>
    /// 按钮点击时调用的方法
    /// 在 Unity Inspector 中将此方法绑定到 Button.OnClick
    /// </summary>
    public void OnEndTurnClicked()
    {
        // 获取 GameManager 实例并调用结束回合
        if (GameManager.Instance != null)
        {
            GameManager.Instance.EndTurn();
        }
        else
        {
            Debug.LogError("GameManager 未找到，无法结束回合！");
        }
    }
}