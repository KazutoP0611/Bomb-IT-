using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Stores references to collider chunks
/// </summary>
public class ChunkManager : MonoBehaviour
{
    //Terrain chunk data
    Dictionary<int, Vector2Int> m_chunkIds = new();
    Dictionary<Vector2Int, TilemapColliderGenerator> m_chunks = new();

    public void AddChunk(Vector2Int position, TilemapColliderGenerator chunkData)
    {
        m_chunks.Add(position, chunkData);
        m_chunkIds.Add(chunkData.GetInstanceID(), position);
    }

    public TilemapColliderGenerator GetChunkById(int chunkId)
    {
        if (m_chunkIds.ContainsKey(chunkId))
            return m_chunks[m_chunkIds[chunkId]];

        return null;
    }

    public List<TilemapColliderGenerator> GetNeighboursOf(int chunkId)
    {
        TilemapColliderGenerator mainChunk = GetChunkById(chunkId);

        if (mainChunk == null)
            return new();

        Vector2Int chunkPosition = m_chunkIds[chunkId];
        List<TilemapColliderGenerator> neighbours = new();
        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                Vector2Int neighboursPosition = chunkPosition + new Vector2Int(x, y);
                if (m_chunks.ContainsKey(neighboursPosition))
                {
                    neighbours.Add(m_chunks[neighboursPosition]);
                }
            }
        }

        return neighbours;
    }

    /// <summary>
    /// Gets the chunk that is closest to the given world position
    /// </summary>
    /// <param name="worldPosition"></param>
    /// <returns></returns>
    public List<TilemapColliderGenerator> GetClosestChunk(Vector2 worldPosition)
    {
        // Temporary list to store distance and corresponding collider
        List<(float distance, TilemapColliderGenerator collider)> colliderDistanceList = new();

        foreach (var item in m_chunks)
        {
            float distance = Vector3.Distance(item.Value.transform.position, worldPosition);
            colliderDistanceList.Add((distance, item.Value));
        }

        // Sort the list by distance (ascending)
        colliderDistanceList.Sort((a, b) => a.distance.CompareTo(b.distance));

        // Prepare the result list with up to 4 closest colliders
        List<TilemapColliderGenerator> closestColliders = new();
        int count = Mathf.Min(6, colliderDistanceList.Count);
        for (int i = 0; i < count; i++)
        {
            closestColliders.Add(colliderDistanceList[i].collider);
        }

        return closestColliders;
    }

    public void DrawGizmos(Vector3 chunkSize, Vector3 halfSize)
    {
        if (m_chunks.Count > 0)
        {
            foreach (var item in m_chunks)
            {
                Gizmos.DrawWireCube(item.Value.transform.position + halfSize, chunkSize);
            }
        }
    }
}
