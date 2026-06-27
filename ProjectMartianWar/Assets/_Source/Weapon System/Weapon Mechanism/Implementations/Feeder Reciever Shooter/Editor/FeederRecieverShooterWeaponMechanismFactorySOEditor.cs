using UnityEditor;
using UnityEngine;
using WeaponSystem.WeaponMechanism;
using WeaponSystem.WeaponMechanism.Implementations;

[CustomEditor(typeof(FeederReceiverShooterWeaponMechanismFactorySO), true)]
public class FeederRecieverShooterWeaponMechanismFactorySOEditor : Editor
{
    const float _spaceWidth = CustomInspectorGeneralConfiguration.SpaceWidth;

    private SerializedProperty _receiverFactory;
    private SerializedProperty _shooterFactory;
    private SerializedProperty _feederFactory;

    private Object _receiverFactoryObject;
    private Editor _receiverFactoryEditor;
    private Object _shooterFactoryObject;
    private Editor _shooterFactoryEditor;
    private Object _feederFactoryObject;
    private Editor _feederFactoryEditor;

    private bool _isRecieverInspectorShown = false;
    private bool _isShooterInspectorShown = false;
    private bool _isFeederInspectorShown = false;

    private void OnEnable()
    {
        _receiverFactory = serializedObject.FindProperty("receiverFactory");
        _shooterFactory = serializedObject.FindProperty("shooterFactory");
        _feederFactory = serializedObject.FindProperty("feederFactory");

        CreateReceiverFactoryEditor(_receiverFactory.objectReferenceValue);
        CreateShooterFactoryEditor(_shooterFactory.objectReferenceValue);
        CreateFeederFactoryEditor(_feederFactory.objectReferenceValue);

        void CreateReceiverFactoryEditor(Object receiverFactoryObject)
        {
            CreateObjectEditor(ref _receiverFactoryObject, ref _receiverFactoryEditor, receiverFactoryObject);
        }

        void CreateShooterFactoryEditor(Object shooterFactoryObject)
        {
            CreateObjectEditor(ref _shooterFactoryObject, ref _shooterFactoryEditor, shooterFactoryObject);
        }

        void CreateFeederFactoryEditor(Object feederFactoryObject)
        {
            CreateObjectEditor(ref _feederFactoryObject, ref _feederFactoryEditor, feederFactoryObject);
        }
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(_receiverFactory);
        _isRecieverInspectorShown = EditorGUILayout.BeginFoldoutHeaderGroup(_isRecieverInspectorShown, "Inspector");
        EditorGUILayout.EndFoldoutHeaderGroup();
        if (_isRecieverInspectorShown)
        {
            DrawReceiverFactoryInspector();
        }

        EditorGUILayout.Space(_spaceWidth);

        EditorGUILayout.PropertyField(_shooterFactory);
        _isShooterInspectorShown = EditorGUILayout.BeginFoldoutHeaderGroup(_isShooterInspectorShown, "Inspector");
        EditorGUILayout.EndFoldoutHeaderGroup();
        if (_isShooterInspectorShown)
        {
            DrawShooterFactoryInspector();
        }

        EditorGUILayout.Space(_spaceWidth);

        EditorGUILayout.PropertyField(_feederFactory);
        _isFeederInspectorShown = EditorGUILayout.BeginFoldoutHeaderGroup(_isFeederInspectorShown, "Inspector");
        EditorGUILayout.EndFoldoutHeaderGroup();
        if (_isFeederInspectorShown)
        {
            DrawFeederFactoryInspector();
        }

        serializedObject.ApplyModifiedProperties();

        void DrawReceiverFactoryInspector()
        {
            DrawPropertyInspector(_receiverFactory, ref _receiverFactoryObject, ref _receiverFactoryEditor);
        }

        void DrawShooterFactoryInspector()
        {
            DrawPropertyInspector(_shooterFactory, ref _shooterFactoryObject, ref _shooterFactoryEditor);
        }

        void DrawFeederFactoryInspector()
        {
            DrawPropertyInspector(_feederFactory, ref _feederFactoryObject, ref _feederFactoryEditor);
        }

        void DrawPropertyInspector(SerializedProperty property, ref Object objectReference, ref Editor editorReference)
        {
            InspectorHelper.DrawPropertyInspector(property, ref objectReference, ref editorReference);
        }
    }

    private void CreateObjectEditor(ref Object objectReference, ref Editor editorReference, Object currentObject)
    {
        InspectorHelper.CreateObjectEditor(ref objectReference, ref editorReference, currentObject);
    }
}