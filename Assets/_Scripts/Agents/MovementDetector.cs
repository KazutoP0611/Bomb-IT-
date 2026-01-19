using UnityEngine;

/// <summary>
/// Detects if the character is grounded and if it can fit in the space when jumping or
/// moving where there is a low ceiling
/// </summary>
public class MovementDetector : MonoBehaviour
{
    public Vector3? GroundedPoint { get; private set; }
    public bool IsGrounded => GroundedPoint.HasValue;

    public Collider2D GroundedCollider { get; private set; }

    [SerializeField]
    private Collider2D m_characterGroundedCollider;
    [SerializeField]
    private Collider2D m_characterJumpCollider;

    /// <summary>
    /// Defines which layers should be detected as blocking
    /// </summary>
    [SerializeField]
    private ContactFilter2D m_groundedContactFilter;

    /// <summary>
    /// Raycast hit results
    /// </summary>
    private RaycastHit2D[] m_result = new RaycastHit2D[2];

    /// <summary>
    /// Grid Cell size (assuming the same size in both X and Y). It would be best to access Grid
    /// object but at the same time we want to keep the Detector class as separate and reusable
    /// </summary>
    [field: SerializeField]
    public float Distance { get; set; } = 0.03125f;

    // /// <summary>
    // /// How deep in pixels can the slop be to be considered sticky movement and not falling
    // /// </summary>
    // [SerializeField, Min(1)]
    // private float m_slopeMaxHeightInPixels = 4;

    /// <summary>
    /// Extra distance used when detecting if we are grounded
    /// </summary>
    [field: SerializeField]
    public float NearMissDistance { get; set; } = 0.01f;

    private float m_halfDistance;

    [SerializeField, Min(0.1f)]
    private float m_characterHeight = 0.5f;

    /// <summary>
    /// To prevent constant Moving-Falling state changes we assume that if there is ground
    /// below the Agent at the certain distance we keep it moving
    /// </summary>
    [SerializeField] 
    private int m_movingFallingCheckMultiplier = 10;
    
    /// <summary>
    /// For grounded check when the Agent is already falling down
    /// </summary>
    [SerializeField]
    private int m_fallingGroundedCheckMultiplier = 5;
    
    private void Start()
    {
        m_halfDistance = Distance / 2f;
    }
    
    /// <summary>
    /// Grounded check uses Collider.Cast because the map is made out of pixels
    /// and pixels have thickness. See the Agent prefab colliders size - it is a bit
    /// smaller that the size of a pixel
    /// </summary>
    /// <param name="displacementVector"></param>
    /// <returns></returns>
    public bool CheckIsGrounded(Vector2 displacementVector)
    {
        float distance = Mathf.Max(Mathf.Abs(displacementVector.y), m_fallingGroundedCheckMultiplier * Distance);
        if(m_characterGroundedCollider.Cast(Vector3.down, m_groundedContactFilter, m_result, distance + NearMissDistance) > 0)
        {
            GroundedPoint = m_result[0].point;
            GroundedCollider = m_result[0].collider;
        }
        else
        {
            GroundedPoint = null;
            GroundedCollider = null;
        }
        return IsGrounded;
    }
    
    /// <summary>
    /// Additional Cast used to avoid triggering Fall state when we are still moving
    /// </summary>
    /// <param name="displacementVector">Offset to the next position on the path</param>
    /// <returns>If we are grounded</returns>
    public bool CheckIsGroundedWhenMoving(Vector2 displacementVector)
    {
        float distance = Mathf.Max(Mathf.Abs(displacementVector.y), m_movingFallingCheckMultiplier * Distance);
        if(m_characterGroundedCollider.Cast(Vector3.down, m_groundedContactFilter, m_result, distance + NearMissDistance) > 0)
        {
            GroundedPoint = m_result[0].point;
            GroundedCollider = m_result[0].collider;
        }
        else
        {
            GroundedPoint = null;
            GroundedCollider = null;
        }
        return IsGrounded;
    }

