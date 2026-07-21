using UnityEngine;
using UnityEngine.Events;

namespace NPCSystem
{
    public class ShotAlertZoneMB : MonoBehaviour
    {
        [SerializeField] private UnityEvent OnShotAlert;

        public void Alert()
        {
            Debug.Log("Shot alert");
            OnShotAlert.Invoke();
        }
    }
}