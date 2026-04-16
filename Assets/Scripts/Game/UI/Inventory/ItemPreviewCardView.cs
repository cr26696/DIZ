//固定详情显示的卡牌
using UnityEngine;
using UnityEngine.UI;
using TMPro;

//显示在固定位置,物品完整详情卡片
public class ItemPreviewCardView : MonoBehaviour
{
	[SerializeField] Image LargeIcon;
	[SerializeField] TMP_Text NameText;
	[SerializeField] TMP_Text ValueText;
	[SerializeField] TMP_Text TypeText;
	[SerializeField] TMP_Text DescriptionText;
	[SerializeField] Transform FeatureRoot;
	
	private ItemInstance currentItem;
	private void Awake()
	{
		Hide();
	}
	//刷新显示选中物品详情
	public void Show(ItemInstance item)
	{
		if (item == null || item.Definition == null)
		{
			Clear();
			return;
		}
		
		currentItem = item;
		var def = item.Definition;
		
		//显示大图标
		// if (LargeIcon != null && def.Icon != null)
		// {
		// 	LargeIcon.sprite = def.Icon;
		// 	LargeIcon.enabled = true;
		// }
		
		//显示名称
		if (NameText != null)
		{
			NameText.text = def.Name;
		}
		
		// //显示价值(占位)
		// if (ValueText != null)
		// {
		// 	ValueText.text = $"价值: {def.baseValue}";
		// }
		
		//显示类型(占位)
		if (TypeText != null)
		{
			TypeText.text = $"尺寸: {def.Width}x{def.Height}";
		}
		
		//显示描述
		if (DescriptionText != null)
		{
			DescriptionText.text = def.Description;
		}
		
		gameObject.SetActive(true);
	}
	
	//清空显示
	public void Clear()
	{
		currentItem = null;
		
		if (LargeIcon != null) LargeIcon.enabled = false;
		if (NameText != null) NameText.text = "";
		if (ValueText != null) ValueText.text = "";
		if (TypeText != null) TypeText.text = "";
		if (DescriptionText != null) DescriptionText.text = "";
		
		gameObject.SetActive(false);
	}
	private void Hide()
	{
		gameObject.SetActive(false);
	}
} 
