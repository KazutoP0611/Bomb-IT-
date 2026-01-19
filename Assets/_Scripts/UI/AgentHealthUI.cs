using System;
using UnityEngine;
using UnityEngine.UIElements;

public class AgentHealthUI : MonoBehaviour
{
    [SerializeField]
    private UIDocument m_agentUI;

    private VisualElement m_healthBar;

    private void Awake()
    {
        m_healthBar = m_agentUI.rootVisualElement.Q<VisualElement>("HealthBarFill");
    }

    public void SetHealth(float health01)
    {
        m_healthBar.style.scale = new StyleScale(new Vector2(Mathf.Clamp01(health01), 1));
    }
}
