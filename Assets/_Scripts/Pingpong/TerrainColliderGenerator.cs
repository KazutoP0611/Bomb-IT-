using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TerrainColliderGenerator : MonoBehaviour
{
    [SerializeField] private Tilemap m_Tilemap;

    private Tile m_Tile;

    private void Awake()
    {
        m_Tile = ScriptableObject.CreateInstance<Tile>();
        m_Tile.colliderType = Tile.ColliderType.Grid;
    }

    public void PrepareCollider(bool[][] pixelState)
    {
        for (int y = 0; y < pixelState.Length; y++)
        {
            for (int x = 0; x < pixelState[y].Length; x++)
            {
                m_Tilemap.SetTile(new Vector3Int(x, y, 0), pixelState[y][x] ? m_Tile : null);
            }
        }
    }

    public void DestroyCollider(Vector2 originWorldSpace, List<Vector2Int> affectedTileAsOffset)
    {
        Vector3Int originCell = m_Tilemap.WorldToCell(originWorldSpace);
        foreach (Vector2Int cell in  affectedTileAsOffset)
        {
            Vector3Int tilePosition = originCell + (Vector3Int)cell;
            if (m_Tilemap.HasTile(tilePosition))
            {
                m_Tilemap.SetTile(tilePosition, null);
            }
        }
    }
}
