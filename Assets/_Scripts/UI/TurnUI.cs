using UnityEngine;
using UnityEngine.UIElements;

public class TurnUI : MonoBehaviour
{
    [SerializeField]
    private UIDocument m_turnDocument;

    private Label m_turnTimer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_turnTimer = m_turnDocument.rootVisualElement.Q<Label>("TurnTimer");
    }

    public void SetTime(int time)
    {
        m_turnTimer.text = time.ToString();
    }
}
