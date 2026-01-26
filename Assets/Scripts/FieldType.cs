using UnityEngine;

[CreateAssetMenu(fileName = "FieldType_", menuName = "Field Object/FieldType")]
public class FieldType : ScriptableObject
{
    public FieldTypeEnum fieldTypeEnum;
    public Sprite fieldSprite;
}
