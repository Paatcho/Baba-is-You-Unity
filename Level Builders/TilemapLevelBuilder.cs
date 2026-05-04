using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

[ExecuteInEditMode]
public class TilemapLevelBuilder : LevelBuilder
{
    // Build level from tilemap. Made for Unity editor.
    
    [SerializeField] private Tilemap tilemap;
    
    private readonly Dictionary<Vector3Int, EntityController> entities = new();
    
    private void OnEnable()
    {
        if (!tilemap) return;

        Level = gameManager.GetLevel();
        RegisterEntities();
        Tilemap.tilemapTileChanged += OnTilemapChanged;
    }
    

    private void OnDisable()
    {
        if (!tilemap) return;
        
        Tilemap.tilemapTileChanged -= OnTilemapChanged;
    }

    private void RegisterEntities()
    {
        entities.Clear();
        if (!Level.entities) return;

        foreach (Transform child in Level.entities)
        {
            EntityController entity  = child.GetComponent<EntityController>();
            
            if (!entity) continue;

            Vector3Int pos = tilemap.WorldToCell(child.position);
            entities[pos] = entity;
        }
    }

    private void OnTilemapChanged(Tilemap changedTilemap, Tilemap.SyncTile[] syncTiles)
    {
#if UNITY_EDITOR
        if (changedTilemap == tilemap)
        {
            foreach (Tilemap.SyncTile change in syncTiles)
            {
                HandleTileChange(change.position);
            }
        }
#endif
    }

    private void HandleTileChange(Vector3Int position)
    {
#if UNITY_EDITOR
        TileBase tile = tilemap.GetTile(position);

        EntityController entity;

        // Tile is removed.
        if (!tile)
        {
            if (entities.TryGetValue(position, out entity))
            {
                Undo.DestroyObjectImmediate(entity.gameObject);
                entities.Remove(position);
            }
            return;
        }

        // Tile is placed or changed.
        if (tile is not EntityData entityData)
            return;

        if (!entities.TryGetValue(position, out entity))
        {
            entity = (EntityController)PrefabUtility.InstantiatePrefab(
                entityData is TextData ? textPrefab : entityPrefab, Level.entities);

            Undo.RegisterCreatedObjectUndo(entity.gameObject, "Create Cell");

            entity.transform.position = tilemap.GetCellCenterWorld(position);
            entities[position] = entity;
        }

        Undo.RecordObject(entity, "Update Cell");
        entity.InitData(entityData);
        entity.Init(true);
#endif
    }
}