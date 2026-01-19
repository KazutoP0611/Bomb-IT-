using SVS.Rendering;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Example usage for terrain modification
public class DestructibleTerrain : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer m_spriteRenderer;
    private ModifiableTexture m_modifiableTexture;
    [SerializeField]
    private Grid m_tilemapGrid;
    public Sprite ModifiedSprite => m_modifiableTexture.Sprite == null ? m_spriteRenderer.sprite : m_modifiableTexture.Sprite;

    private static readonly List<Vector2Int> DEFAULT_LIST
        = new List<Vector2Int> { new Vector2Int(0, 0) };

    //private TerrainQuadtree m_terrainQuadtree;

    [SerializeField]
    private SpriteRenderer m_visualization;
    [SerializeField]
    private bool m_showGizmos = true;
    [SerializeField]
    private TilemapColliderGenerator m_tilemapColliderGenerator;

    [SerializeField]
    private ChunkManager m_chunkManager;

    [SerializeField]
    private Vector2Int m_colliderChunkSize = new(300, 300);
    private Vector2 m_gridRelativeChunkSize;

    [SerializeField]
    private TilemapColliderGenerator m_tilemapColliderGeneratorPrefab;

    private void Awake()
    {
        if (m_spriteRenderer == null)
            m_spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        m_gridRelativeChunkSize = new Vector3(m_colliderChunkSize.x * m_tilemapGrid.cellSize.x, 
            m_colliderChunkSize.y * m_tilemapGrid.cellSize.y);

        if (m_spriteRenderer != null)
        {
            //Create destructible terrain texture
            m_modifiableTexture = ModifiableTexture.CreateFromSprite(m_spriteRenderer.sprite);
            m_spriteRenderer.sprite = m_modifiableTexture.Sprite;

            //Prepare a collider and split it into chunks
            //We first calculate the grid of chunks
            Vector2Int chunkGridSize 
                = SplitTextureIntoColliderChunks(
                    m_modifiableTexture.Texture.width,m_modifiableTexture.Texture.height, 
                    m_colliderChunkSize);

            //Each pixel will define the shape of the collider
            bool[][] pixels = m_modifiableTexture.GetPixelStates();

            PrepareColliderChunks(m_tilemapColliderGeneratorPrefab,
                chunkGridSize,
                m_colliderChunkSize,
                -m_modifiableTexture.Sprite.pivot,
                pixels);
            
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (Application.isPlaying)
        {
            if(m_chunkManager != null)
            {
                
                Vector3 chunkSize = new(
                    m_colliderChunkSize.x * m_tilemapGrid.cellSize.x, 
                    m_colliderChunkSize.y * m_tilemapGrid.cellSize.y, 
                    0);
                Vector3 halfSize = chunkSize / 2f;
                Gizmos.color = Color.green;

                m_chunkManager.DrawGizmos(chunkSize, halfSize);
            }
        }
    }

    private void PrepareColliderChunks(
        TilemapColliderGenerator prefab, Vector2Int chunkGridSize, 
        Vector2Int chunkSize, Vector2 textureBottomLeftCorner, bool[][] pixelsRowMajor)
    {
        //Loop for each chunk 
        for (int x = 0; x < chunkGridSize.x; x++)
        {
            for (int y = 0; y < chunkGridSize.y; y++)
            {
                //Each chunk is placed starting from the bottom-left corner of the texture + grid offset
                Vector3Int offset = new Vector3Int(x* chunkSize.x, y* chunkSize.y, 0);
                Vector3 bottomLeftCorner = (Vector3)textureBottomLeftCorner + offset;
                //We need to convert units to pixel grid size units 
                bottomLeftCorner.Scale(m_tilemapGrid.cellSize);
                
                TilemapColliderGenerator colliderChunk 
                    = Instantiate(prefab,bottomLeftCorner,Quaternion.identity, m_tilemapGrid.transform);
                
                colliderChunk.gameObject.name = $"Chunk_{x}_{y}";
                m_chunkManager.AddChunk(new(x, y),colliderChunk);

                //because pixels array is row major we y component defines rows and x cols
                bool[][] pixelValues = SliceArray(pixelsRowMajor, offset.y, offset.x, chunkSize.y, chunkSize.x);
                colliderChunk.PrepareCollider(pixelValues);
                Debug.Log($"Placing Tilemap at {bottomLeftCorner}");
            }
        }

    }

    /// <summary>
    /// Slices pixels array to fill in each chunk
    /// </summary>
    /// <param name="sourceArray"></param>
    /// <param name="startRow"></param>
    /// <param name="startCol"></param>
    /// <param name="numRows"></param>
    /// <param name="numCols"></param>
    /// <returns></returns>
    private bool[][] SliceArray(bool[][] sourceArray, int startRow, int startCol, int numRows, int numCols)
    {
        int sourceWidth = sourceArray.Length;
        int sourceHeight = sourceArray[0].Length;

        // Clamp the dimensions to avoid out-of-bounds access
        int actualWidth = Math.Min(numRows, sourceWidth - startRow);
        int actualHeight = Math.Min(numCols, sourceHeight - startCol);

        // Ensure we don't go negative
        actualWidth = Math.Max(0, actualWidth);
        actualHeight = Math.Max(0, actualHeight);

        // Create the result array
        bool[][] result = new bool[actualWidth][];
        for (int row = 0; row < actualWidth; row++)
        {
            result[row] = new bool[actualHeight];
            for (int col = 0; col < actualHeight; col++)
            {
                result[row][col] = sourceArray[startRow + row][startCol + col];
            }
        }
        return result;
    }

    /// <summary>
    /// Separates the texture into a grid of colliders based on width and height of each chunk.
    /// We do that to optimize performance.
    /// </summary>
    /// <param name="width"></param>
    /// <param name="height"></param>
    /// <param name="m_colliderChunkSize"></param>
    /// <returns></returns>
    private Vector2Int SplitTextureIntoColliderChunks(int width, int height, Vector2Int m_colliderChunkSize)
    {
        int chunkCountRight = Mathf.CeilToInt(width / (float)m_colliderChunkSize.x);
        int chunkCountUp = Mathf.CeilToInt(height / (float)m_colliderChunkSize.y);
        Debug.Log($"Texture size is: {width} x {height}");
        Debug.Log($"Collider Chunks grid will be: {chunkCountRight} x {chunkCountUp}");
        return new(chunkCountRight, chunkCountUp);
    }

    /// <summary>
    /// Calculates which pixels from our texture should be removed when we hit the terrain
    /// </summary>
    /// <param name="worldPosition"></param>
    /// <param name="range"></param>
    public void RemoveTerrainAt(Vector2 worldPosition, float range)
    {
        //convert world units to grid units (assuming that grid is uniform in x and y)
        int rangeInt = Mathf.RoundToInt(range/m_tilemapGrid.cellSize.x);
        //list of pixels as offsets from hit origin position
        List<Vector2Int> affectedPixelsAsOffset = GetCircleOffsets(rangeInt);
        //hit origin in texture space
        Vector2Int basePosition = m_modifiableTexture.WorldToTexturePosition(worldPosition, m_spriteRenderer.transform);
        //process offsets
        List<Vector2Int> optimizedPixelsAsOffset = RemoveInvalidOffsets(affectedPixelsAsOffset, basePosition);
        if (optimizedPixelsAsOffset.Count > 0)
            ModifyTextureAt(basePosition, Color.clear, optimizedPixelsAsOffset);

        //Get collider chunks that are affected
        List<TilemapColliderGenerator> chunksToModify = m_chunkManager.GetClosestChunk(worldPosition);
        //try removing each pixel position from each chunk
        foreach (var item in chunksToModify)
        {
            item.DestroyTerrain(worldPosition, affectedPixelsAsOffset);
        }

    }
    
    /// <summary>
    /// Removes offset positions that are invalid
    /// </summary>
    /// <param name="affectedPixelsAsOffset"></param>
    /// <param name="basePosition"></param>
    /// <returns></returns>
    private List<Vector2Int> RemoveInvalidOffsets(List<Vector2Int> affectedPixelsAsOffset, Vector2Int basePosition)
    {
        List<Vector2Int> newOffsets = new();
        foreach (var offset in affectedPixelsAsOffset)
        {
            if(m_modifiableTexture.IsValidTexturePosition(basePosition + offset))
            {
                newOffsets.Add(offset);
            }

        }
        return newOffsets;
    }

    /// <summary>
    /// Modifies texture pixels
    /// </summary>
    /// <param name="texturePosition"></param>
    /// <param name="color"></param>
    /// <param name="offsetsInTextureSpace"></param>
    private void ModifyTextureAt(Vector2Int texturePosition, Color color, List<Vector2Int> offsetsInTextureSpace = null)
    {
        if (m_modifiableTexture == null)
            return;
        offsetsInTextureSpace = offsetsInTextureSpace ?? DEFAULT_LIST;
        
        foreach (var offset in offsetsInTextureSpace)
        {
            Vector2Int pixelPosition = texturePosition + offset;
            m_modifiableTexture.SetPixel(texturePosition + offset, color);
        }
        m_modifiableTexture.ApplyPixelChange();
    }

    /// <summary>
    /// Calculate a circular area of effect for explosions
    /// </summary>
    /// <param name="radius"></param>
    /// <returns></returns>
    private List<Vector2Int> GetCircleOffsets(int radius)
    {
        List<Vector2Int> offsets = new List<Vector2Int>();

        // Iterate through a square that bounds the circle
        for (int x = -radius; x <= radius; x++)
        {
            for (int y = -radius; y <= radius; y++)
            {
                // Check if this point lies within the circle using distance formula
                if (x * x + y * y <= radius * radius)
                {
                    offsets.Add(new Vector2Int(x, y));
                }
            }
        }

        return offsets;
    }
    
}
