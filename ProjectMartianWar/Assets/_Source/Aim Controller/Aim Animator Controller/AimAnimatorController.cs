using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace AimController
{
    public class AimAnimatorController : IAimController
    {
        private readonly Rig _aimRig;
        private readonly float _aimTransitionSpeed;

        private bool _isAiming;

        public AimAnimatorController(Rig aimRig, float aimTransitionSpeed, MonoBehaviour monoBehaviour)
        {
            _aimRig = aimRig != null ? aimRig : throw new ArgumentNullException(nameof(aimRig));
            _aimTransitionSpeed = aimTransitionSpeed;

            monoBehaviour.StartCoroutine(Transitioning());
        }

        public void StartAiming()
        {
            _isAiming = true;
        }

        public void StopAiming()
        {
            _isAiming = false;
        }

        private IEnumerator Transitioning()
        {
            while (true)
            {
                if (_isAiming)
                    _aimRig.weight = Mathf.MoveTowards(_aimRig.weight, 1.0f, Time.deltaTime * _aimTransitionSpeed);
                else
                    _aimRig.weight = Mathf.MoveTowards(_aimRig.weight, 0.0f, Time.deltaTime * _aimTransitionSpeed);

                yield return null;
            }
        }
    }
}