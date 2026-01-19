using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Pathfinding movement class. Allows the Agents to stick to the surface by using
/// a pathfinding algorithm and the fact that the map is made out of pixels (grid)
/// </summary>
public class CharacterMovementPathfinding : MonoBehaviour, IForceAffectable
{
    private Pathfinder m_pathfinder;

    [Header("Movement Settings")] 
    [SerializeField]
    private float m_speed = 2f;

    [SerializeField] 
    private float m_gravityScale = 15f;

    [Header("Jump Settings")] 
    
    //Agents jump as high as jumpForce allows and as in the direction it faces
    //as "forwardJumpForce" is set. This gives us the worms like jump.
    [SerializeField]
    private float m_forwardJumpForce = 1.7f;
    [SerializeField] private float m_jumpForce = 4;

    [Header("Components")] [SerializeField]
    private Rigidbody2D m_rb2d;

    /// <summary>
    /// Detects if the Agent is grounded and if it can "fit" in the selected space
    /// </summary>
    [SerializeField] private MovementDetector m_detector;

    //States
    private bool m_isFalling = false;
    private bool m_isJumping = false;
    private bool m_isMoving = false;

    //jump helper fields
    private Vector2 m_previousNonZeroMovementInput, m_previousMovementInput;
    private int m_previousJumpMovementDirectionX = 0;
    private Vector2 m_jumpVelocity;

    //movement helper fields
    private Queue<Vector2> m_currentPath = new(); // Active path to follow
    private Vector2 m_currentTarget;
    private float m_reachThreshold = 0.01f; // How close to the point we must be to "arrive"

    //fall helper fields
    private Vector2 m_fallVelocity;

    [SerializeField] private CharacterAnimations m_characterAnimations;

    public event Action OnMovementStopped;

    void Start()
    {
        // Ensure rigidbody is kinematic
        if (m_rb2d == null)
            m_rb2d = GetComponent<Rigidbody2D>();

        m_rb2d.bodyType = RigidbodyType2D.Kinematic;

        // Get detector if not assigned
        if (m_detector == null)
            m_detector = GetComponent<MovementDetector>();
        m_pathfinder = FindFirstObjectByType<Pathfinder>();

        if (m_pathfinder == null)
            Debug.LogError("No Pathfinder object present in this scene");
    }

    private void FixedUpdate()
    {
        //set the fall velocity based on gravity
        m_fallVelocity += Vector2.down * m_gravityScale * Time.fixedDeltaTime;

        //Ensured that if we remove ground below the Agent at any point it will fall instead
        //of floating in the air
        IdleGravityCheck();

        //if we are jumping move the character up and check if we started to fall
        if (m_isJumping)
        {
            HandleJumpingState();
            return;
        }

        //it needs to be applied here because if we are jumping and velocity.y <  0
        //this code will make the movement continue downwards smoothly
        if (m_isFalling)
        {
            HandleFallingState();
            return;
        }

        //if we want to move follow the path but also check if we are still grounded
        if (m_isMoving)
        {
            HandleMovementState();
        }
    }

    /// <summary>
    /// Moves the character along the calculated path or just forward
    /// if there is no pat. Relies on Fallig state to bring the agent down
    /// for it to appear as sticking to the ground
    /// </summary>
    private void HandleMovementState()
    {
        Vector2 currentPosition = m_rb2d.position;
        float step = m_speed * Time.fixedDeltaTime;

        Vector2 nextPosition = Vector2.MoveTowards(currentPosition, m_currentTarget, step);
        m_rb2d.MovePosition(nextPosition);
        
        if (m_detector.CheckIsGrounded(m_fallVelocity) == false)
        {
            ResetStates();
            return;
        }

        m_fallVelocity = Vector2.zero;
        m_characterAnimations.PlayAnimation(AnimationType.Move);
        if (m_currentPath.Count <= 0)
        {
            ResetStates();
        }
        else if (Vector2.Distance(nextPosition, m_currentTarget) <= m_reachThreshold)
        {
            if (AdvanceToNextPoint() == false)
            {
                m_isMoving = false;
            }
        }
    }

