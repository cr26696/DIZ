using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;

// 协调背包、装备和 UI
public class InventoryUIController : MonoBehaviour
{
	[SerializeField] private LootPanelView LootPanelView;
	[SerializeField] private InventoryGridView GridView;
	[SerializeField] private RectTransform ItemsRoot;
	[SerializeField] private InventoryItemView ItemViewPrefab;
	[SerializeField] private ItemPreviewCardView ItemPreview;
	[SerializeField] private SpriteDatabaseAsset ItemSpriteDB;
	[SerializeField] private Transform EquipmentSlotsRoot;

	private InventorySystem _inventorySystem;
	private EquipmentSystem _equipmentSystem;
	private InventoryRuntime _inventory;
	private EquipmentRuntime _equipment;
	private readonly Dictionary<ItemInstance, InventoryItemView> itemViews = new();
	private readonly Dictionary<EquipmentSlotType, EquipmentSlot> _equipmentSlots = new();

	private void Awake()
	{
		_inventorySystem = new InventorySystem();
		_equipmentSystem = new EquipmentSystem();

		if (GridView == null)
			Debug.LogError("InventoryUIController: GridView is not assigned.");
		if (ItemsRoot == null)
			Debug.LogError("InventoryUIController: ItemsRoot is not assigned.");
		if (ItemViewPrefab == null)
			Debug.LogError("InventoryUIController: ItemViewPrefab is not assigned.");
		if (ItemPreview == null)
			Debug.LogError("InventoryUIController: ItemPreview is not assigned.");


	}

	private void Start()
	{
		_inventory = new InventoryRuntime(6, 5);
		InitializeEquipmentSlots();
		// 没有配置时，创建一组临时测试物品
		InsertTestItemIntoInventory("medkit", "1x1物品", 1, 1, 0, 0);
		InsertTestItemIntoInventory("katana", "1x2物品", 1, 2, 1, 0, EquipmentSlotType.Melee);
		InsertTestItemIntoInventory("helmet", "2x2物品", 2, 2, 3, 1, EquipmentSlotType.Head);
		InsertTestItemIntoInventory("armor_UN", "3x3物品", 3, 3, 0, 2, EquipmentSlotType.Body);
		InsertTestItemIntoInventory("pistol", "2x1物品", 2, 1, 2, 0, EquipmentSlotType.Holster);
		Debug.Log($"[InventoryUITestHelper] 创建了 {_inventory.Placements.Count} 个物品");

		if (GridView != null)
			GridView.BuildGrid(_inventory.GridCols, _inventory.GridRows);

		RefreshAll();
		RefreshEquipmentViews();
	}

	public void RefreshAll()
	{
		ClearItemViews();

		if (_inventory == null)
			return;

		foreach (var placement in _inventory.Placements)
		{
			CreateItemView(placement);
		}
	}

	private void CreateItemView(InventoryItemPlacement placement)
	{
		if (placement == null || placement.Item == null)
			return;

		var go = Instantiate(ItemViewPrefab, ItemsRoot);
		var view = go.GetComponent<InventoryItemView>();

		if (view == null)
		{
			Debug.LogError($"[InventoryUIController] Prefab '{ItemViewPrefab.name}' 缺少 InventoryItemView 组件！");
			Destroy(go);
			return;
		}

		view.Bind(placement.Item, ItemSpriteDB);

		Vector2 position = GridView.GetCellLocalPosition(placement.SlotX, placement.SlotY);
		Vector2 size = GridView.GetItemSize(placement.Item.Width, placement.Item.Height);
		view.SetLayout(position, size);
		view.SetClickCallback(() => HandleItemClicked(placement.Item));
		view.OnEndDragEvent += (itemView, eventData) => HandleItemEndDrag(itemView, eventData);
		itemViews[placement.Item] = view;
	}

	public void HandleItemClicked(ItemInstance item)
	{
		if (item == null)
			return;

		Debug.Log($"[InventoryUIController] 点击了物品: {item.Definition.Name} (ID: {item.InstanceID})");
		ItemPreview.Show(item);
	}

