using System;
using System.Collections.Generic;
using UnityEngine;

public class TextLevelBuilder : LevelBuilder
{
    // ADAPTER PATTERN IMPLEMENTATION
    
    // This is an incomplete attempt at loading a level from text.
    
    [SerializeField] private List<EntityData> entitiesData;

    private readonly Dictionary<string, EntityData> _entityMap = new();

    private void OnEnable()
    {
        Level = gameManager.GetLevel();
        BuildDictionary();
    }

    private void BuildDictionary()
    {
        foreach (EntityData data in entitiesData)
        {
            _entityMap.Add(data.symbol, data);
        }
    }
    
    public void LoadLevel(string textLevel)
    {
        string[] levelLines = textLevel.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        int height = levelLines.Length;
        int width = 0;

        foreach (var line in levelLines)
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                width = line.Split(' ').Length;
                break;
            }
        }
        
        Level.SetCameraPosition(new Vector2(height / 2f, width / 2f));

        for (int y = 0; y < height; y++)
        {
            string[] nodes = levelLines[y].Split(' ');
            
            for (int x = 0; x < nodes.Length; x++)
            {
                string node = nodes[x];

                if (node == "--") continue; // Empty cell.

                char state = node[^1];
                string entitySymbol = state == 'T' ? node[..^1] : node;

                if (_entityMap.TryGetValue(entitySymbol, out EntityData data))
                {
                    EntityController entity = Instantiate(
                        data is TextData ? textPrefab : entityPrefab,
                        new Vector3(x, -y),
                        Quaternion.identity,
                        Level.entities);

                    if (state != 'T')
                    {
                        entity.StartDirection = Tools.IndexToDirection(state - '0');
                    }
                }
            }
        }
    }
}
