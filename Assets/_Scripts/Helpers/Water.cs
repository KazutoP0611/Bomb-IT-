using System;
using UnityEngine;

/// <summary>
/// Class that represents water - kills any agent or projectile that touches it
/// </summary>
public class Water : MonoBehaviour
{
    [SerializeField]
    private TurnManager m_turnManager;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other is null || other.gameObject is null)
            return;
        //There is a room to make this more abstract through a common interface
        Agent agentRef = other.attachedRigidbody.GetComponent<Agent>();
        if (agentRef != null)
        {
            m_turnManager.KillAgent(agentRef);
            return;
        }
        Projectile projectileRef = other.attachedRigidbody.GetComponent<Projectile>();
        if (projectileRef != null)
        {
            projectileRef.BlowUp();
            return;
        }
        Destroy(other.attachedRigidbody.gameObject);
    }
}
