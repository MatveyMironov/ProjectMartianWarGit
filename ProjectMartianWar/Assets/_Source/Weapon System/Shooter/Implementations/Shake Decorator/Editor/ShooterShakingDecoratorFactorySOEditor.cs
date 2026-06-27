using UnityEditor;
using WeaponSystem.Shooter.Implementations.ShakingDecorator;

[CustomEditor(typeof(ShooterShakingDecoratorFactorySO))]
public class ShooterShakingDecoratorFactorySOEditor : Editor
{
    private SerializedProperty _shooterFactory;
    private SerializedProperty _shakeAmplitude;
    private SerializedProperty _shakeFrequency;
    private SerializedProperty _shakeFadingDelay;

    const float _spaceWidth = CustomInspectorGeneralConfiguration.SpaceWidth;

    private void OnEnable()
    {
        _shooterFactory = serializedObject.FindProperty("shooterFactory");
        _shakeAmplitude = serializedObject.FindProperty("shakeAmplitude");
        _shakeFrequency = serializedObject.FindProperty("shakeFrequency");
        _shakeFadingDelay = serializedObject.FindProperty("shakeFadingDelay");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(_shooterFactory);
        CreateEditor(_shooterFactory.objectReferenceValue).OnInspectorGUI();

        EditorGUILayout.Space(_spaceWidth);

        EditorGUILayout.PropertyField(_shakeAmplitude);
        EditorGUILayout.PropertyField(_shakeFrequency);
        EditorGUILayout.PropertyField(_shakeFadingDelay);

        serializedObject.ApplyModifiedProperties();
    }
}