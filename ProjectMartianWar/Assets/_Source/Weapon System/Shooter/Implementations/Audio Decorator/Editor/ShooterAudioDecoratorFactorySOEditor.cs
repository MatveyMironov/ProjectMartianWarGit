using UnityEditor;
using WeaponSystem.Shooter.Implementations.AudioDecorator;

[CustomEditor(typeof(ShooterAudioDecoratorFactorySO))]
public class ShooterAudioDecoratorFactorySOEditor : Editor
{
    private SerializedProperty _actualShooterFactory;
    private SerializedProperty _sourcePrefab;
    private SerializedProperty _clips;

    const float _spaceWidth = CustomInspectorGeneralConfiguration.SpaceWidth;

    private void OnEnable()
    {
        _actualShooterFactory = serializedObject.FindProperty("actualShooterFactory");
        _sourcePrefab = serializedObject.FindProperty("sourcePrefab");
        _clips = serializedObject.FindProperty("clips");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(_actualShooterFactory);
        CreateEditor(_actualShooterFactory.objectReferenceValue).OnInspectorGUI();
        EditorGUILayout.Space(_spaceWidth);

        EditorGUILayout.PropertyField(_sourcePrefab);
        EditorGUILayout.PropertyField(_clips);
        EditorGUILayout.Space(_spaceWidth);

        serializedObject.ApplyModifiedProperties();
    }
}