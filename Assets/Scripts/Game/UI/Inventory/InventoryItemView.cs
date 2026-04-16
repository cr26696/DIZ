using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

// 单个物品视图：处理显示与拖拽事件
public class InventoryItemView : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
	[SerializeField] string id;
	[SerializeField] Image IconImage;
	[SerializeField] Image RarityFrame;
	[SerializeField] TMP_Text StackCountText;

	private ItemInstance _boundItem;
	private RectTransform _rectTransform;
	private CanvasGroup _canvasGroup;
	private Canvas _canvas;
	private Vector2 _originalAnchoredPosition;
	private Vector2 _dragOffset;
	private Action _onClick;

	// 拖拽事件
	public Action<InventoryItemView> OnBeginDragEvent;
	public Action<InventoryItemView, PointerEventData> OnEndDragEvent;
	
	// 公开绑定的物品引用
	public ItemInstance BoundItem => _boundItem;
	
	// 公开RectTransform供Controller访问
	public RectTransform RectTransform => _rectTransform;
	
	private void Awake()
	{
		_rectTransform = GetComponent<RectTransform>();
		_canvas = GetComponentInParent<Canvas>();
		_canvasGroup = GetComponent<CanvasGroup>();
		if (_canvasGroup == null)
			_canvasGroup = gameObject.AddComponent<CanvasGroup>();
	}
	
	//设置点击回调
	public void SetClickCallback(Action onClick)
	{
		_onClick = onClick;
	}
	//点击处理
	public void OnPointerClick(PointerEventData eventData)
    {
        _onClick?.Invoke();
    }
	//绑定物品数据
	public void Bind(ItemInstance item, SpriteDatabaseAsset spriteDatabase)
	{
		if (item == null || item.Definition == null) return;

		_boundItem = item;
		id = item.Definition.Id;
		//显示图标
		if (item.Definition.IconId != null)
		{
			IconImage.sprite = spriteDatabase.GetSprite(item.Definition.IconId);
			IconImage.enabled = true;
		}
		else
		{
			Debug.LogWarning($"[InventoryItemView] 物品 '{item.Definition.Name}' 缺少图标ID，无法显示图标。");
		}

		//显示数量(如果大于1)
		if (StackCountText != null)
		{
			if (item.StackCount > 1)
			{
				StackCountText.text = item.StackCount.ToString();
				StackCountText.enabled = true;
			}
			else
			{
				StackCountText.enabled = false;
			}
		}
	}

	//设置布局和尺寸
	public void SetLayout(Vector2 anchoredPosition, Vector2 size)
	{
		if (_rectTransform == null) return;

		// 将锚点固定在左上角 (0, 1)
		_rectTransform.pivot = new Vector2(0, 1);

		_rectTransform.anchoredPosition = anchoredPosition;
		_rectTransform.sizeDelta = size;
		IconImage.rectTransform.sizeDelta = size;
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		_originalAnchoredPosition = _rectTransform.anchoredPosition;
		
		// 计算鼠标相对于物品锚点的偏移量（在物品本地坐标系中）
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_rectTransform, eventData.position, eventData.pressEventCamera, out var localMousePos))
		{
			_dragOffset = localMousePos;
		}
		
		// 提升到最上层，避免被其他物品遮挡
		transform.SetAsLastSibling();
		
		// 拖拽时穿透射线，以便检测下方目标
		_canvasGroup.blocksRaycasts = false;
		_canvasGroup.alpha = 0.6f;
		
		OnBeginDragEvent?.Invoke(this);
	}

	public void OnDrag(PointerEventData eventData)
	{
		// 将屏幕坐标转换为父容器(ItemsRoot)的本地坐标
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_rectTransform.parent as RectTransform, eventData.position, eventData.pressEventCamera, out var localMousePos))
		{
			// 应用偏移量，保持鼠标与物品的相对位置不变
			_rectTransform.anchoredPosition = localMousePos - _dragOffset;
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		// 恢复射线阻挡和透明度
		_canvasGroup.blocksRaycasts = true;
		_canvasGroup.alpha = 1f;
		
		OnEndDragEvent?.Invoke(this, eventData);
	}
}