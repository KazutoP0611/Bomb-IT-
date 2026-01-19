using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Generates a TilemapCollider shape to represent our map
/// </summary>
public class TilemapColliderGenerator : MonoBehaviour
{
    /// <summary>
    /// Tilemap that will be used by this chunk to define tiles that are converted into a collider
    /// </summary>
    [SerializeField]
    private Tilemap m_tilemap;
    /// <summary>
    /// Square tile that will represent each pixel
    /// </summary>
    private Tile m_tile;
    public Vector3Int ChunkSize { get; set; }
    /// <summary>
    /// Bounds allows us to easily check if a position is inside the bounds of this chunk
    /// </summary>
    private BoundsInt m_cellBounds;
    
    private void Awake()
    {
        m_tile = ScriptableObject.CreateInstance<Tile>();
        m_tile.colliderType = Tile.ColliderType.Grid;

    }
    private void Start()
    {
        Vector3Int bottomLeftCell = m_tilemap.WorldToCell(m_tilemap.transform.position);
        m_cellBounds = new BoundsInt(bottomLeftCell.x, bottomLeftCell.y, 0, ChunkSize.x, ChunkSize.y, 1);
    }
    
    /// <summary>
    /// To generate a collider we populate the same spots where there are pixels with tiles
    /// </summary>
    /// <param name="pixelStates"></param>
    public void PrepareCollider(bool[][] pixelStates)
    {
        for (int y = 0; y < pixelStates.Length; y++)
        {
            for (int x = 0; x < pixelStates[y].Length; x++)
            {
                m_tilemap.SetTile(new Vector3Int(x, y, 0), pixelStates[y][x] ? m_tile : null);
            }
        }
    }

    /// <summary>
    /// To update the collider we need to remove tiles
    /// </summary>
    /// <param name="basePosition"></param>
    /// <param name="affectedPixels"></param>
    internal void DestroyTerrain(Vector2 basePosition, List<Vector2Int> affectedPixels)
    {
        Vector3Int cellPosition = m_tilemap.WorldToCell(basePosition);

        foreach (var item in affectedPixels)
        {
            Vector3Int tilePosition = new(cellPosition.x + item.x, cellPosition.y + item.y, 0);
            if (m_tilemap.HasTile(tilePosition))
            {
                m_tilemap.SetTile(tilePosition, null);
            }
        }
    }

    public bool CheckIfChunksTilemapHas(Vector2 position)
    {
        return m_tilemap.HasTile(m_tilemap.WorldToCell(position));
    }
    

    public Vector3Int GetTilePositionFor(Vector2 position)
    {
        return m_tilemap.WorldToCell(position);
    }

    public Vector3 GetTileWorldPosition(Vector3Int tilePosition)
    {
        return m_tilemap.CellToWorld(tilePosition);
    }

    public Vector3 GetTileWorldCenter(Vector3Int cellPosition)
    {
        return m_tilemap.GetCellCenterWorld(cellPosition);
    }

    public bool IsCellTerrain(Vector2Int cellPosition)
    {
        return m_tilemap.HasTile((Vector3Int)cellPosition);
    }

    public bool CheckIfChunkContainsCell(Vector2Int cellPosition)
    {
        return m_cellBounds.Contains((Vector3Int)cellPosition);
    }

    public void DrawGizmos()
    {
        Gizmos.DrawWireCube(m_tilemap.cellBounds.center, m_tilemap.cellBounds.size);
    }
}
