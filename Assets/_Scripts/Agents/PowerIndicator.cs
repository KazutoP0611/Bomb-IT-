using System;
using UnityEngine;

/// <summary>
/// Helper class to control power indicator
/// </summary>
public class PowerIndicator : MonoBehaviour
{
    //We use mask to show or hide power indicator
    [SerializeField]
    private Transform m_mask;

    private void Awake()
    {
        ResetMask();
    }

    /// <summary>
    /// We use a Mask to cover the power indicator and we use scale to reveal it.
    /// Check out AgentDuck prefab and the WeaponParent object and its child objects
    /// </summary>
    /// <param name="power01"></param>
    public void UpdateMask(float power01)
    {
        m_mask.transform.localScale = new Vector3(power01, 1, 1);
    }

    public void ResetMask()
    {
        m_mask.transform.localScale = new Vector3(0, 1, 1);
    }
}
