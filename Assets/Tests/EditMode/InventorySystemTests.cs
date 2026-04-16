using NUnit.Framework;
using UnityEngine;

public class InventorySystemTests
{
    private InventorySystem inventorySystem;
    private InventoryRuntime inventory;

    private ItemDefinition item1x1Def;
    private ItemDefinition item1x2Def;
    private ItemDefinition item2x2Def;

    private ItemInstance item1x1;
    private ItemInstance item1x2;
    private ItemInstance item2x2;

    [SetUp]
    public void SetUp()
    {
        // 1. 创建系统
        inventorySystem = new InventorySystem();

        // 2. 创建一个 6x5 背包
        inventory = new InventoryRuntime(6, 5);

        // 3. 创建测试用 ItemDefinition
        item1x1Def = ScriptableObject.CreateInstance<ItemDefinition>();
        item1x1Def.Id = "item_1x1";
        item1x1Def.Name = "Test 1x1";
        item1x1Def.Width = 1;
        item1x1Def.Height = 1;

        item1x2Def = ScriptableObject.CreateInstance<ItemDefinition>();
        item1x2Def.Id = "item_1x2";
        item1x2Def.Name = "Test 1x2";
        item1x2Def.Width = 1;
        item1x2Def.Height = 2;

        item2x2Def = ScriptableObject.CreateInstance<ItemDefinition>();
        item2x2Def.Id = "item_2x2";
        item2x2Def.Name = "Test 2x2";
        item2x2Def.Width = 2;
        item2x2Def.Height = 2;

        // 4. 创建实例
        item1x1 = new ItemInstance(item1x1Def);
        item1x2 = new ItemInstance(item1x2Def);
        item2x2 = new ItemInstance(item2x2Def);
    }

    [TearDown]
    public void TearDown()
    {
        // 测试中创建的 ScriptableObject 建议销毁
        Object.DestroyImmediate(item1x1Def);
        Object.DestroyImmediate(item1x2Def);
        Object.DestroyImmediate(item2x2Def);
    }

    [Test]
    public void Place_ThreeDifferentSizedItems_In6x5Inventory_ShouldSucceed()
    {
        // Arrange
        // 背包 6x5
        // 放置方案：
        // item1x1 -> (0, 0)
        // item1x2 -> (1, 0)
        // item2x2 -> (3, 1)

        // Act
        bool result1 = inventorySystem.PlaceItem(inventory, item1x1, 0, 0);
        bool result2 = inventorySystem.PlaceItem(inventory, item1x2, 1, 0);
        bool result3 = inventorySystem.PlaceItem(inventory, item2x2, 3, 1);

        // Assert
        Assert.IsTrue(result1, "1x1 物品应该能成功放入");
        Assert.IsTrue(result2, "1x2 物品应该能成功放入");
        Assert.IsTrue(result3, "2x2 物品应该能成功放入");

        Assert.AreEqual(3, inventory.Placements.Count, "背包中应该有 3 个 placement");

        var placement1 = inventorySystem.GetPlacement(inventory, item1x1);
        var placement2 = inventorySystem.GetPlacement(inventory, item1x2);
        var placement3 = inventorySystem.GetPlacement(inventory, item2x2);

        Assert.IsNotNull(placement1);
        Assert.IsNotNull(placement2);
        Assert.IsNotNull(placement3);

        Assert.AreEqual(0, placement1.SlotX);
        Assert.AreEqual(0, placement1.SlotY);

        Assert.AreEqual(1, placement2.SlotX);
        Assert.AreEqual(0, placement2.SlotY);

        Assert.AreEqual(3, placement3.SlotX);
        Assert.AreEqual(1, placement3.SlotY);

        // 验证 GetPlacementAt
        Assert.AreEqual(item1x1.InstanceID, inventorySystem.GetPlacementAt(inventory, 0, 0).Item.InstanceID);
        Assert.AreEqual(item1x2.InstanceID, inventorySystem.GetPlacementAt(inventory, 1, 0).Item.InstanceID);
        Assert.AreEqual(item1x2.InstanceID, inventorySystem.GetPlacementAt(inventory, 1, 1).Item.InstanceID);
        Assert.AreEqual(item2x2.InstanceID, inventorySystem.GetPlacementAt(inventory, 3, 1).Item.InstanceID);
        Assert.AreEqual(item2x2.InstanceID, inventorySystem.GetPlacementAt(inventory, 4, 2).Item.InstanceID);
    }

