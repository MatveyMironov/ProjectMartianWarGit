using System.Runtime.Serialization;
using UnityEditor;
using UnityEngine;
using WeaponSystem.Weapon;

[CustomEditor(typeof(WeaponFactorySO))]
public class WeaponFactorySOEditor : Editor
{
    const float _spaceWidth = CustomInspectorGeneralConfiguration.SpaceWidth;

    private SerializedProperty _weaponMechanism;
    private SerializedProperty _animatorOverrideController;
    private SerializedProperty _weaponViewPrefab;
    private SerializedProperty _muzzlePosition;
    private SerializedProperty _leftHandTargetPosition;
    private SerializedProperty _leftHandTargetRotation;

    private Object _weaponMechanismObject;
    private Editor _weaponMechanismEditor;

    private bool _isMechanismInspectorShown = false;

    private void OnEnable()
    {
        _weaponMechanism = serializedObject.FindProperty("weaponMechanismFactory");
        _animatorOverrideController = serializedObject.FindProperty("weaponAnimatorOverrideController");
        _weaponViewPrefab = serializedObject.FindProperty("weaponViewPrefab");
        _muzzlePosition = serializedObject.FindProperty("muzzlePosition");
        _leftHandTargetPosition = serializedObject.FindProperty("leftHandTargetPosition");
        _leftHandTargetRotation = serializedObject.FindProperty("leftHandTargetRotation");

        CreateWeaponMechanismEditor(_weaponMechanism.objectReferenceValue);

        void CreateWeaponMechanismEditor(Object weaponMechanismObject)
        {
            InspectorHelper.CreateObjectEditor(ref _weaponMechanismObject, ref _weaponMechanismEditor, weaponMechanismObject);
        }
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(_weaponMechanism);
        _isMechanismInspectorShown = EditorGUILayout.BeginFoldoutHeaderGroup(_isMechanismInspectorShown, "Inspector");
        EditorGUILayout.EndFoldoutHeaderGroup();
        if (_isMechanismInspectorShown)
        {
            DrawWeaponMechanismInspector();
        }

        EditorGUILayout.Space(_spaceWidth);

        EditorGUILayout.PropertyField(_animatorOverrideController);
        EditorGUILayout.PropertyField(_weaponViewPrefab);
        EditorGUILayout.PropertyField(_muzzlePosition);

        EditorGUILayout.PropertyField(_leftHandTargetPosition);
        EditorGUILayout.PropertyField(_leftHandTargetRotation);

        serializedObject.ApplyModifiedProperties();

        void DrawWeaponMechanismInspector()
        {
            InspectorHelper.DrawPropertyInspector(_weaponMechanism, ref _weaponMechanismObject, ref _weaponMechanismEditor);
        }
    }
}