using System.Collections.Generic;
using System;

[Serializable]
public class InventoryRuntime
{
	//背包容器实例化后运行状态
	public int GridCols { get; private set; }//暂时只考虑矩形背包，后续可以考虑不规则背包
	public int GridRows { get; private set; }
	// float MaxWeight; 暂时将重量限制添加在玩家对象上，是否考虑也为背包增加重量限制？
	public IReadOnlyList<InventoryItemPlacement> Placements => _placements;
	private List<InventoryItemPlacement> _placements = new();

	public InventoryRuntime(int columns, int Rows)
	{
		GridCols = columns;
		GridRows = Rows;
	}

	public void AddPlacement(InventoryItemPlacement placement)
	{
		_placements.Add(placement);
	}

	public void RemovePlacement(InventoryItemPlacement placement)
	{
		_placements.Remove(placement);
	}

	public void ClearPlacements()
	{
		_placements.Clear();
	}
}