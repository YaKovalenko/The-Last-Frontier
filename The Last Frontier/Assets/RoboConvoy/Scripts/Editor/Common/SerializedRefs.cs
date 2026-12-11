using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RoboConvoy.Editor
{
    internal static class SerializedRefs
    {
        public static void SetRefs(Object target, params (string field, Object value)[] refs)
        {
            var so = new SerializedObject(target);
            foreach (var (field, value) in refs) SetRef(so, target, field, value);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetArray(Object target, string field, params Object[] values) =>
            Edit(target, so => FillArray(so.FindProperty(field), values));

        public static void SetFloat(Object target, string field, float value) =>
            Edit(target, so => so.FindProperty(field).floatValue = value);

        public static void SetInt(Object target, string field, int value) =>
            Edit(target, so => so.FindProperty(field).intValue = value);

        public static void SetString(Object target, string field, string value) =>
            Edit(target, so => so.FindProperty(field).stringValue = value);

        public static void SetEnum(Object target, string field, int index) =>
            Edit(target, so => so.FindProperty(field).enumValueIndex = index);

        public static void SetVector2(Object target, string field, Vector2 value) =>
            Edit(target, so => so.FindProperty(field).vector2Value = value);

        public static void Edit(Object target, Action<SerializedObject> change)
        {
            var so = new SerializedObject(target);
            change(so);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void FillArray(SerializedProperty prop, Object[] values)
        {
            prop.arraySize = values.Length;
            for (var i = 0; i < values.Length; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }

        private static void SetRef(SerializedObject so, Object target, string field, Object value)
        {
            var prop = so.FindProperty(field);
            if (prop == null) Debug.LogError($"[RoboConvoy] {target.GetType().Name}.{field} not found");
            else prop.objectReferenceValue = value;
        }
    }
}
