using UnityEngine;

[CreateAssetMenu(menuName = "Game/Definitions/Item Definition Asset")]
public class ItemDefinitionAsset : ScriptableObject
{
    [SerializeField] private ItemCategory category = ItemCategory.Misc;
    [SerializeField] private string id = "template_id";
    [SerializeField] private string Name = "Template Name";
    [SerializeField] private string description = "Template Description";
    [SerializeField] private int width = 1;
	[SerializeField] private int height = 1;
    [SerializeField] private float weight = 0f;
    [SerializeField] private int maxStack = 1;
    [SerializeField] private string iconId;
	[SerializeField] private Sprite icon; 
    public ItemDefinition ToDefinition()
    {
        return new ItemDefinition(
            id,
            Name,
            description,
            width,
            height,
            weight,
            maxStack,
            string.IsNullOrWhiteSpace(iconId) ? id : iconId
        );
    }
	public Sprite Icon => icon;
    public string Id => id;
}
