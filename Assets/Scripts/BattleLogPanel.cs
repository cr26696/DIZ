using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BattleLogPanel : MonoBehaviour
{
    [Header("ScrollView References")]
    public Transform content;  // ScrollView 的 Content 对象（Viewport 下的子物体）
    
    [Header("Log Prefab")]
    public GameObject logEntryPrefab;  // 日志条目预制体（使用 TextMeshProUGUI）

    // 单例模式
    public static BattleLogPanel Instance { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Add 5 test log entries
        AddLogEntry("Battle Started!");
        AddLogEntry("Player used Attack Card, dealt 2 damage to enemy!");
        AddLogEntry("Enemy took damage, remaining HP: 18/20");
        AddLogEntry("Player used Support Card, restored 2 HP");
        AddLogEntry("Current AP: 2/3");
    }

    /// <summary>
    /// 向 ScrollView 的 Content 中添加一条日志
    /// </summary>
    /// <param name="message">日志内容</param>
    // 提取魔法数字为常量
    private const float SCROLLBAR_WIDTH = 30f;
    private const float TEXT_PADDING = 20f;
    
    public void AddLogEntry(string message)
    {
        // 验证必需的对象是否已设置
        if (content == null)
        {
            Debug.LogError("Content 未设置！请在 Inspector 中绑定 ScrollView 的 Content 对象（位于 Viewport 下）");
            return;
        }
        
        if (logEntryPrefab == null)
        {
            Debug.LogError("日志预制体未设置！请在 Inspector 中绑定 logEntryPrefab");
            return;
        }

        // 创建新的日志条目，并设置父节点为 Content
        GameObject newEntry = Instantiate(logEntryPrefab, content);
        
        // 重置本地位置，确保正确排列
        RectTransform rectTransform = newEntry.GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            rectTransform.localPosition = Vector3.zero;
            rectTransform.localRotation = Quaternion.identity;
            rectTransform.localScale = Vector3.one;
            
            // 设置锚点，让条目宽度填满父容器
            rectTransform.anchorMin = new Vector2(0, 1);  // 左上角
            rectTransform.anchorMax = new Vector2(1, 1);  // 右上角
            rectTransform.pivot = new Vector2(0, 1);      // 以左上角为轴
            
            // 设置宽度为父容器宽度减去滚动条宽度
            rectTransform.sizeDelta = new Vector2(-SCROLLBAR_WIDTH, 0);
        }
        else
        {
            Debug.LogWarning("日志预制体缺少 RectTransform 组件！");
        }
        
        // 在子对象中查找 TextMeshProUGUI 组件并设置文本
        TextMeshProUGUI textComponent = newEntry.GetComponentInChildren<TextMeshProUGUI>(true);
        if (textComponent != null)
        {
            textComponent.text = message;
            
            // 设置 TextMeshProUGUI 的 RectTransform
            RectTransform textRect = textComponent.rectTransform;
            if (textRect != null)
            {
                // 设置文本组件也填满父容器
                textRect.anchorMin = Vector2.zero;
                textRect.anchorMax = Vector2.one;
                textRect.sizeDelta = new Vector2(-TEXT_PADDING, 0); // 左右边距
                textRect.localPosition = Vector3.zero;
                textRect.localRotation = Quaternion.identity;
                textRect.localScale = Vector3.one;
            }
            
            // 强制立即重建布局，确保新条目正确显示
            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
        }
        else
        {
            Debug.LogWarning("未在日志预制体中找到 TextMeshProUGUI 组件！");
        }
    }
}