    /// <summary>
    /// Makes the character fall down until it hits the ground
    /// </summary>
    private void HandleFallingState()
    {
        Vector2 fallStep = m_fallVelocity * Time.fixedDeltaTime;
        if (Mathf.Abs(fallStep.x) > 0)
        {
            RaycastHit2D result = m_detector.CheckJumpCollisions(fallStep);
            if (result.collider != null)
            {
                m_fallVelocity.x = 0;
                fallStep.x = 0;
            }
        }

        m_detector.CheckIsGrounded(fallStep);
        if (m_detector.IsGrounded == false)
        {
            if(m_detector.CheckIsGroundedWhenMoving(fallStep))
                m_characterAnimations.PlayAnimation(AnimationType.Fall);
            
            Vector3 nextPosition = m_rb2d.position + fallStep;
            
            if (m_detector.CanCharacterFitAt(nextPosition))
            {
                // Move character
                m_rb2d.MovePosition(nextPosition);
            }
            else
            {
                fallStep.x = 0;
                m_rb2d.MovePosition(m_rb2d.position + fallStep);
            }
        }
        else
        {
            //If we became grounded and are falling stop the fall movement
            Vector2 groundedPos = m_detector.GroundedPoint.Value + new Vector3(0, m_detector.NearMissDistance);
            m_characterAnimations.PlayAnimation(AnimationType.Idle);
            m_rb2d.MovePosition(groundedPos);
            ResetStates();
            m_fallVelocity = Vector2.zero;
        }
    }

    /// <summary>
    /// Applies gravity and moves the Agent in the air. Transitions to Fall state when needed
    /// </summary>
    private void HandleJumpingState()
    {
        Vector2 velocitySum = (m_jumpVelocity + m_fallVelocity);
        // Stop movement if character wont fit 
        RaycastHit2D result = m_detector.CheckJumpCollisions(velocitySum * Time.fixedDeltaTime);
        if (result.collider != null)
        {
            // Hit ceiling → fall
            ResetStates();
            m_isFalling = true;
            return;
        }

        if (velocitySum.y <= 0)
        {
            ResetStates();
            m_isFalling = true;
            m_fallVelocity = velocitySum;
            m_characterAnimations.PlayAnimation(AnimationType.Fall);
            //we cant return here because we need to trigger fall state
        }
        else
        {
            // Apply jump movement
            m_rb2d.MovePosition(m_rb2d.position + velocitySum * Time.fixedDeltaTime);
        }
    }

    /// <summary>
    /// Ensures that the Agent reacts to a situation where ground is removed from beneth it.
    /// </summary>
    private void IdleGravityCheck()
    {
        //if standing still or falling check if we are grounded
        if (m_isMoving == false && m_isJumping == false && m_isFalling == false)
        {
            m_detector.CheckIsGrounded(m_fallVelocity * Time.fixedDeltaTime);


            if (m_detector.IsGrounded)
            {
                ResetStates();
                m_fallVelocity = Vector2.zero;
                m_characterAnimations.PlayAnimation(AnimationType.Idle);
                OnMovementStopped?.Invoke();
            }
            else
            {
                m_isFalling = true;
                m_characterAnimations.PlayAnimation(AnimationType.Fall);
            }
        }
    }

    /// <summary>
    /// Uses Pathfinding to get a new path or just moves the character forward
    /// </summary>
    /// <param name="movementInput">Movement input</param>
    public void Move(Vector2 movementInput)
    {
        movementInput.y = 0;
        //save the previous input
        m_previousMovementInput = movementInput;

        //if we are falling or jumping ignore the input
        if (m_isFalling || m_isJumping)
            return;

        //Set direction only if movement state is active
        m_characterAnimations.SetDirection((Mathf.RoundToInt(movementInput.x)));

        //stop movement if we let go of the input
        if (movementInput.sqrMagnitude == 0)
        {
            ResetStates();
            m_characterAnimations.PlayAnimation(AnimationType.Idle);
            m_previousNonZeroMovementInput = Vector2.zero;
            return;
        }


        //If we are not yet moving but the input is non-zero get the path or modify the current path
        if (!m_isMoving)
        {
            if (TrySettingNewPath(movementInput))
            {
                m_isMoving = true;
            }
        }
        else if (Mathf.Sign(movementInput.x) != Mathf.Sign(m_previousNonZeroMovementInput.x))
        {
            // Direction change → stop and start new path
            ResetStates();
            if (TrySettingNewPath(movementInput))
            {
                m_isMoving = true;
            }
        }
    }

