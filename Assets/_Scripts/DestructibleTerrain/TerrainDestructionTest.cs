
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Test class to check if we can destroy terrain
/// </summary>
public class TerrainDestructionTest : MonoBehaviour
{
    [SerializeField]
    private InputActionReference m_pointerInput, m_clickInput;

    [SerializeField]
    private DestructibleTerrain destructibleTerrain;
    
    private void OnEnable()
    {
        m_clickInput.action.performed += HandleClick;
    }

    /// <summary>
    /// Calculates position in world space and destroys the terrain at a given position
    /// </summary>
    /// <param name="obj"></param>
    private void HandleClick(InputAction.CallbackContext obj)
    {
        Vector2 screenPosition = m_pointerInput.action.ReadValue<Vector2>();
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);
        destructibleTerrain.RemoveTerrainAt(worldPosition, 1);
    }

    private void OnDisable()
    {
        m_clickInput.action.performed -= HandleClick;
    }
    
}
