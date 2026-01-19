
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Button = UnityEngine.UIElements.Button;

public class GameOverUI : MonoBehaviour
{
    [SerializeField]
    private UIDocument m_document;

    [SerializeField]
    private GameObject m_gameUI;
    
    private VisualElement m_background;
    private Button m_restartButton;
    private Label m_winnerText;

    private void Start()
    {
        m_restartButton = m_document.rootVisualElement.Q<Button>("RestartButton");
        m_winnerText = m_document.rootVisualElement.Q<Label>("GameOverText");
        m_background = m_document.rootVisualElement.Q<VisualElement>("Background");
        m_background.visible = false;
    }

    private void HandleRestart()
    {
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }

    public void ShowGameOver(string winnerName)
    {
        m_gameUI.SetActive(false);
        m_background.visible = true;
        m_restartButton.clickable.clicked += HandleRestart;
        m_winnerText.text = winnerName;
    }
}
