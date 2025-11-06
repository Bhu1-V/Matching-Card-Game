#if UNITY_EDITOR

using UnityEngine;

public class ReadOnlyTextAreaAttribute : PropertyAttribute { }

[UnityEditor.CustomPropertyDrawer(typeof(ReadOnlyTextAreaAttribute))]
public class ReadOnlyDrawer : UnityEditor.PropertyDrawer {

    public override void OnGUI(Rect position, UnityEditor.SerializedProperty property, GUIContent label) {

        GUI.enabled = false;

        if(property.propertyType == UnityEditor.SerializedPropertyType.String) {

            Rect labelRect = new Rect(position.x, position.y, position.width, UnityEditor.EditorGUIUtility.singleLineHeight);
            UnityEditor.EditorGUI.LabelField(labelRect, label);

            Rect textRect = new Rect(position.x,
                                     position.y + UnityEditor.EditorGUIUtility.singleLineHeight + UnityEditor.EditorGUIUtility.standardVerticalSpacing,
                                     position.width,
                                     UnityEditor.EditorGUIUtility.singleLineHeight * 2);

            textRect = UnityEditor.EditorGUI.IndentedRect(textRect);

            UnityEditor.EditorGUI.TextArea(textRect, property.stringValue, UnityEditor.EditorStyles.textArea);

        } else {
            UnityEditor.EditorGUI.PropertyField(position, property, label, true);
        }

        GUI.enabled = true;
    }

    public override float GetPropertyHeight(UnityEditor.SerializedProperty property, GUIContent label) {

        if(property.propertyType == UnityEditor.SerializedPropertyType.String) {
            return (UnityEditor.EditorGUIUtility.singleLineHeight * 3) + (UnityEditor.EditorGUIUtility.standardVerticalSpacing * 2);
        }

        return UnityEditor.EditorGUI.GetPropertyHeight(property, label, true);
    }
}
#endif