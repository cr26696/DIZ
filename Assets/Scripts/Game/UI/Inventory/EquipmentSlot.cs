using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 记录自己对应装备的哪个装备槽
public class EquipmentSlot : MonoBehaviour, IDropHandler
{
	[SerializeField] private EquipmentRuntime equipments;
	[SerializeField] private EquipmentSlotType slotType;
	[SerializeField] private Sprite EquipmentIcon;
	[SerializeField] private SpriteDatabaseAsset itemSpriteDB;
	[SerializeField] private Image ItemImage;

	[SerializeField] private InventoryUIController _controller;
	private Image _image;

	public EquipmentSlotType SlotType => slotType;

	private void Awake()
	{
		ResolveImageTarget();
		if (_image != null && EquipmentIcon != null)
		{
			_image.sprite = EquipmentIcon;
		}

		if (_controller == null)
		{
			_controller = GetComponentInParent<InventoryUIController>();
		}
	}

	public void Bind(InventoryUIController controller)
	{
		_controller = controller;
	}

	public void SetEquipmentRuntime(EquipmentRuntime equipmentRuntime)
	{
		equipments = equipmentRuntime;
	}

	public void SetSpriteDatabase(SpriteDatabaseAsset spriteDatabase)
	{
		itemSpriteDB = spriteDatabase;
	}

	public void OnDrop(PointerEventData eventData)
	{
		if (_controller == null)
			_controller = GetComponentInParent<InventoryUIController>() ?? FindAnyObjectByType<InventoryUIController>();

		if (_controller == null)
			return;

		var draggedObject = eventData?.pointerDrag;
		if (draggedObject == null)
			return;

		var itemView = draggedObject.GetComponent<InventoryItemView>();
		if (itemView == null || itemView.BoundItem == null)
			return;

		_controller.TryEquipFromInventory(itemView.BoundItem, slotType);
	}

	public void Refresh()
	{
		if (_image == null)
			ResolveImageTarget();

		if (_image == null)
			return;

		if (equipments != null)
		{
			var equippedItem = equipments.GetItem(slotType);
			if (equippedItem != null && equippedItem.Definition != null && itemSpriteDB != null)
			{
				var itemIcon = itemSpriteDB.GetSprite(equippedItem.Definition.IconId);
				if (itemIcon != null)
				{
					_image.sprite = itemIcon;
					_image.enabled = true;
					return;
				}
			}
		}

		if (EquipmentIcon != null)
		{
			_image.sprite = EquipmentIcon;
			_image.enabled = true;
		}
	}

	private void ResolveImageTarget()
	{
		if (ItemImage != null)
		{
			_image = ItemImage;
			return;
		}

		var itemImageTransform = transform.Find("ItemImage");
		if (itemImageTransform != null)
		{
			_image = itemImageTransform.GetComponent<Image>();
		}

		if (_image == null)
		{
			_image = GetComponent<Image>();
		}
	}
}