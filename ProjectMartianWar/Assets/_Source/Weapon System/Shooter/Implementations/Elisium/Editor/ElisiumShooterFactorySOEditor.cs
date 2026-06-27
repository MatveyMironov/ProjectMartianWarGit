using UnityEditor;
using WeaponSystem.Shooter.Implementations.Elisium;

[CustomEditor(typeof(ElisiumShooterFactorySO))]
public class ElisiumShooterFactorySOEditor : Editor
{
    private SerializedProperty _projectileLauncher;
    private SerializedProperty _explosion;
    private SerializedProperty _explosionDistanceFromTarget;

    const float _spaceWidth = CustomInspectorGeneralConfiguration.SpaceWidth;

    private void OnEnable()
    {
        _projectileLauncher = serializedObject.FindProperty("projectileLauncher");
        _explosion = serializedObject.FindProperty("explosion");
        _explosionDistanceFromTarget = serializedObject.FindProperty("explosionDistanceFromTarget");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(_projectileLauncher);
        CreateEditor(_projectileLauncher.objectReferenceValue).OnInspectorGUI();
        EditorGUILayout.Space(_spaceWidth);

        EditorGUILayout.PropertyField(_explosion);
        CreateEditor(_explosion.objectReferenceValue).OnInspectorGUI();
        EditorGUILayout.Space(_spaceWidth);

        EditorGUILayout.PropertyField(_explosionDistanceFromTarget);
        EditorGUILayout.Space(_spaceWidth);

        serializedObject.ApplyModifiedProperties();
    }
}