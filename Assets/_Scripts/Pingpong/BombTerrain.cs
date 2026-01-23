using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class BombTerrain : MonoBehaviour
{
    [SerializeField] private InputActionReference m_InputPointer, m_ClickInput;
    [SerializeField] private DestroyableTerrain m_DestroyableTerrain;
    [SerializeField] private Explosion explosion;

    private void OnEnable()
    {
        m_ClickInput.action.performed += HandleClick;
    }

    private void HandleClick(InputAction.CallbackContext context)
    {
        Vector2 mousePosition = m_InputPointer.action.ReadValue<Vector2>();
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);

        m_DestroyableTerrain.DestroyTerrainAtPoint(worldPosition, explosion.ExplosionRadius);
    }

    private void OnDisable()
    {
        m_ClickInput.action.performed -= HandleClick;
    }
}
