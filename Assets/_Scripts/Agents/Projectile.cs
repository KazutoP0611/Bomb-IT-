using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Class representing the rocket. It is a basic implementation since we want to eventually
/// have projectiles that behave differently so we would need to keep the Projectile
/// as abstract concept and create a Rocket as a specific implementation
/// </summary>
public class Projectile : MonoBehaviour
{
    private bool m_isActive = false;
    private Rigidbody2D m_rb2d;

    /// <summary>
    /// Projectiles collider
    /// </summary>
    [SerializeField]
    private Collider2D m_collider2D;
    
    //Here we define object that can be hit directlu
    [SerializeField]
    private ContactFilter2D m_hitContactFilter2D;
    
    //This is the mask defining object that can be affected by the hit (possibly duplication with the filter)
    [SerializeField]
    private LayerMask m_hitLayerMask;
    
    [SerializeField]
    private SpriteRenderer m_projectileSprite;
    
    [SerializeField]
    private float m_maxLifeTime = 10f;
    private float m_lifeTime = 0f;
    
    /// <summary>
    /// The rocket can affect objects around and creates a circular hole
    /// </summary>
    [SerializeField]
    private float m_radiusAOE = 1f;
    [SerializeField]
    private int m_damage = 10;
    //How much the explosion should push the objects
    [SerializeField, Min(1)]
    private float m_pushForce = 10f;
    
    /// <summary>
    /// Projectiles destroys the map
    /// </summary>
    public DestructableTerrain DestructibleTerrain { get; set; }
    
    [SerializeField]
    private AudioClip m_destructionSound;

    [SerializeField]
    private GameObject m_explosionEffectPrefab;

    public event Action<Projectile> OnProjectileDestroyed;
    public event Action<List<HealthHittable>> OnObjectsHit;
    
    /// <summary>
    /// When we shoot a projectile we need to check if there
    /// isn't an obstacle just in front of the player. For that we
    /// use a separate raycast.
    /// </summary>
    [SerializeField]
    private float m_closeHitRaycast = 0.03f;
    
    /// <summary>
    /// Colliders representing the shooter (to prevent immediatelly hitting the shooter)
    /// </summary>
    private List<Collider2D> m_shooterColliders = new();
    
    private void Awake()
    {
        m_rb2d = GetComponent<Rigidbody2D>();
        m_rb2d.bodyType = RigidbodyType2D.Dynamic;
        // Unnecessary since we use raycast in FixedUpdate
        // m_rb2d.collisionDetectionMode 
        //     = CollisionDetectionMode2D.Continuous;
    }

    //Helper method. We may want to cache the colliders in the Agent / weapon and pass them directly insted
    public void GetShooterColliders(Rigidbody2D rb2d)
    {
        rb2d.GetAttachedColliders(m_shooterColliders);
    }

    /// <summary>
    /// Shoots a raycast from the projectile spawn point in the shooting direction to detect if there
    /// is an obstacle in the shooting direction. 
    /// </summary>
    /// <param name="startPoint">weapon position </param>
    /// <param name="direction">shooting direction</param>
    /// <returns>Was there an obstacle really close</returns>
    public bool CheckForCloseHit(Vector3 startPoint, Vector3 direction)
    {
        RaycastHit2D[] closeHits = Physics2D.RaycastAll(
            startPoint,
            direction.normalized,m_closeHitRaycast,
            m_hitContactFilter2D.layerMask);
        foreach (var hit in closeHits)
        {
            if (hit.collider != null && m_shooterColliders.Contains(hit.collider) == false)
            {
                AffectHittableObjects(hit.point);
                DestructibleTerrain.RemoveTerrainAt(hit.point, m_radiusAOE);
                BlowUp();
                return true;
            }
        }
        return false;
    }
    
    
    public void Fire(Vector2 velocity)
    {
        m_rb2d.AddForce(velocity, ForceMode2D.Impulse);
    }

    //Rotates the projectile and makes it blow up after a time limit
    private void Update()
    {
        m_lifeTime += Time.deltaTime;
        if (m_lifeTime > m_maxLifeTime)
        {
            BlowUp();
        }
        if (m_rb2d.linearVelocity.sqrMagnitude > 0.001f)
        {
            float angle = Mathf.Atan2(m_rb2d.linearVelocity.y, m_rb2d.linearVelocity.x) * Mathf.Rad2Deg;
            if (transform.localScale.x < 0)
                angle += 180f;
            //rotates the projectile based on the trajectory
            m_projectileSprite.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
    }

    //Moves the projectile and checks if we
    //have hit anything by casting its collider
    private void FixedUpdate()
    {
        RaycastHit2D[] hits = new RaycastHit2D[2];
        m_collider2D.Cast(
            m_rb2d.linearVelocity.normalized,
            m_hitContactFilter2D,hits,
            m_rb2d.linearVelocity.magnitude
            *Time.fixedDeltaTime);
        
        foreach (var hit in hits)
        {
            if (hit.collider != null 
                && m_shooterColliders.Contains(hit.collider) == false)
            {
                AffectHittableObjects(hit.point);
                DestructibleTerrain.RemoveTerrainAt(hit.point, m_radiusAOE);
                BlowUp();
                return;
            }
        }
        
    }

    
    
    
    // private void OnCollisionEnter2D(Collision2D other)
    // {
    //     BlowUp();
    // }

    
    
    
    
    
    //Detects object in the area of the blst that should react to it
    private void AffectHittableObjects(Vector3 hitPoint)
    {
        RaycastHit2D[] hittableObjects =  Physics2D.CircleCastAll(hitPoint,m_radiusAOE+0.1f,Vector2.zero,0,m_hitLayerMask);
        foreach (RaycastHit2D hitTarget in hittableObjects)
        {
            TryPerformingHit(hitTarget, hitPoint);
        }
    }

    //Hit logic 
    private void TryPerformingHit(RaycastHit2D hitTarget, Vector3 hitPoint)
    {
        HealthHittable healthHittable = null;
        if (hitTarget.collider != null && (healthHittable = hitTarget.collider.GetComponent<HealthHittable>()) != null)
        {
            float distance = Vector2.Distance(hitTarget.point, hitPoint);
            //float powerModifier01 = Mathf.InverseLerp(0, m_radiusAOE, distance);
            float powerModifier01 = Mathf.Clamp01(1 - distance / m_radiusAOE);
            int adjustedDamage = Mathf.RoundToInt(m_damage * Mathf.Lerp(0.5f, 1, powerModifier01));
            HitData hitData = new HitData()
            {
                HitPoint = hitPoint,
                Damage = Mathf.Clamp(adjustedDamage,1,m_damage),
                Force = m_pushForce*Mathf.Lerp(0.5f, 1, powerModifier01)
            };
            healthHittable.GetHit(hitData);
        }
    }

    public void BlowUp()
    {
        OnProjectileDestroyed?.Invoke(this);
        Instantiate(m_explosionEffectPrefab, transform.position, Quaternion.identity);
        AudioSource.PlayClipAtPoint(m_destructionSound, transform.position,1);
        Destroy(gameObject);
    }
}