	private void HandleItemEndDrag(InventoryItemView itemView, PointerEventData eventData)
	{
		if (itemView == null || itemView.BoundItem == null)
			return;

		if (TryHandleEquipDrop(itemView, eventData))
		{
			RefreshAll();
			RefreshEquipmentViews();
			return;
		}

		Vector2 currentUIPos = itemView.RectTransform.anchoredPosition;
		Vector2 itemCenterOffset = new Vector2(
			GridView.CellSize.x / 2f,
			-GridView.CellSize.y / 2f
		);
		Vector2 centerUIPos = currentUIPos + itemCenterOffset;

		if (!GridView.TryLocalPointToGridPosition(centerUIPos, out int gridX, out int gridY))
		{
			// Debug.Log($"[InventoryUIController] 拖拽结束未命中背包格子: item={itemView.BoundItem.Definition?.Name}");
			RefreshAll();
			RefreshEquipmentViews();
			return;
		}

		bool moved = _inventorySystem.MoveItem(_inventory, itemView.BoundItem, gridX, gridY);
		RefreshAll();
		RefreshEquipmentViews();

		if (!moved)
			Debug.Log("[InventoryUIController] 移动失败，物品已退回原位置");
		else
			Debug.Log($"[InventoryUIController] 移动成功至 ({gridX}, {gridY})");
	}

	private void ClearItemViews()
	{
		if (ItemsRoot == null)
			return;

		foreach (Transform child in ItemsRoot)
		{
			Destroy(child.gameObject);
		}

		itemViews.Clear();
	}

	public bool TryPlaceNewItem(ItemInstance item, int x, int y)
	{
		if (_inventory == null)
			return false;

		bool result = _inventorySystem.PlaceItem(_inventory, item, x, y);
		if (result)
		{
			RefreshAll();
		}

		return result;
	}

	public bool TryMoveItem(ItemInstance item, int x, int y)
	{
		if (_inventory == null)
			return false;

		bool result = _inventorySystem.MoveItem(_inventory, item, x, y);
		if (result)
		{
			RefreshAll();
		}

		return result;
	}

	public bool TryRemoveItem(ItemInstance item)
	{
		if (_inventory == null)
			return false;

		bool result = _inventorySystem.RemoveItem(_inventory, item);
		if (result)
		{
			RefreshAll();
		}

		return result;
	}

	public bool TryEquipFromInventory(ItemInstance item, EquipmentSlotType slotType)
	{
		if (_inventory == null || _equipment == null || item == null)
		{
			Debug.LogWarning("[InventoryUIController] TryEquipFromInventory 失败: inventory 或 equipment 或 item 为空");
			return false;
		}

		var placement = _inventorySystem.GetPlacement(_inventory, item);
		if (placement == null)
		{
			Debug.LogWarning($"[InventoryUIController] TryEquipFromInventory 失败: 物品不在背包中 item={item.Definition?.Name}");
			return false;
		}

		if (!_equipmentSystem.TryEquip(_equipment, item, slotType, out var replacedItem))
		{
			Debug.LogWarning($"[InventoryUIController] TryEquipFromInventory 失败: 无法装备 item={item.Definition?.Name}, slot={slotType}。请检查 ItemDefinition.EquipData 是否包含该槽位。");
			return false;
		}

		if (!_inventorySystem.RemoveItem(_inventory, item))
		{
			_equipmentSystem.Unequip(_equipment, slotType, out _);
			return false;
		}

		if (replacedItem != null && !TryPlaceItemBackToInventory(replacedItem, placement.SlotX, placement.SlotY))
		{
			_equipmentSystem.Unequip(_equipment, slotType, out var equippedItem);
			if (equippedItem != null)
			{
				_inventorySystem.PlaceItem(_inventory, equippedItem, placement.SlotX, placement.SlotY);
			}

			_equipmentSystem.TryEquip(_equipment, replacedItem, slotType, out _);
			RefreshAll();
			RefreshEquipmentViews();
			return false;
		}

		RefreshAll();
		RefreshEquipmentViews();
		Debug.Log($"[InventoryUIController] 装备成功: item={item.Definition?.Name}, slot={slotType}");
		return true;
	}

	private bool TryHandleEquipDrop(InventoryItemView itemView, PointerEventData eventData)
	{
		if (eventData == null)
			return false;

		var slot = FindEquipmentSlotFromPointer(eventData);
		if (slot == null)
			return false;

		Debug.Log($"[InventoryUIController] 拖拽命中装备槽: slot={slot.SlotType}, item={itemView.BoundItem.Definition?.Name}");
		return TryEquipFromInventory(itemView.BoundItem, slot.SlotType);
	}

	private EquipmentSlot FindEquipmentSlotFromPointer(PointerEventData eventData)
	{
		if (eventData.pointerCurrentRaycast.gameObject != null)
		{
			var directSlot = eventData.pointerCurrentRaycast.gameObject.GetComponentInParent<EquipmentSlot>();
			if (directSlot != null)
				return directSlot;
		}

		for (int i = 0; i < eventData.hovered.Count; i++)
		{
			var hovered = eventData.hovered[i];
			if (hovered == null)
				continue;

			var slot = hovered.GetComponentInParent<EquipmentSlot>();
			if (slot != null)
				return slot;
		}

		return null;
	}

