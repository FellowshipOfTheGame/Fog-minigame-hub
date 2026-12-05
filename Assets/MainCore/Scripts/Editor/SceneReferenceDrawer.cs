using UnityEditor;
using UnityEngine;

namespace FogHub.EditorTools
{
    /// <summary>Mostra <see cref="SceneReference"/> como um campo onde se arrasta a cena.</summary>
    [CustomPropertyDrawer(typeof(SceneReference))]
    public class SceneReferenceDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var guidProp = property.FindPropertyRelative(nameof(SceneReference.guid));
            var pathProp = property.FindPropertyRelative(nameof(SceneReference.path));

            string path = string.IsNullOrEmpty(guidProp.stringValue)
                ? pathProp.stringValue
                : AssetDatabase.GUIDToAssetPath(guidProp.stringValue);
            var current = string.IsNullOrEmpty(path) ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(path);

            EditorGUI.BeginProperty(position, label, property);
            EditorGUI.BeginChangeCheck();
            var picked = (SceneAsset)EditorGUI.ObjectField(position, label, current, typeof(SceneAsset), false);
            if (EditorGUI.EndChangeCheck())
            {
                string newPath = picked != null ? AssetDatabase.GetAssetPath(picked) : "";
                pathProp.stringValue = newPath;
                guidProp.stringValue = picked != null ? AssetDatabase.AssetPathToGUID(newPath) : "";
            }
            else if (current != null && pathProp.stringValue != path)
            {
                // A cena foi movida/renomeada: atualiza o caminho guardado.
                pathProp.stringValue = path;
            }
            EditorGUI.EndProperty();
        }
    }
}
