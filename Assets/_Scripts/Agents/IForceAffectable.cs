using UnityEngine;

/// <summary>
/// An abstraction of an object that can be affects by an explosions 
/// </summary>
public interface IForceAffectable 
{
    void ApplyForce(Vector2 force);
}