    /// <summary>
    /// Checks if the Agent can fit into a specific space 
    /// </summary>
    /// <param name="nextPosition">Target movement position</param>
    /// <returns>If we can move to this position</returns>
    public bool CanCharacterFitAt(Vector2 nextPosition)
    {
        RaycastHit2D hitResult 
            = Physics2D.Raycast(nextPosition, Vector2.up, m_characterHeight, m_groundedContactFilter.layerMask);
        if(hitResult.collider != null)
            Debug.Log($"Hit {hitResult.collider.gameObject.name}");
        return hitResult.collider == null;
    }

    public RaycastHit2D CheckJumpCollisions(Vector2 jumpStep)
    {
        RaycastHit2D[] results = new RaycastHit2D[2];
        Debug.DrawRay(m_characterJumpCollider.gameObject.transform.position, jumpStep, Color.blue);
        if(m_characterJumpCollider.Cast(jumpStep.normalized,m_groundedContactFilter, results, jumpStep.magnitude) > 0)
        {
            return results[0];
        }
        return new RaycastHit2D();
    }

    // public Vector2 GetSlopeVector(Vector2 currentPosition, Vector2 input)
    // {
    //     RaycastHit2D[] obstacles = new RaycastHit2D[1];
    //     bool isObstacleInFront = Physics2D.Raycast(currentPosition, Vector2.right * input.x, m_groundedContactFilter, obstacles, Distance) > 0;
    //     
    //     Vector2 slopeVector = Vector2.right * input.x * Distance;
    //     Vector2 raycastStartpoint = currentPosition + slopeVector;
    //     
    //
    //     float raycastDistance = m_slopeMaxHeightInPixels * Distance + NearMissDistance;
    //     
    //     RaycastHit2D[] nextPositionHits = new RaycastHit2D[2];
    //     Debug.DrawLine(currentPosition, raycastStartpoint, Color.magenta);
    //
    //     if (isObstacleInFront) 
    //     {
    //         if (Physics2D.Raycast(raycastStartpoint, Vector2.up,
    //             m_groundedContactFilter, nextPositionHits, raycastDistance) > 0)
    //         {
    //             Debug.DrawRay(nextPositionHits[0].point, Vector2.up * Distance, Color.green);
    //             slopeVector = (nextPositionHits[0].point + Vector2.up * NearMissDistance) - currentPosition;
    //         }
    //         else
    //         {
    //             return Vector2.zero;
    //         }
    //         
    //     }
    //     else
    //     {
    //         if (Physics2D.Raycast(raycastStartpoint, Vector2.up,
    //                         m_groundedContactFilter, nextPositionHits, raycastDistance) > 0)
    //         {
    //             Debug.DrawRay(nextPositionHits[0].point, Vector2.up * Distance, Color.green);
    //             slopeVector = (nextPositionHits[0].point + Vector2.up * NearMissDistance) - currentPosition;
    //         }
    //         else if (Physics2D.Raycast(raycastStartpoint, Vector2.down,
    //                      m_groundedContactFilter, nextPositionHits, raycastDistance) > 0)
    //         {
    //             float distance = Vector2.Distance(raycastStartpoint, nextPositionHits[0].point);
    //             Debug.Log(distance);
    //             if (distance > m_halfDistance)
    //             {
    //                 Debug.DrawRay(nextPositionHits[0].point, Vector2.up * Distance, Color.green);
    //                 slopeVector = (nextPositionHits[0].point + Vector2.up * NearMissDistance) - currentPosition;
    //             }
    //
    //         }
    //     }
    //
    //     
    //     return slopeVector;
    // }

    private void OnDrawGizmos()
    {
        if (Application.isPlaying)
        {
            if (IsGrounded)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawSphere(GroundedPoint.Value, Distance*0.2f);
                Gizmos.color = Color.lavender;
                Gizmos.DrawRay(GroundedPoint.Value, Vector2.up * m_characterHeight);
            }
        }
    }
}
