using Cinemachine;
using UnityEngine;

namespace CinemachineShakeSystem
{
    public class CinemachineCameraShakeMB : MonoBehaviour
    {
        public static CinemachineCameraShakeMB Instance;

        private CinemachineVirtualCamera _cinemachineVirtualCamera;
        private CinemachineBasicMultiChannelPerlin _cinemachineBasicMultiChannelPerlin;

        private float _initialIntensity;
        private float _shakeTimer;
        private float _shakeFadingDelay;

        private void Awake()
        {
            Instance = this;

            _cinemachineVirtualCamera = GetComponent<CinemachineVirtualCamera>();
            _cinemachineBasicMultiChannelPerlin = _cinemachineVirtualCamera.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
        }

        private void Update()
        {
            if (_shakeTimer <= 0) { return; }
            _shakeTimer -= Time.deltaTime;

            float stage = 1 - (_shakeTimer / _shakeFadingDelay);
            float intensity = Mathf.Lerp(_initialIntensity, 0.0f, stage);
            _cinemachineBasicMultiChannelPerlin.m_AmplitudeGain = intensity;
        }

        public void ShakeCamera(float initialIntensity, float fadingDelay)
        {
            _initialIntensity = initialIntensity;
            _shakeFadingDelay = fadingDelay;
            _shakeTimer = fadingDelay;
        }
    }
}