    [Test]
    public void RemoveItem_ExistingItem_ShouldSucceed()
    {
        // Arrange
        inventorySystem.PlaceItem(inventory, item1x1, 0, 0);
        Assert.AreEqual(1, inventory.Placements.Count);

        // Act
        bool result = inventorySystem.RemoveItem(inventory, item1x1);

        // Assert
        Assert.IsTrue(result, "移除存在的物品应该成功");
        Assert.AreEqual(0, inventory.Placements.Count, "移除后背包应为空");
        Assert.IsNull(inventorySystem.GetPlacement(inventory, item1x1), "移除后不应再找到该物品");
    }

    [Test]
    public void RemoveItem_NonExistingItem_ShouldFail()
    {
        // Arrange
        inventorySystem.PlaceItem(inventory, item1x1, 0, 0);

        // Act
        bool result = inventorySystem.RemoveItem(inventory, item2x2);

        // Assert
        Assert.IsFalse(result, "移除不存在的物品应该失败");
        Assert.AreEqual(1, inventory.Placements.Count, "背包中的物品数量不应改变");
    }

    [Test]
    public void MoveItem_ToEmptyPosition_ShouldSucceed()
    {
        // Arrange
        inventorySystem.PlaceItem(inventory, item1x1, 0, 0);
        var oldPlacement = inventorySystem.GetPlacement(inventory, item1x1);
        Assert.IsNotNull(oldPlacement);
        Assert.AreEqual(0, oldPlacement.SlotX);
        Assert.AreEqual(0, oldPlacement.SlotY);

        // Act
        bool result = inventorySystem.MoveItem(inventory, item1x1, 2, 3);

        // Assert
        Assert.IsTrue(result, "移动到空位置应该成功");
        var newPlacement = inventorySystem.GetPlacement(inventory, item1x1);
        Assert.IsNotNull(newPlacement);
        Assert.AreEqual(2, newPlacement.SlotX);
        Assert.AreEqual(3, newPlacement.SlotY);
        Assert.AreEqual(1, inventory.Placements.Count, "移动后物品数量不应改变");
    }

    [Test]
    public void MoveItem_ToOccupiedPosition_ShouldFail()
    {
        // Arrange
        inventorySystem.PlaceItem(inventory, item1x1, 0, 0);
        inventorySystem.PlaceItem(inventory, item2x2, 2, 2);

        // Act - 尝试将 item1x1 移动到与 item2x2 重叠的位置
        bool result = inventorySystem.MoveItem(inventory, item1x1, 2, 2);

        // Assert
        Assert.IsFalse(result, "移动到被占用的位置应该失败");
        var placement = inventorySystem.GetPlacement(inventory, item1x1);
        Assert.IsNotNull(placement);
        Assert.AreEqual(0, placement.SlotX, "移动失败后物品应保持在原位置");
        Assert.AreEqual(0, placement.SlotY);
    }

    [Test]
    public void MoveItem_OutOfBounds_ShouldFail()
    {
        // Arrange
        inventorySystem.PlaceItem(inventory, item1x1, 0, 0);

        // Act - 尝试移动到超出边界的坐标
        bool result = inventorySystem.MoveItem(inventory, item1x1, 10, 10);

        // Assert
        Assert.IsFalse(result, "移动到越界位置应该失败");
        var placement = inventorySystem.GetPlacement(inventory, item1x1);
        Assert.IsNotNull(placement);
        Assert.AreEqual(0, placement.SlotX, "移动失败后物品应保持在原位置");
        Assert.AreEqual(0, placement.SlotY);
    }

    [Test]
    public void MoveItem_SamePosition_ShouldSucceed()
    {
        // Arrange
        inventorySystem.PlaceItem(inventory, item1x1, 2, 3);

        // Act - 移动到相同位置
        bool result = inventorySystem.MoveItem(inventory, item1x1, 2, 3);

        // Assert
        Assert.IsTrue(result, "移动到相同位置应该成功（无操作）");
        var placement = inventorySystem.GetPlacement(inventory, item1x1);
        Assert.IsNotNull(placement);
        Assert.AreEqual(2, placement.SlotX);
        Assert.AreEqual(3, placement.SlotY);
    }

    [Test]
    public void MoveItem_LargeItem_ShouldHandleCorrectly()
    {
        // Arrange
        inventorySystem.PlaceItem(inventory, item2x2, 0, 0);

        // Act - 移动 2x2 物品
        bool result = inventorySystem.MoveItem(inventory, item2x2, 3, 2);

        // Assert
        Assert.IsTrue(result, "移动大尺寸物品应该成功");
        var placement = inventorySystem.GetPlacement(inventory, item2x2);
        Assert.IsNotNull(placement);
        Assert.AreEqual(3, placement.SlotX);
        Assert.AreEqual(2, placement.SlotY);
        
        // 验证物品占据的所有格子
        Assert.AreEqual(item2x2.InstanceID, inventorySystem.GetPlacementAt(inventory, 3, 2).Item.InstanceID);
        Assert.AreEqual(item2x2.InstanceID, inventorySystem.GetPlacementAt(inventory, 4, 2).Item.InstanceID);
        Assert.AreEqual(item2x2.InstanceID, inventorySystem.GetPlacementAt(inventory, 3, 3).Item.InstanceID);
        Assert.AreEqual(item2x2.InstanceID, inventorySystem.GetPlacementAt(inventory, 4, 3).Item.InstanceID);
    }