    /// <summary>
    /// Applies jump force 
    /// </summary>
    public void Jump()
    {
        //jump only if we are not currently jumping and are grounded
        if (m_detector.IsGrounded && m_isJumping == false)
        {
            ResetStates();
            m_characterAnimations.PlayAnimation(AnimationType.Jump);
            //set jumping
            m_isJumping = true;
            m_jumpVelocity = new Vector2(m_previousMovementInput.x * m_forwardJumpForce, m_jumpForce);

            m_fallVelocity = Vector2.zero;
        }
    }

    /// <summary>
    /// Only when all the other bool State values are false we are idle (default state)
    /// </summary>
    /// <returns></returns>
    public bool IsIdle()
    {
        return m_isFalling == m_isJumping == m_isMoving == false;
    }

    /// <summary>
    /// When a projectile hits nearby / the character this method makes it fly away
    /// </summary>
    /// <param name="force">Force direction</param>
    public void ApplyForce(Vector2 force)
    {
        // cancel path-following and any current motion
        ResetStates(); // clears move/jump/fall flags & path queue. Keeps detector data intact. :contentReference[oaicite:3]{index=3}

        // Start a "jump-like" arc driven by existing jumping/falling code
        m_isJumping = true;

        // Reuse your jump velocity path:
        // - horizontal: let force.x decide direction/speed
        // - vertical: force.y (if zero or negative, we can give a tiny lift so collisions/gravity code engages)
        float minLift = 0.01f;
        float vx = force.x; // knockback or shove
        float vy = Mathf.Abs(force.y) > 0 ? force.y : minLift;

        m_jumpVelocity = new Vector2(vx, vy); // same variable HandleJumpingState() uses
        m_fallVelocity = Vector2.zero; // reset accumulated gravity so arc starts clean

        // Optional: drive facing/anim
        m_previousJumpMovementDirectionX = Mathf.RoundToInt(Mathf.Sign(vx));
        m_characterAnimations.PlayAnimation(AnimationType.Jump);
    }

    /// <summary>
    /// Since I use a basic State patter implementation using bool flags
    /// this method ensures that I reset all the bool flags and other setting correctly every time
    /// </summary>
    private void ResetStates()
    {
        //reset movement
        m_isMoving = false;
        m_currentPath.Clear();
        m_currentTarget = m_rb2d.position;

        //reset jump and fall
        m_isFalling = false;
        m_isJumping = false;
        m_jumpVelocity = Vector2.zero;
    }

    /// <summary>
    /// Calculate a new path based on the direction of movement
    /// </summary>
    /// <param name="direction"></param>
    /// <returns>Is path available</returns>
    private bool TrySettingNewPath(Vector2 direction)
    {
        if (m_detector.GroundedPoint.HasValue == false)
            return false;
        Vector3 groundedPoint = m_detector.GroundedPoint.Value;

        var generator = m_detector.GroundedCollider.GetComponent<TilemapColliderGenerator>();
        if (generator == null)
            return false;

        List<Vector3> path = m_pathfinder.GetPath(groundedPoint, generator, Vector2Int.RoundToInt(direction));
        if (path == null || path.Count == 0)
            return false;

        foreach (var point in path)
            m_currentPath.Enqueue((Vector2)point);

        return AdvanceToNextPoint();
    }

    /// <summary>
    /// Sets the next target position based on the path if available
    /// </summary>
    /// <returns>If the next position was available</returns>
    private bool AdvanceToNextPoint()
    {
        if (m_currentPath.Count > 0)
        {
            m_currentTarget = m_currentPath.Dequeue();
            if (m_detector.CanCharacterFitAt(m_currentTarget) == false)
            {
                m_currentPath.Clear();
                m_currentTarget = m_rb2d.position;
                return false;
            }

            return true;
        }

        return false;
    }
}