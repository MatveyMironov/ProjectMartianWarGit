using UnityEditor;
using UnityEngine;

public static class InspectorHelper
{
    public static void DrawPropertyInspector(SerializedProperty property, ref Object objectReference, ref Editor editorReference)
    {
        Object currentObject = property.objectReferenceValue;
        if (currentObject == null) { return; }

        if (currentObject != objectReference)
        {
            CreateObjectEditor(ref objectReference, ref editorReference, currentObject);
        }

        editorReference.OnInspectorGUI();
    }

    public static void CreateObjectEditor(ref Object objectReference, ref Editor editorReference, Object currentObject)
    {
        objectReference = currentObject;
        editorReference = Editor.CreateEditor(currentObject);
    }
}