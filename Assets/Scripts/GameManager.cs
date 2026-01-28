using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int GetSelectedMap => selectedMap;

    private int selectedMap = 0;

    private void Awake()
    {
        SetInstance();
    }

    private void SetInstance()
    {
        if (instance != null && instance != this)
            Destroy(gameObject);
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void SetFieldSprite(int selectedFieldType)
    {
        selectedMap = selectedFieldType;
        Debug.LogWarning($"Current Map : {selectedMap}");
    }
}
