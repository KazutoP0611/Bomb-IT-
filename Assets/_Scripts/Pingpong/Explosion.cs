using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] private GameObject explosionEffect;

    [SerializeField, Min(0.5f)] private float explosionRadius = 1.0f;

    public float ExplosionRadius => explosionRadius;
}
