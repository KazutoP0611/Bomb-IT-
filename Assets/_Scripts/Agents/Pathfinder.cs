using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Pathfinding algorithm for a chunked terrain 
/// </summary>
public class Pathfinder : MonoBehaviour
{
    [SerializeField]
    private ChunkManager m_chunkManager;
    private List<Vector3> tempPath = new();
    [SerializeField]
    private int m_maxClimbHeight = 5;
    internal List<Vector3> GetPath(Vector2 groundedCellPosition, TilemapColliderGenerator chunk, Vector2Int inputDirection)
    {
        inputDirection.y = 0;
        List<TilemapColliderGenerator> neighbourChunks = m_chunkManager.GetNeighboursOf(chunk.GetInstanceID());
        Queue<Vector2Int> cellsToCheck = new();
        List<Vector2Int> path = new();
        HashSet<Vector2Int> visitedCells = new();
        if (chunk != null)
        {
            //setup
            Vector2Int cellposition = (Vector2Int)chunk.GetTilePositionFor(groundedCellPosition);
            cellsToCheck.Enqueue(cellposition);

            //main pathfinding loop
            while (cellsToCheck.Count > 0)
            {
                Vector2Int currentCell = cellsToCheck.Dequeue();
                if (visitedCells.Contains(currentCell))
                    continue;
                visitedCells.Add(currentCell);
                //check tile to the left/right and down, next to the side and lastly up (slope)
                foreach (Vector2Int directionOffset in GetDirectionsToCheck(inputDirection))
                {
                    Vector2Int neighbour = currentCell + directionOffset;
                    if (chunk.IsCellTerrain(neighbour))
                    {
                        continue;
                    }
                    //Handles situation where next point is part of a neighbour chunk
                    if (chunk.CheckIfChunkContainsCell(neighbour) == false
                        && IsCellTerrainInNeighbourChunk(chunk.GetTileWorldPosition((Vector3Int)neighbour), neighbourChunks))
                    {
                        continue;
                    }

                    //handles situation where bottm-left neighbour has ground tile above
                    if (chunk.IsCellTerrain(neighbour + Vector2Int.up))
                    {
                        continue;
                    }
                    if (chunk.CheckIfChunkContainsCell(neighbour + Vector2Int.up) == false
                        && IsCellTerrainInNeighbourChunk(chunk.GetTileWorldPosition((Vector3Int)(neighbour + Vector2Int.up)), neighbourChunks))
                    {
                        continue;
                    }

                    path.Add(neighbour);
                    cellsToCheck.Enqueue(neighbour);
                    break; // break because we want to only add the first cell starting from the bottom
                }
                if(path.Count >= 3)
                {
                    break;
                }
                if (path.Count < 3 && cellsToCheck.Count == 0)
                {
                    //handle climb up
                    Vector2Int? nextPosition = null;
                    for (int i = 0; i < m_maxClimbHeight; i++)
                    {
                        Vector2Int cellUpwards = cellposition + Vector2Int.up * (i + 1);
                        if (path.Count > 0)
                            cellUpwards = path[^1] + Vector2Int.up * (i + 1);
                        if (visitedCells.Contains(cellUpwards))
                            break;
                        if (chunk.IsCellTerrain(cellUpwards) == false
                        && IsCellTerrainInNeighbourChunk(chunk.GetTileWorldPosition((Vector3Int)cellUpwards), neighbourChunks) == false)
                        {
                            Vector2Int cellInMovementDirection = cellUpwards + inputDirection;

                            if (chunk.IsCellTerrain(cellInMovementDirection)
                        || IsCellTerrainInNeighbourChunk(chunk.GetTileWorldPosition((Vector3Int)cellInMovementDirection), neighbourChunks))
                            {
                                continue;
                            }
                            else
                            {
                                nextPosition = cellInMovementDirection;
                                break;
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                    if (nextPosition.HasValue)
                    {
                        if (visitedCells.Contains(nextPosition.Value) == false)
                        {
                            path.Add(nextPosition.Value);
                            if(path.Count < 3)
                                cellsToCheck.Enqueue(nextPosition.Value);
                            continue;
                        }
                    }

                }
            }
            if (path.Count > 0)
            {
                List<Vector3> pathToReturn = new();
                foreach (var pos in path)
                {
                    pathToReturn.Add((Vector2)chunk.GetTileWorldCenter((Vector3Int)pos));
                }
                tempPath = pathToReturn;
                return pathToReturn;
            }
        }
        return new();
    }

    private bool IsCellTerrainInNeighbourChunk(Vector3 neighbourWorldPos, List<TilemapColliderGenerator> neighbours)
    {
        
        foreach (var neighbourChunk in neighbours)
        {
            Vector2Int neighbour = (Vector2Int)neighbourChunk.GetTilePositionFor(neighbourWorldPos);
            if (neighbourChunk.IsCellTerrain(neighbour))
            {
                return true;
            }
        }
        return false;
    }

    private IEnumerable<Vector2Int> GetDirectionsToCheck(Vector2Int inputDirection)
    {
        if (inputDirection.x > 0)
        {
            return new List<Vector2Int>
            {
                Vector2Int.right + Vector2Int.down,
                Vector2Int.right,
                Vector2Int.right + Vector2Int.up
            };
        }
        else if (inputDirection.x < 0)
        {
            return new List<Vector2Int>
            {
                Vector2Int.left + Vector2Int.down,
                Vector2Int.left,
                Vector2Int.left + Vector2Int.up
            };
        }
        return new List<Vector2Int>();
    }

    private void OnDrawGizmos()
    {
        if (Application.isPlaying)
        {
            Gizmos.color = Color.blue;
            foreach (var pos in tempPath)
            {
                Gizmos.DrawCube(pos, new(0.03f, 0.03f));
            }

        }
    }
}
