using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.Serialization;

public class BattleLogPanel : MonoBehaviour
{
    [Header("ScrollView References")]
    [Tooltip("ScrollView 的 Content 对象（Viewport 下的子物体）")]
    [FormerlySerializedAs("content")]
    public Transform Content;
    
    [Header("Log Prefab")]
    [Tooltip("日志条目预制体（使用 TextMeshProUGUI）")]
    [FormerlySerializedAs("logEntryPrefab")]
    public GameObject LogEntryPrefab;

    [Header("Settings")]
    [Tooltip("最大保留的日志条数，超过后会复用最旧的记录")]
    [FormerlySerializedAs("maxLogEntries")]
    public int MaxLogEntries = 20;

    // 单例模式
    public static BattleLogPanel Instance { get; private set; }

    // 用于维护日志顺序的列表（对象池）
    private List<GameObject> logEntries = new List<GameObject>();
    
    // 当前已创建的日志条目数量
    private int currentCount = 0;

    // 提取魔法数字为常量
    private const float SCROLLBAR_WIDTH = 30f;
    private const float TEXT_PADDING = 20f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
    }

    void Start()
    {
        // 添加测试日志
        // AddLogEntry("Battle Started!");
        // AddLogEntry("Player used Attack Card, dealt 2 damage to enemy!");
        // AddLogEntry("Enemy took damage, remaining HP: 18/20");
        // AddLogEntry("Player used Support Card, restored 2 HP");
        // AddLogEntry("Current AP: 2/3");
    }

    /// <summary>
    /// 向 ScrollView 的 Content 中添加一条日志（使用对象池复用）
    /// </summary>
    /// <param name="message">日志内容</param>
    public void AddLogEntry(string message)
    {
        // 验证必需的对象是否已设置
        if (Content == null)
        {
            Debug.LogError("Content 未设置！请在 Inspector 中绑定 ScrollView 的 Content 对象（位于 Viewport 下）");
            return;
        }
        
        if (LogEntryPrefab == null)
        {
            Debug.LogError("日志预制体未设置！请在 Inspector 中绑定 logEntryPrefab");
            return;
        }

        GameObject targetEntry;
        
        // 如果已达到最大数量，移除最旧的条目并复用它
        if (currentCount >= MaxLogEntries)
        {
            // 获取最旧的日志条目（列表的第一个）
            GameObject oldestEntry = logEntries[0];
            
            // 从列表中移除
            logEntries.RemoveAt(0);
            
            // 移动到列表末尾（作为最新的）
            logEntries.Add(oldestEntry);
            
            // 设置其父节点为 content（确保在层级中也是最后一个）
            oldestEntry.transform.SetAsLastSibling();
            
            targetEntry = oldestEntry;
            
            Debug.Log($"[对象池] 复用日志条目：{message}");
        }
        else
        {
            // 创建新的日志条目
            targetEntry = Instantiate(LogEntryPrefab, Content);
            currentCount++;
            logEntries.Add(targetEntry);
            
            // // 重置本地位置，确保正确排列
            // RectTransform rectTransform = targetEntry.GetComponent<RectTransform>();
            // if (rectTransform != null)
            // {
            //     rectTransform.localPosition = Vector3.zero;
            //     rectTransform.localRotation = Quaternion.identity;
            //     rectTransform.localScale = Vector3.one;
                
            //     // 设置锚点，让条目宽度填满父容器
            //     rectTransform.anchorMin = new Vector2(0, 1);
            //     rectTransform.anchorMax = new Vector2(1, 1);
            //     rectTransform.pivot = new Vector2(0, 1);
            //     rectTransform.sizeDelta = new Vector2(-SCROLLBAR_WIDTH, 0);
            // }
            // else
            // {
            //     Debug.LogWarning("日志预制体缺少 RectTransform 组件！");
            // }
        }
        
        // 更新日志内容
        UpdateLogEntry(targetEntry, message);
    }

    /// <summary>
    /// 更新日志条目的文本内容
    /// </summary>
    private void UpdateLogEntry(GameObject entry, string message)
    {
        // 在子对象中查找 TextMeshProUGUI 组件并设置文本
        TextMeshProUGUI textComponent = entry.GetComponentInChildren<TextMeshProUGUI>(true);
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
            LayoutRebuilder.ForceRebuildLayoutImmediate(entry.GetComponent<RectTransform>());
        }
        else
        {
            Debug.LogWarning("未在日志预制体中找到 TextMeshProUGUI 组件！");
        }
    }
}