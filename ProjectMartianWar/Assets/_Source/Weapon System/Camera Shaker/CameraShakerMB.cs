using System.Collections.Generic;
using UnityEngine;

public class CameraShakerMB : MonoBehaviour
{
    private readonly List<Shake> _shakes = new();

    private void Awake()
    {
        CameraShakerSingleton.Instance = this;
    }

    private void Update()
    {
        float combinedAppliedEulerX = 0.0f;

        for (int i = _shakes.Count - 1; i >= 0; i--)
        {
            Shake shake = _shakes[i];
            float amplitude = shake.Amplitude;

            float targetEulerX = shake.Direction ? amplitude : -amplitude;
            float frequency = shake.ShakeFrequency;
            float rotationSpeed = frequency * amplitude;
            float eulerXDelta = rotationSpeed * Time.deltaTime;
            float appliedEulerX = shake.AppliedEulerX;
            appliedEulerX = Mathf.MoveTowards(appliedEulerX, targetEulerX, eulerXDelta);
            if (appliedEulerX == targetEulerX) { shake.Direction = !shake.Direction; }
            shake.AppliedEulerX = appliedEulerX;
            combinedAppliedEulerX += appliedEulerX;

            float fadingDelay = shake.FadingDelay;
            float fadingDelta = Time.deltaTime / fadingDelay;
            amplitude = Mathf.MoveTowards(amplitude, 0, fadingDelta);
            shake.Amplitude = amplitude;
            if (amplitude == 0) { _shakes.RemoveAt(i); }
        }

        if (combinedAppliedEulerX == 0.0f) { return; }

        Quaternion localRotation = Quaternion.Euler(combinedAppliedEulerX, 0, 0);
        transform.localRotation = localRotation;
    }

    public void AddShake(float amplitude, float frequency, float fadingDelay)
    {
        _shakes.Add(new(amplitude, frequency, fadingDelay));
    }

    private class Shake
    {
        public float Amplitude;
        public float ShakeFrequency;
        public float FadingDelay;

        public Shake(float shakeAmplitude,
                     float shakeFrequency,
                     float shakeDelay)
        {
            Amplitude = shakeAmplitude;
            ShakeFrequency = shakeFrequency;
            FadingDelay = shakeDelay;
        }

        public float TargetEulerX;
        public float AppliedEulerX;
        public bool Direction;
    }
}