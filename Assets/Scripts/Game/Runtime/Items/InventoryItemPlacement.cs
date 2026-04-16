
using System;
//记录物品在背包内位置信息
[Serializable]
public class InventoryItemPlacement
{
	public ItemInstance Item { get; private set; }
	//第一格位置
	public int SlotX { get; private set; }
	public int SlotY { get; private set; }

	public InventoryItemPlacement(ItemInstance instance, int x, int y)
	{
		Item = instance;
		SlotX = x;
		SlotY = y;
	}
}