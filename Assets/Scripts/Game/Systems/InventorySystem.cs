using System.Collections.Generic;
using UnityEngine;

//工具类 实现背包系统的纯逻辑的放入移动删除部分。传入背包runtime进行操作，本身不持有背包runtime
public class InventorySystem
{
	//判断放入的物品 1.不越界 2.不与其他物品重叠
	public bool CanPlaceItem(InventoryRuntime inventory, ItemInstance item, int x, int y)
	{
		if (inventory == null || item == null) return false;
		
		// 边界检查
		if (x < 0 || y < 0) return false;
		if (x + item.Width > inventory.GridCols) return false;
		if (y + item.Height > inventory.GridRows) return false;
		
		// 碰撞检测
		foreach (var placement in inventory.Placements)
		{
			if (IsOverlapping(x, y, item.Width, item.Height, placement))
			{
				return false;
			}
		}
		
		return true;
	}
	
	//实际的放置操作 内部调用CanPlace？
	public bool PlaceItem(InventoryRuntime inventory, ItemInstance item, int x, int y)
	{
		if (!CanPlaceItem(inventory, item, x, y))
		{
			Debug.Log($"[InventorySystem] 放置失败: 物品 {item.InstanceID} 无法放置在 ({x}, {y})");
			return false;
		}
		
		var placement = new InventoryItemPlacement(item, x, y);
		inventory.AddPlacement(placement);
		Debug.Log($"[InventorySystem] 放置成功: 物品 {item.InstanceID} ({item.Width}x{item.Height}) 已放置在 ({x}, {y})");
		return true;
	}
	
	//移动物品：先验证新位置合法性，再执行移除和放置
	public bool MoveItem(InventoryRuntime inventory, ItemInstance item, int newX, int newY)
	{
		if (inventory == null || item == null) return false;
		
		// 获取原位置信息
		var oldPlacement = GetPlacement(inventory, item);
		if (oldPlacement == null) return false;
		
		int oldX = oldPlacement.SlotX;
		int oldY = oldPlacement.SlotY;
		
		// 如果新旧位置相同，无需移动
		if (oldX == newX && oldY == newY) return true;
		
		// 临时移除物品以检测新位置是否合法（排除自身碰撞）
		inventory.RemovePlacement(oldPlacement);
		
		// 检查新位置是否合法
		if (!CanPlaceItem(inventory, item, newX, newY))
		{
			// 恢复原位置
			inventory.AddPlacement(oldPlacement);
			Debug.Log($"[InventorySystem] 移动失败: 物品 {item.InstanceID} 无法移动到 ({newX}, {newY})");
			return false;
		}
		
		// 创建新位置的放置信息
		var newPlacement = new InventoryItemPlacement(item, newX, newY);
		inventory.AddPlacement(newPlacement);
		
		Debug.Log($"[InventorySystem] 移动成功: 物品 {item.InstanceID} 从 ({oldX}, {oldY}) 移动到 ({newX}, {newY})");
		return true;
	}
	
	//移除物品：从背包中删除指定物品的放置信息
	public bool RemoveItem(InventoryRuntime inventory, ItemInstance item)
	{
		if (inventory == null || item == null) return false;
		
		var placement = GetPlacement(inventory, item);
		if (placement == null)
		{
			Debug.Log($"[InventorySystem] 移除失败: 物品 {item.InstanceID} 不在背包中");
			return false;
		}
		
		inventory.RemovePlacement(placement);
		Debug.Log($"[InventorySystem] 移除成功: 物品 {item.InstanceID} 已从背包中移除");
		return true;
	}
	
	//返回某个物品具体的占位情况
	public InventoryItemPlacement GetPlacement(InventoryRuntime inventory, ItemInstance item)
	{
		if (inventory == null || item == null) return null;
		
		foreach (var placement in inventory.Placements)
		{
			if (placement.Item.InstanceID == item.InstanceID)
			{
				return placement;
			}
		}
		
		return null;
	}
	
	//返回某个位置物品占位情况
	public InventoryItemPlacement GetPlacementAt(InventoryRuntime inventory, int x, int y)
	{
		if (inventory == null) return null;
		
		foreach (var placement in inventory.Placements)
		{
			int itemX = placement.SlotX;
			int itemY = placement.SlotY;
			int itemWidth = placement.Item.Width;
			int itemHeight = placement.Item.Height;
			
			// 检查坐标是否在物品占据的范围内
			if (x >= itemX && x < itemX + itemWidth &&
			    y >= itemY && y < itemY + itemHeight)
			{
				return placement;
			}
		}
		
		return null;
	}
	
	//检查物品是否在背包中
	public bool ContainsItem(InventoryRuntime inventory, ItemInstance item)
	{
		if (inventory == null || item == null) return false;
		
		return GetPlacement(inventory, item) != null;
	}
	float CalculateTotalWeight(){return 0;}
	// public List<Vector2Int> GetOccupiedCells(ItemInstance item, int originX, int originY);
    // public bool IsInsideBounds(InventoryRuntime inventory, ItemInstance item, int x, int y);
    
    private bool IsOverlapping(int newX, int newY, int newWidth, int newHeight, InventoryItemPlacement existing)
    {
    	int existingX = existing.SlotX;
    	int existingY = existing.SlotY;
    	int existingWidth = existing.Item.Width;
    	int existingHeight = existing.Item.Height;
    	
    	// 矩形碰撞检测：两个矩形不重叠的条件
    	if (newX + newWidth <= existingX) return false;
    	if (existingX + existingWidth <= newX) return false;
    	if (newY + newHeight <= existingY) return false;
    	if (existingY + existingHeight <= newY) return false;
    	
    	return true;
    }
}