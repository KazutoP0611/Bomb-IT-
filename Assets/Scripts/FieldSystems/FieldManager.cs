using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct FieldData
{
    public FieldTypeEnum fieldType;
    public Sprite fieldMapSprite;
}

public class FieldManager : MonoBehaviour
{
    [SerializeField] private SpriteRenderer fieldRenderer;
    [SerializeField] private List<FieldData> listOfFieldData = new ();

    private Dictionary<int, FieldData> fieldDatas;

    private void Awake()
    {
        fieldDatas = new ();
        CreateMapDictionary();
    }

    private void CreateMapDictionary()
    {
        for (int i = 0; i < listOfFieldData.Count; i++)
        {
            if (fieldDatas.ContainsKey(i))
                continue;

            fieldDatas.Add(i, listOfFieldData[i]);
        }
    }

    private void Start()
    {
        int selectedMapIndex = GameManager.instance.GetSelectedMap;
        fieldRenderer.sprite = fieldDatas[selectedMapIndex].fieldMapSprite;
    }

    //public void SetFieldSprite(int selectedFieldType)
    //{
    //    fieldRenderer.sprite = fieldDatas[selectedFieldType].fieldMapSprite;
    //}
}
