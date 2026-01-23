using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class DestroyableTerrain : MonoBehaviour
{
    [SerializeField] private SpriteRenderer m_SpriteRenderer;

    private Terrain m_Terrain;

    private void Start()
    {
        m_Terrain = Terrain.CreateFromSprite(m_SpriteRenderer.sprite);
        m_SpriteRenderer.sprite = m_Terrain.Sprite;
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
