using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(Vector2RangeAttribute))]
public class Vector2RangeDrawer : PropertyDrawer
{
    // TODO: UIElements variant for proper display in the UI builder.

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        // Attribute reference.
        Vector2RangeAttribute vector2RangeAttribute = attribute as Vector2RangeAttribute;


        // Draw labels
        Rect labelRect = new Rect(position.position, new Vector2(EditorGUIUtility.labelWidth, EditorGUIUtility.singleLineHeight));
        position =  EditorGUI.PrefixLabel(position, label);

        labelRect = new Rect(position.position, new Vector2(EditorGUIUtility.singleLineHeight, EditorGUIUtility.singleLineHeight));
        EditorGUI.LabelField(labelRect, "X");

        labelRect.y += EditorGUIUtility.singleLineHeight;
        EditorGUI.LabelField(labelRect, "Y");

        position.x += labelRect.width;
        position.width -= labelRect.width + 8f;
        position.height = EditorGUIUtility.singleLineHeight;

        // Draw the sliders
        if (property.propertyType == SerializedPropertyType.Vector2)
        {
            Vector2 newValue;

            EditorGUI.BeginChangeCheck();
            newValue.x = EditorGUI.Slider(position, GUIContent.none, property.vector2Value.x, vector2RangeAttribute.MinValueX, vector2RangeAttribute.MaxValueX);
            position.y += EditorGUIUtility.singleLineHeight;
            newValue.y = EditorGUI.Slider(position, GUIContent.none, property.vector2Value.y, vector2RangeAttribute.MinValueY, vector2RangeAttribute.MaxValueY);

            if (EditorGUI.EndChangeCheck())
            {
                // This clamping is probably redudant.
                newValue.x = Mathf.Clamp(newValue.x, vector2RangeAttribute.MinValueX, vector2RangeAttribute.MaxValueX);
                newValue.y = Mathf.Clamp(newValue.y, vector2RangeAttribute.MinValueY, vector2RangeAttribute.MaxValueY);
                property.vector2Value = newValue;
            }
        }
        else if (property.propertyType == SerializedPropertyType.Vector2Int)
        {
            Vector2Int newValue = new Vector2Int();

            EditorGUI.BeginChangeCheck();
            newValue.x = EditorGUI.IntSlider(position, property.vector2IntValue.x, (int)vector2RangeAttribute.MinValueX, (int)vector2RangeAttribute.MaxValueX);
            position.y += EditorGUIUtility.singleLineHeight;
            newValue.y = EditorGUI.IntSlider(position, property.vector2IntValue.y, (int)vector2RangeAttribute.MinValueY, (int)vector2RangeAttribute.MaxValueY);

            if (EditorGUI.EndChangeCheck())
            {
                // This clamping is probably redudant.
                newValue.x = Mathf.Clamp(newValue.x, (int)vector2RangeAttribute.MinValueX, (int)vector2RangeAttribute.MaxValueX);
                newValue.y = Mathf.Clamp(newValue.y, (int)vector2RangeAttribute.MinValueY, (int)vector2RangeAttribute.MaxValueY);
                property.vector2Value = newValue;
            }
        }
        else
        {
            EditorGUI.LabelField(position, label.text, "Vector2RangeAttribute is only useable with Vector2 types.");
        }
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return base.GetPropertyHeight(property, label) + EditorGUIUtility.singleLineHeight;
    }
}
