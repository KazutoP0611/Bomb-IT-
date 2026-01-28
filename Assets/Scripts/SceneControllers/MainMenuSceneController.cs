using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuSceneController : MonoBehaviour
{
    private FadeUI fadeUI;

    private Coroutine changeSceneCoroutine;

    private void Awake()
    {
        fadeUI = FindFirstObjectByType<FadeUI>();
    }

    public void GotoGameScene()
    {
        StartFadeCoroutine(() =>
        {
            SceneManager.LoadScene("Scene_Gameplay");
        });
    }

    public void QuitGame()
    {
        StartFadeCoroutine(() =>
        {
            Application.Quit();
        });
    }

    private void StartFadeCoroutine(Action afterFadeEvent)
    {
        if (changeSceneCoroutine != null)
            StopCoroutine(changeSceneCoroutine);

        changeSceneCoroutine = StartCoroutine(DoFadeCo(afterFadeEvent));
    }

    IEnumerator DoFadeCo(Action afterFadeEvent)
    {
        fadeUI.FadeIn();

        yield return fadeUI.fadeCoroutine;
        afterFadeEvent?.Invoke();
    }

    public void SelectedMap(int mapIndex)
    {
        GameManager.instance.SetFieldSprite(mapIndex);
    }
}
