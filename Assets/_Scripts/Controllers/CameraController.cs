using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Handles zoom in and out
/// </summary>
public class CameraController : MonoBehaviour
{
    [SerializeField]
    private float m_minOrthographicSize = 4, m_maxOrthographicSize = 13;
    [SerializeField]
    private float m_zoomSpeed = 2;

    private float m_cachedOrthographicSize;
    private CinemachineCamera m_gameCamera;

    private Coroutine m_zoomCoroutine;
    private void Awake()
    {
        m_gameCamera = FindFirstObjectByType<CinemachineCamera>();
    }

    public void HandleZoomInput(int input)
    {
        if(m_zoomCoroutine != null)
        {
            StopCoroutine(m_zoomCoroutine);
            m_zoomCoroutine = null;
        }
        float newValue = m_gameCamera.Lens.OrthographicSize + input*m_zoomSpeed*Time.deltaTime;
        m_gameCamera.Lens.OrthographicSize 
            = Mathf.Clamp(newValue, m_minOrthographicSize, m_maxOrthographicSize);
    }

    public void SetCameraFollowTarget(Transform target)
    {
        m_gameCamera.Follow = target;
    }

    public void ZoomOut(float delayTime)
    {
        m_cachedOrthographicSize = m_gameCamera.Lens.OrthographicSize;
        if(m_zoomCoroutine != null)
        {
            StopCoroutine(m_zoomCoroutine);
            m_zoomCoroutine = null;
        }
        m_zoomCoroutine = StartCoroutine(ZoomCoroutine(m_maxOrthographicSize, delayTime));
    }

    public void ZoomBackIn(float delayTime)
    {
        if(m_zoomCoroutine != null)
        {
            StopCoroutine(m_zoomCoroutine);
            m_zoomCoroutine = null;
        }
        m_zoomCoroutine = StartCoroutine(ZoomCoroutine(m_cachedOrthographicSize, delayTime));
    }

    private IEnumerator ZoomCoroutine(float targetOrthographicSize, float zoomDelay)
    {
        float tempTime = 0;
        float cachedCameraOrthographicSize = m_gameCamera.Lens.OrthographicSize;
        while (tempTime < zoomDelay)
        {
            tempTime += Time.deltaTime;
            float interpolationValue = Mathf.Clamp01(tempTime / zoomDelay);
            m_gameCamera.Lens.OrthographicSize = Mathf.Lerp(cachedCameraOrthographicSize, targetOrthographicSize,interpolationValue);
            yield return null;
        }

        m_gameCamera.Lens.OrthographicSize = targetOrthographicSize;
    }
}
