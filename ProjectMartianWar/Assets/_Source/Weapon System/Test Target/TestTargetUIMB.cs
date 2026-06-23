using UnityEngine;
using UnityEngine.UI;

namespace WeaponSystem.TestTarget
{
    public class TestTargetUIMB : MonoBehaviour
    {
        [SerializeField] private TestTargetMB testTarget;

        [Header("Health Bar")]
        [SerializeField] private Image healthBarImage;

        private void Start()
        {
            testTarget.OnHealthPointsChanged += DisplayHealthPointsChange;
            testTarget.OnDeath += DisplayDeath;
            testTarget.OnRevival += DisplayRevival;
            DisplayHealthPoints();
        }

        private void DisplayHealthPointsChange(int healthPointsChange)
        {
            DisplayHealthPoints();
        }

        private void DisplayHealthPoints()
        {
            healthBarImage.fillAmount = (float)testTarget.HealthPoints / testTarget.MaxHealthPoints;
        }

        private void DisplayDeath()
        {
            healthBarImage.enabled = false;
        }

        private void DisplayRevival()
        {
            healthBarImage.enabled = true;
            DisplayHealthPoints();
        }
    }
}