    [Test]
    public void PlaceItem_3x3_ItemAtEdge_ShouldFail()
    {
        // Arrange - 创建 3x3 物品
        var item3x3Def = ScriptableObject.CreateInstance<ItemDefinition>();
        item3x3Def.Id = "item_3x3";
        item3x3Def.Name = "Test 3x3";
        item3x3Def.Width = 3;
        item3x3Def.Height = 3;
        var item3x3 = new ItemInstance(item3x3Def);

        // Act - 在 (4, 3) 放置 3x3 物品，起始点在合法范围但右下角超出边界
        bool result = inventorySystem.PlaceItem(inventory, item3x3, 4, 3);

        // Assert
        Assert.IsFalse(result, "放置部分超出边界的物品应该失败");
        Assert.AreEqual(0, inventory.Placements.Count, "放置失败后背包应为空");

        // Cleanup
        Object.DestroyImmediate(item3x3Def);
    }

    [Test]
    public void PlaceItem_3x3_ItemAtValidEdge_ShouldSucceed()
    {
        // Arrange - 创建 3x3 物品
        var item3x3Def = ScriptableObject.CreateInstance<ItemDefinition>();
        item3x3Def.Id = "item_3x3_edge";
        item3x3Def.Name = "Test 3x3 Edge";
        item3x3Def.Width = 3;
        item3x3Def.Height = 3;
        var item3x3 = new ItemInstance(item3x3Def);

        // Act - 在 (3, 2) 放置 3x3 物品，刚好贴紧右下边界
        bool result = inventorySystem.PlaceItem(inventory, item3x3, 3, 2);

        // Assert
        Assert.IsTrue(result, "放置在合法边缘位置应该成功");
        Assert.AreEqual(1, inventory.Placements.Count);
        
        // 验证所有格子都被正确占据
        Assert.IsNotNull(inventorySystem.GetPlacementAt(inventory, 3, 2));
        Assert.IsNotNull(inventorySystem.GetPlacementAt(inventory, 5, 4));
        Assert.IsNull(inventorySystem.GetPlacementAt(inventory, 6, 2), "超出边界的格子不应有物品");
        Assert.IsNull(inventorySystem.GetPlacementAt(inventory, 3, 5), "超出边界的格子不应有物品");

        // Cleanup
        Object.DestroyImmediate(item3x3Def);
    }

    [Test]
    public void ContainsItem_ExistingItem_ShouldReturnTrue()
    {
        // Arrange
        inventorySystem.PlaceItem(inventory, item1x1, 0, 0);

        // Act
        bool result = inventorySystem.ContainsItem(inventory, item1x1);

        // Assert
        Assert.IsTrue(result, "背包中存在的物品应返回 true");
    }

    [Test]
    public void ContainsItem_NonExistingItem_ShouldReturnFalse()
    {
        // Arrange
        inventorySystem.PlaceItem(inventory, item1x1, 0, 0);

        // Act
        bool result = inventorySystem.ContainsItem(inventory, item2x2);

        // Assert
        Assert.IsFalse(result, "背包中不存在的物品应返回 false");
    }

    [Test]
    public void ContainsItem_AfterRemoval_ShouldReturnFalse()
    {
        // Arrange
        inventorySystem.PlaceItem(inventory, item1x1, 0, 0);
        Assert.IsTrue(inventorySystem.ContainsItem(inventory, item1x1));

        // Act
        inventorySystem.RemoveItem(inventory, item1x1);
        bool result = inventorySystem.ContainsItem(inventory, item1x1);

        // Assert
        Assert.IsFalse(result, "移除后的物品应返回 false");
    }

    [Test]
    public void ContainsItem_AfterMove_ShouldStillReturnTrue()
    {
        // Arrange
        inventorySystem.PlaceItem(inventory, item1x1, 0, 0);

        // Act
        inventorySystem.MoveItem(inventory, item1x1, 3, 3);
        bool result = inventorySystem.ContainsItem(inventory, item1x1);

        // Assert
        Assert.IsTrue(result, "移动后的物品仍应在背包中");
    }
}
