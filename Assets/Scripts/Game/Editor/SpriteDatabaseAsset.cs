using System;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Game/Database/Sprite Database")]
public class SpriteDatabaseAsset : ScriptableObject
{    
    [SerializeField] private Sprite fallbackSprite;
    [SerializeField] private List<Entry> entries = new();
    private Dictionary<string, Sprite> _lookup;
    [Serializable]
    public struct Entry
    {
        public string id;
        public Sprite sprite;
    }
    private void OnEnable()
    {
        RebuildLookup();
    }
#if UNITY_EDITOR
    private void OnValidate()
    {
        RebuildLookup();
    }
#endif
    private void RebuildLookup()
    {
        _lookup = new Dictionary<string, Sprite>(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in entries)
        {
            if (string.IsNullOrWhiteSpace(entry.id) || entry.sprite == null)
                continue;
            _lookup[entry.id] = entry.sprite;
        }
    }
    public Sprite GetSprite(string id)
    {
        if (_lookup == null)
            RebuildLookup();

        if (!string.IsNullOrWhiteSpace(id) && _lookup.TryGetValue(id, out var sprite))
            return sprite;

        return fallbackSprite;
    }
}