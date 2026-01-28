using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "FieldType_", menuName = "Field Object/FieldType")]
public class FieldTypeSO : ScriptableObject
{
    [SerializeField] private List<FieldData> fieldDatas = new();
}
