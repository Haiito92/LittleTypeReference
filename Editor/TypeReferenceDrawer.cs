using UnityEditor;
using UnityEngine;

namespace HaiitoCorp.LittleTypeReference.Editor
{
    [CustomPropertyDrawer(typeof(TypeReference))]
    public class TypeReferenceDrawer : PropertyDrawer
    {
        //Get list of all type names (static so its just done once)
        //Use list to shop a popup selection
        //Keep index and set underlying type through name

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            base.OnGUI(position, property, label);

            EditorGUI.Popup(position, 0, TypeReferenceEditorUtility.ReferenceableTypeNames);
        }
    }
}