	private bool TryPlaceItemBackToInventory(ItemInstance item, int preferredX, int preferredY)
	{
		if (item == null)
			return true;

		if (_inventorySystem.CanPlaceItem(_inventory, item, preferredX, preferredY))
		{
			return _inventorySystem.PlaceItem(_inventory, item, preferredX, preferredY);
		}

		for (int y = 0; y < _inventory.GridRows; y++)
		{
			for (int x = 0; x < _inventory.GridCols; x++)
			{
				if (_inventorySystem.CanPlaceItem(_inventory, item, x, y))
				{
					return _inventorySystem.PlaceItem(_inventory, item, x, y);
				}
			}
		}

		return false;
	}

	private void InitializeEquipmentSlots()
	{
		_equipmentSlots.Clear();

		EquipmentSlot[] uiSlots;
		if (EquipmentSlotsRoot != null)
		{
			uiSlots = EquipmentSlotsRoot.GetComponentsInChildren<EquipmentSlot>(true);
			Debug.Log($"[InventoryUIController][EquipSlot] 使用 EquipmentSlotsRoot 扫描: {EquipmentSlotsRoot.name}", this);
		}
		else
		{
			uiSlots = GetComponentsInChildren<EquipmentSlot>(true);
			if (uiSlots.Length == 0)
			{
				var fallbackRoot = transform.root;
				uiSlots = fallbackRoot.GetComponentsInChildren<EquipmentSlot>(true);
				Debug.LogWarning($"[InventoryUIController][EquipSlot] 当前控制器子节点未找到槽位，已回退到根节点扫描: {fallbackRoot.name}", this);
			}
		}

		var slotTypes = new List<EquipmentSlotType>();

		Debug.Log($"[InventoryUIController][EquipSlot] 扫描到 EquipmentSlot 数量: {uiSlots.Length}", this);
		if (uiSlots.Length == 0)
		{
			Debug.LogWarning("[InventoryUIController][EquipSlot] 没有在当前控制器子节点下找到任何 EquipmentSlot。", this);
		}

		foreach (var uiSlot in uiSlots)
		{
			if (uiSlot == null)
			{
				Debug.LogWarning("[InventoryUIController][EquipSlot] 发现空引用 slotView，已跳过。", this);
				continue;
			}

			Debug.Log($"[InventoryUIController][EquipSlot] 命中槽位: name={uiSlot.name}, type={uiSlot.SlotType}, activeInHierarchy={uiSlot.gameObject.activeInHierarchy}", uiSlot);

			uiSlot.Bind(this);

			if (_equipmentSlots.ContainsKey(uiSlot.SlotType))
			{
				Debug.LogWarning($"[InventoryUIController][EquipSlot] 重复槽位类型，后续对象被忽略: type={uiSlot.SlotType}, name={uiSlot.name}", uiSlot);
				continue;
			}

			_equipmentSlots.Add(uiSlot.SlotType, uiSlot);
			slotTypes.Add(uiSlot.SlotType);
		}

		_equipment = new EquipmentRuntime(slotTypes);

		foreach (var uiSlot in _equipmentSlots.Values)
		{
			uiSlot.SetEquipmentRuntime(_equipment);
			uiSlot.SetSpriteDatabase(ItemSpriteDB);
		}

		Debug.Log($"[InventoryUIController][EquipSlot] 初始化完成，有效槽位数: {_equipmentSlots.Count}, 类型列表: {string.Join(", ", slotTypes)}", this);
	}

	private void RefreshEquipmentViews()
	{
		foreach (var slotView in _equipmentSlots.Values)
		{
			slotView.Refresh();
		}
	}

	private static ItemDefinition CreateTestItemDefinition(string id, string name, int SizeCols, int SizeRows, params EquipmentSlotType[] allowedSlots)
	{
		var def = ScriptableObject.CreateInstance<ItemDefinition>();
		def.Id = id;
		def.Name = name;
		def.Width = SizeCols;
		def.Height = SizeRows;
		def.IconId = id;

		if (allowedSlots != null && allowedSlots.Length > 0)
		{
			var field = typeof(ItemDefinition).GetField("<EquipData>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance);
			field?.SetValue(def, new ItemDefinition.EquippableData(allowedSlots));
		}

		return def;
	}

	private void InsertTestItemIntoInventory(string id, string name, int SizeCols, int SizeRows, int x, int y, params EquipmentSlotType[] allowedSlots)
	{
		var def = CreateTestItemDefinition(id, name, SizeCols, SizeRows, allowedSlots);
		var item = new ItemInstance(def);
		_inventorySystem.PlaceItem(_inventory, item, x, y);
	}
}