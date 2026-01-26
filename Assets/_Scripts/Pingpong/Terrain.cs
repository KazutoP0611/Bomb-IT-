//code and logic by Sunny Valley Studio : YouTube channel
using System;
using UnityEngine;

public class Terrain
{
    private Texture2D m_Texture;
    private Sprite m_Sprite;
    private Vector2 m_Pivot;
    private float m_PixelsPerUnit;

    public Texture2D Texture => m_Texture;
    public Sprite Sprite => m_Sprite;
    public Vector2 Pivot => m_Pivot;

    public Terrain(Texture2D texture, Vector2 pivot, float pixelsPerUnity)
    {
        m_Texture = texture;
        m_Pivot = pivot;
        m_PixelsPerUnit = pixelsPerUnity;

        RecreateSprite();
    }

    public static Terrain CreateFromSprite(Sprite sprite)
    {
        Rect rect = sprite.rect;

        Texture2D texture = new(
            (int)rect.width,
            (int)rect.height,
            TextureFormat.RGBA32,
            mipChain:false
        );

        texture.filterMode = FilterMode.Point;

        Color32[] pixels = sprite.texture.GetPixels32();
        texture.SetPixels32(pixels);
        texture.Apply();

        Vector2 normalizedPivot = new(sprite.pivot.x / rect.width, sprite.pivot.y / rect.height);

        return new Terrain(texture, normalizedPivot, sprite.pixelsPerUnit);
    }

    private void RecreateSprite()
    {
        m_Sprite = Sprite.Create(
            m_Texture,
            new Rect(0, 0, m_Texture.width, m_Texture.height),
            new Vector2(0.5f, 0.5f),
            m_PixelsPerUnit,
            extrude:0,
            SpriteMeshType.FullRect,
            Vector4.zero,
            generateFallbackPhysicsShape:false
        );
    }

    internal Vector2Int WorldToTexturePosition(Vector2 worldPosition, Transform rendererTransform)
    {
        Vector2 localPosition = rendererTransform.InverseTransformPoint(worldPosition);
        int x = Mathf.FloorToInt(localPosition.x * m_PixelsPerUnit + m_Sprite.pivot.x);
        int y = Mathf.FloorToInt(localPosition.y * m_PixelsPerUnit + m_Sprite.pivot.y);

        return new Vector2Int(x, y);
    }

    public bool IsValidTexturePosition(Vector2Int texturePosition)
    {
        return texturePosition.x >= 0 && texturePosition.y >= 0
                                      && texturePosition.x < m_Texture.width
                                      && texturePosition.y < m_Texture.height;
    }

    public bool SetPixel(Vector2Int texturePosition, Color color)
    {
        if (!IsValidTexturePosition(texturePosition))
            return false;

        m_Texture.SetPixel(texturePosition.x, texturePosition.y, color);
        return true;
    }

    public void ApplyChanges()
    {
        m_Texture.Apply();
    }

    public bool[][] GetPixelsState()
    {
        int width = m_Texture.width;
        int height = m_Texture.height;
        Color[] data = m_Texture.GetPixels();

        bool[][] pixels = new bool[height][];
        for (int i = 0; i < height; i++)
        {
            pixels[i] = new bool[width];
            int row = i * width;
            for (int j = 0; j < width; j++)
            {
                pixels[i][j] = data[row + j].a > 0.5f;
            }
        }

        return pixels;
    }
}
