using System;
using System.Collections.Generic;
using UnityEngine;

//生成格子
//提供坐标转换接口
public class InventoryGridView : MonoBehaviour
{
	[SerializeField] RectTransform GridRoot;
	[SerializeField] GameObject CellPrefab;
    [SerializeField] Vector2 cellSize = new Vector2(64, 64);
    [SerializeField] float spacing = 4f;
	
	// 公开CellSize供外部访问
	public Vector2 CellSize => cellSize;

	private int gridCols;
	private int gridRows;

	//构建网格背景
	public void BuildGrid(int Cols, int Rows)
	{
		if (Cols <= 0 || Rows <= 0) return;
		
		ClearGrid();
		
		gridCols = Cols;
		gridRows = Rows;
		
		for (int y = 0; y < Rows; y++)
		{
			for (int x = 0; x < Cols; x++)
			{
				var cell = Instantiate(CellPrefab, GridRoot);
				var rect = cell.GetComponent<RectTransform>();
				rect.anchoredPosition = GetCellLocalCenterPosition(x, y);
				rect.sizeDelta = cellSize;
			}
		}
		
		ResizeRoot(Cols, Rows);
	}
	
	/// <summary>
	/// 获取左上角格子的UI本地坐标
	/// </summary>
	/// <param name="x"></param>
	/// <param name="y"></param>
	/// <returns>
	/// 返回x,y格子左上角相对于GridRoot中心的坐标，适用于将ItemView的锚点固定在左上角(0,1)时使用。
	/// </returns>
	public Vector2 GetCellLocalPosition(int x, int y)
	{
		//计算GridRoot的左上角偏移(因为锚点在中心)
		float totalWidth = gridCols * cellSize.x + (gridCols - 1) * spacing;
		float totalHeight = gridRows * cellSize.y + (gridRows - 1) * spacing;
		
		//左上角起始位置(相对于GridRoot中心)
		float startX = -totalWidth / 2f;
		float startY = totalHeight / 2f;
		
		//计算当前格子位置
		float posX = startX + x * (cellSize.x + spacing);
		float posY = startY - y * (cellSize.y + spacing); // Y轴向下
		
		return new Vector2(posX, posY);
	}
	/// <summary>
	/// 获取左上角格子的UI本地坐标
	/// </summary>
	/// <param name="x"></param>
	/// <param name="y"></param>
	/// <returns>
	/// 返回x,y格子中心相对于GridRoot中心的坐标，适用于将ItemView的锚点固定在左上角(0,1)时使用。
	/// </returns>
	public Vector2 GetCellLocalCenterPosition(int x, int y)
	{
		//计算GridRoot的左上角偏移(因为锚点在中心)
		float totalWidth = gridCols * cellSize.x + (gridCols - 1) * spacing;
		float totalHeight = gridRows * cellSize.y + (gridRows - 1) * spacing;
		
		//左上角起始位置(相对于GridRoot中心)
		float startX = -totalWidth / 2f + cellSize.x / 2f;
		float startY = totalHeight / 2f - cellSize.y / 2f;
		
		//计算当前格子位置
		float posX = startX + x * (cellSize.x + spacing);
		float posY = startY - y * (cellSize.y + spacing); // Y轴向下
		
		return new Vector2(posX, posY);
	}
	
	//计算物品在UI中的实际尺寸(包含间距)
	public Vector2 GetItemSize(int itemWidth, int itemHeight)
	{
		float width = itemWidth * cellSize.x + (itemWidth - 1) * spacing;
		float height = itemHeight * cellSize.y + (itemHeight - 1) * spacing;
		return new Vector2(width, height);
	}
	
	//清空所有格子
	private void ClearGrid()
	{
		foreach (Transform child in GridRoot)
		{
			Destroy(child.gameObject);
		}
	}
	
	//调整GridRoot的尺寸以适配所有格子
	private void ResizeRoot(int Columns, int Rows)
	{
		float totalWidth = Columns * cellSize.x + (Columns - 1) * spacing;
		float totalHeight = Rows * cellSize.y + (Rows - 1) * spacing;
		GridRoot.sizeDelta = new Vector2(totalWidth, totalHeight);
	}

	/// <summary>
	/// 将屏幕坐标转换为背包格子坐标
	/// </summary>
	/// <param name="screenPoint">屏幕坐标（如Input.mousePosition）</param>
	/// <param name="uiCamera">UI相机，Overlay模式下传null</param>
	/// <param name="x">输出的格子X坐标</param>
	/// <param name="y">输出的格子Y坐标</param>
	/// <returns>是否成功转换</returns>
	public bool TryScreenPointToGridPosition(Vector2 screenPoint, Camera uiCamera, out int x, out int y)
	{
		x = -1;
		y = -1;

		if (GridRoot == null) return false;

		// 将屏幕坐标转换为GridRoot本地坐标
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(GridRoot, screenPoint, uiCamera, out var localPoint))
			return false;

		return CalculateGridPosition(localPoint, out x, out y);
	}

	/// <summary>
	/// 将本地坐标（相对于GridRoot）转换为背包格子坐标
	/// </summary>
	/// <param name="localPoint">相对于GridRoot的本地坐标</param>
	/// <param name="x">输出的格子X坐标</param>
	/// <param name="y">输出的格子Y坐标</param>
	/// <returns>是否成功转换</returns>
	public bool TryLocalPointToGridPosition(Vector2 localPoint, out int x, out int y)
	{
		return CalculateGridPosition(localPoint, out x, out y);
	}

	/// <summary>
	/// 核心计算：将本地坐标转换为格子坐标
	/// </summary>
	private bool CalculateGridPosition(Vector2 localPoint, out int x, out int y)
	{
		x = -1;
		y = -1;

		float stepX = cellSize.x + spacing;
		float stepY = cellSize.y + spacing;

		float totalWidth = gridCols * cellSize.x + (gridCols - 1) * spacing;
		float totalHeight = gridRows * cellSize.y + (gridRows - 1) * spacing;
		
		// 左上角起始位置（相对于GridRoot中心）- 不加半个格子偏移，因为输入是物品左上角坐标
		float startX = -totalWidth / 2f;
		float startY = totalHeight / 2f;

		// 计算格子坐标（基于左上角）
		x = Mathf.FloorToInt((localPoint.x - startX) / stepX);
		y = Mathf.FloorToInt((startY - localPoint.y) / stepY);

		// 边界检查
		if (x < 0 || x >= gridCols || y < 0 || y >= gridRows)
			return false;

		return true;
	}
}
