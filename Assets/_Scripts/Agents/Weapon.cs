using System;
using UnityEngine;

/// <summary>
/// Class representing a weapon that can fire a projectile. It requires refactoring
/// to make it more univeral for different types of projectiles
/// </summary>
public class Weapon : MonoBehaviour
{
    [SerializeField] 
    private Transform m_muzzle;
    [SerializeField] 
    private GameObject m_projectilePrefab, m_crosshair;
    [SerializeField] 
    private GameObject m_playerSprite;
    
    /// <summary>
    /// The angle from the morizontal direction that the weapon can be aimed
    /// 90 means it can go 180 degrees between up and down direction 
    /// </summary>
    [SerializeField, Range(0, 90)]
    private float m_maxAimAngle = 90f;

    /// <summary>
    /// Weapon rotation speed in degrees per sec
    /// </summary>
    [SerializeField]
    private float m_aimSpeed = 180f; 

    private float m_currentAimAngle = 0f;
    
    /// <summary>
    /// The max power that the projectile can be shot with.
    /// When we hold the shoot button it charges the shoot between 0-1
    /// </summary>
    [SerializeField]
    private float m_maxPower = 4;
    
    /// <summary>
    /// We pass this reference to each projectile that we create
    /// </summary>
    [SerializeField]
    private DestructableTerrain m_destructibleTerrain;
    
    /// <summary>
    /// Weapon receives shooting input and controls the power indicator
    /// </summary>
    [SerializeField]
    private PowerIndicator m_powerIndicator;
    private bool m_showingPowerIndicator = false;
    
    [SerializeField]
    private AudioSource m_audioSource;
    [SerializeField]
    private AudioClip m_powerSound, m_shootSound;
    
    /// <summary>
    /// For the camera to follow projectile we need to pass the projectile reference
    /// to the TurnManager
    /// </summary>
    private TurnManager m_turnManager;
    
    /// <summary>
    /// To access shooters collider I am getting the Health collider but it could be the
    /// RigidBody2D reference or a GameObject.
    /// </summary>
    [SerializeField]
    private Collider2D m_agentHealthCollider;
    
    private void Awake()
    {
        m_destructibleTerrain = FindAnyObjectByType<DestructableTerrain>();
        m_turnManager = FindAnyObjectByType<TurnManager>();
    }

    /// <summary>
    /// Aims the weapon when we press up and down arrows
    /// </summary>
    /// <param name="inputY"></param>
    public void Aim(int inputY)
    {
        if (inputY == 0)
            return;
        
        // Get target angle from input
        float targetAngle = inputY switch
        {
            > 0 => m_maxAimAngle,
            < 0 => -m_maxAimAngle,
            _ => 0f
        };

        // Calculate the new rotation using aimSpeed for smooth movement
        m_currentAimAngle = Mathf.MoveTowardsAngle(
            m_currentAimAngle,
            targetAngle,
            m_aimSpeed * Time.deltaTime
        );

        m_currentAimAngle = Mathf.Clamp(m_currentAimAngle, -89, 89);

        // Apply rotation (Z axis only)
        transform.localEulerAngles = new Vector3(0f, 0f, m_currentAimAngle);
    }

    public void Fire(float power01)
    {
        m_audioSource.Pause();
        
        // Prepare the projectile
        Projectile projectile = Instantiate(m_projectilePrefab,
                m_muzzle.transform.position, transform.rotation).GetComponent<Projectile>();
        projectile.GetShooterColliders(m_agentHealthCollider.attachedRigidbody);
        projectile.DestructibleTerrain = m_destructibleTerrain;
        
        // Take into account if player is flipped
        Vector2 direction = transform.right;
        if (m_playerSprite.transform.localScale.x < 0)
        {
            Vector3 projectileLocalScale = projectile.transform.localScale;
            projectileLocalScale.x =-Mathf.Abs(projectileLocalScale.x);
            projectile.transform.localScale = projectileLocalScale;
            direction *= -1;
        }

        //It assigns its method to projectile event so it must go first
        m_turnManager.TurnFinished(projectile);
        
        //Shoot projectile unless there is an obstacle very close to the character
        if (projectile.CheckForCloseHit(transform.position, direction) == false)
        {
            projectile.Fire(direction*power01*m_maxPower);
        }
        
        m_audioSource.clip = m_shootSound;
        m_audioSource.Play();
        

    }
    
    // Power indicator logic
    public void ResetPowerIndicator()
    {
        m_showingPowerIndicator = false;
        m_powerIndicator.ResetMask();
    }

    public void UpdatePowerIndicator(float power)
    {
        if (m_showingPowerIndicator == false)
        {
            m_showingPowerIndicator = true;
            m_audioSource.clip = m_powerSound;
            m_audioSource.Play();
        }
        m_powerIndicator.UpdateMask(power);
    }
    
    private void OnDrawGizmos()
    {
        if (Application.isPlaying)
        {
            Vector2 direction = transform.right;
            if (m_playerSprite.transform.localScale.x < 0)
            {
                direction *= -1;
            }
            Gizmos.DrawRay(transform.position, direction);
        }
    }

    public void ToggleCrosshair(bool b)
    {
        m_crosshair.SetActive(b);
    }
}
