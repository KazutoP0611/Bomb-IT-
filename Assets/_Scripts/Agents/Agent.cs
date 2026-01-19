using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Class representing an Agent in our game. Right now its only player controller agent but we could
/// separate the Input logic and enable AI to control agents. Right now it is responsible for:
/// - getting input
/// - handling player state
/// - defining Agent specific data like Health
/// - handling MovementStopped which relates to the camera behavior
/// - shooting power logic
/// There is room for separating this logic into smaller classes.
/// </summary>
public class Agent : MonoBehaviour
{
    /// <summary>
    /// State pattern implemented as bool flags. Simpler to understand but less maintainable.
    /// </summary>
    [SerializeField]
    private InputActionReference m_movement, m_jump, m_shoot, m_aim, m_zoom;
    
    [SerializeField]
    private CharacterMovementPathfinding m_mover;

    [SerializeField] private Weapon m_weapon;

    //Shooting power indicator variables
    private float m_shootHoldTime = 0;
    
    [SerializeField]
    private float m_shootHoldMax = 3;
    private bool m_shootPressed = false;
    
    [SerializeField]
    private CameraController cameraController;

    // Health variables
    [SerializeField]
    private float m_maxHealth = 100;
    [SerializeField]
    private float m_health = 100f;
    [SerializeField]
    private AgentHealthUI m_healthUI;
    [SerializeField]
    private HealthHittable healthHittable;
    
    //Hit state related data
    private HitData m_hitData;
    private bool m_wasHit;

    public bool IsDead { get; private set; } = false;
    public event Action<Agent> OnDie;
    public event Action<Agent> OnStoppedMoving;
    public event Action<Agent> OnHit;
    public event Action OnShootAction;
    
    /// <summary>
    /// Here we connest / disconnect with the Input System
    /// </summary>
    private void OnEnable()
    {
        m_movement.action.Enable();
        m_jump.action.Enable();
        m_aim.action.Enable();
        m_shoot.action.Enable();
        m_zoom.action.Enable();
        m_jump.action.performed += HandleJump;
        m_shoot.action.started += HandleShootStarted;
        m_shoot.action.canceled += HandleShootReleased;
        m_weapon.ToggleCrosshair(true);
    }

    private void OnDisable()
    {
        m_movement.action.Disable();
        m_jump.action.Disable();
        m_aim.action.Disable();
        m_shoot.action.Disable();
        m_zoom.action.Disable();
        m_jump.action.performed -= HandleJump;
        m_shoot.action.started -= HandleShootStarted;
        m_shoot.action.canceled -= HandleShootReleased;
        m_weapon.ToggleCrosshair(false);
    }

    private void Awake()
    {
        healthHittable.OnGetHit += HandleHit;
        cameraController = FindAnyObjectByType<CameraController>();
        if (m_mover != null)
        {
            m_mover.OnMovementStopped += HandleMovementStopped;
            m_mover.OnMovementStopped += () => OnStoppedMoving?.Invoke(this);
        }
    }

    public void Start()
    {
        m_health = m_maxHealth;
        m_healthUI.SetHealth(Mathf.Clamp01(m_health/m_maxHealth));
    }

    /// <summary>
    /// Disables the agent and invokes its OnHit and OnDie events
    /// </summary>
    public void Die()
    {
        if (gameObject.activeSelf == false)
            return;
        gameObject.SetActive(false);
        m_health = 0;
        IsDead = true;
        //We call Hit event to get the hit sound played. It would be useful to rework this
        OnHit?.Invoke(this);
        OnDie?.Invoke(this);
    }

    /// <summary>
    /// Camera related logic that allows us to detect when all the affected characters
    /// have stopped moving after getting hit (to trigger next turn)
    /// </summary>
    private void HandleMovementStopped()
    {
        if (m_wasHit)
        {
            m_wasHit = false;
            m_health -= m_hitData.Damage;
            m_health = Mathf.Clamp(m_health, 0, m_maxHealth);
            m_healthUI.SetHealth(Mathf.Clamp01(m_health/m_maxHealth));
            if (m_health == 0)
            {
                OnDie?.Invoke(this);
            }
        }
    }

    private void HandleHit(HitData data)
    {
        OnHit?.Invoke(this);
        m_hitData = data;
        m_wasHit = true;
    }

    //Shooting power indicator logic
    private void HandleShootReleased(InputAction.CallbackContext obj)
    {
        if (m_shootPressed)
        {
            float power = Mathf.Clamp01(m_shootHoldTime / m_shootHoldMax);
            HandleFire(power);
        }
    }

    private void HandleFire(float power)
    {
        m_shootPressed = false;
        m_weapon.Fire(power);
        m_shootHoldTime = 0;
        m_weapon.ResetPowerIndicator();
    }

    private void HandleShootStarted(InputAction.CallbackContext obj)
    {
        if (m_mover.IsIdle())
        {
            m_shootPressed = true;
            OnShootAction?.Invoke();
        }
    }

    private void HandleJump(InputAction.CallbackContext context)
    {
        if (m_shootPressed)
            return;
        m_mover.Jump();
    }

    // Handles getting input and sending it to specific classes
    void Update()
    {
        Vector2 movementInput = m_movement.action.ReadValue<Vector2>();
        m_weapon.Aim(Mathf.RoundToInt(movementInput.y));
        float zoomInput = m_zoom.action.ReadValue<Vector2>().y;
        
        if(Mathf.Abs(zoomInput) > 0.1f)
        {
            cameraController.HandleZoomInput(zoomInput > 0 ? -1 : 1);
        }
        
        if (m_shootPressed)
        {
            m_shootHoldTime += Time.deltaTime;
            float power = Mathf.Clamp01(m_shootHoldTime / m_shootHoldMax);
            m_weapon.UpdatePowerIndicator(power);
            if (m_shootHoldTime > m_shootHoldMax)
            {
                HandleFire(power);
            }
        }
        else
        {
            m_mover.Move(movementInput);
        }
    }
}
