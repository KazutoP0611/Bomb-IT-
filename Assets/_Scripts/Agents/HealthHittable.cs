using System;
using UnityEngine;

public class HealthHittable : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D m_rigidbody;

    public event Action<HitData> OnGetHit;

    public void GetHit(HitData hitData)
    {
        Vector2 forceDirection = ((Vector2)transform.position - hitData.HitPoint).normalized;
        IForceAffectable forceAffectable = m_rigidbody.GetComponent<IForceAffectable>();
        if (forceAffectable != null)
        {
            forceAffectable.ApplyForce(forceDirection*hitData.Force);
        }
        else
        {
            m_rigidbody.AddForce(forceDirection * hitData.Force);
        }
        OnGetHit?.Invoke(hitData);
    }
}

public struct HitData
{
    public Vector2 HitPoint;
    public int Damage;
    public float Force;
}