using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions.Must;

public class DestroyableTerrain : MonoBehaviour
{
    [SerializeField] private SpriteRenderer m_SpriteRenderer;
    [SerializeField] private TerrainColliderGenerator m_ColliderGenerator;
    [SerializeField] private Grid m_Grid;

    private Terrain m_Terrain;
    private TerrainColliderGenerator m_nonChunkColliderGenerator;

    private void Start()
    {
        m_Terrain = Terrain.CreateFromSprite(m_SpriteRenderer.sprite);
        m_SpriteRenderer.sprite = m_Terrain.Sprite;

        float pixelSize = 1 / m_Terrain.Sprite.pixelsPerUnit;
        m_Grid.cellSize = new Vector2(pixelSize, pixelSize);

        Vector2 size = m_Terrain.Sprite.bounds.size;
        Vector2 bottomLeftLocal = -size * m_Terrain.Pivot;
        Vector2 bottomLeftWorld = m_SpriteRenderer.transform.TransformPoint(bottomLeftLocal);

        m_nonChunkColliderGenerator = Instantiate(
            m_ColliderGenerator,
            bottomLeftWorld,
            Quaternion.identity,
            m_Grid.transform
        );

        m_nonChunkColliderGenerator.PrepareCollider(m_Terrain.GetPixelsState());
    }

    public void DestroyTerrainAtPoint(Vector2 worldPosition, float radius)
    {
        float pixelSize = 1 / m_Terrain.Sprite.pixelsPerUnit;
        int radiusInPixel = Mathf.RoundToInt(radius / pixelSize);

        List<Vector2Int> affectedPixelAsOffset = GetCircleOffsets(radiusInPixel);

        Vector2Int explosionCenterInPixelSpace = m_Terrain.WorldToTexturePosition(worldPosition, m_SpriteRenderer.transform);

        ModifyTextureAtPoint(explosionCenterInPixelSpace, Color.clear, affectedPixelAsOffset);
    }

    private List<Vector2Int> GetCircleOffsets(int radiusInPixel)
    {
        List<Vector2Int> affectedPixelAsOffset = new List<Vector2Int>();
        for (int x = -radiusInPixel; x <= radiusInPixel; x++)
        {
            for (int y = -radiusInPixel; y <= radiusInPixel; y++)
            {
                if ((x * x) + (y * y) > (radiusInPixel * radiusInPixel))
                    continue;

                affectedPixelAsOffset.Add(new Vector2Int(x, y));
            }
        }

        return affectedPixelAsOffset;
    }

    private void ModifyTextureAtPoint(Vector2Int explosionCenterInPixelSpace, Color color, List<Vector2Int> affectedPixelsAsOffset)
    {
        foreach (Vector2Int affectedPixel in affectedPixelsAsOffset)
        {
            Vector2Int position = explosionCenterInPixelSpace + affectedPixel;
            m_Terrain.SetPixel(position, color);
        }

        m_Terrain.ApplyChanges();
    }
}
