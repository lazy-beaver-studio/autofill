using System;
using AutoFill.Runtime;
using UnityEditor;
using UnityEngine;

namespace AutoFill.Editor
{
    [CustomPropertyDrawer(typeof(AutoFillAttribute))]
    public class AutoFillDrawer : PropertyDrawer
    {
        public override void OnGUI(
            Rect position,
            SerializedProperty property,
            GUIContent label)
        {
            TryAutoFill(property);

            EditorGUI.PropertyField(position, property, label, true);
        }

        private static void TryAutoFill(SerializedProperty property)
        {
            // Only ObjectReference supported
            if (property.propertyType != SerializedPropertyType.ObjectReference)
                return;

            // Skip already assigned references
            if (property.objectReferenceValue != null)
                return;

            var fieldType = GetFieldType(property);

            if (fieldType == null)
                return;

            // Only ScriptableObjects
            if (!typeof(ScriptableObject).IsAssignableFrom(fieldType))
                return;

            var guids =
                AssetDatabase.FindAssets($"t:{fieldType.Name}");

            if (guids.Length == 0)
                return;

            var path =
                AssetDatabase.GUIDToAssetPath(guids[0]);

            UnityEngine.Object asset =
                AssetDatabase.LoadAssetAtPath(path, fieldType);

            if (asset == null)
                return;

            property.objectReferenceValue = asset;
            property.serializedObject.ApplyModifiedProperties();
        }

        private static Type GetFieldType(SerializedProperty property)
        {
            var parentType =
                property.serializedObject.targetObject.GetType();

            var field =
                parentType.GetField(
                    property.name,
                    System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.Public |
                    System.Reflection.BindingFlags.NonPublic);

            return field?.FieldType;
        }
    }
}