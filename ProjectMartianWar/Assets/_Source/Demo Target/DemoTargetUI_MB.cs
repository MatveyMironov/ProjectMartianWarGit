using UnityEngine;
using UnityEngine.UI;

namespace DemoTargetSystem
{
    public class DemoTargetUI_MB : MonoBehaviour
    {
        [SerializeField] private DemoTarget_MB demoTarget;

        [Header("Health Bar")]
        [SerializeField] private Image healthBarImage;

        private void Start()
        {
            demoTarget.OnHealthPointsChanged += DisplayHealthPointsChange;
            demoTarget.OnDeath += DisplayDeath;
            demoTarget.OnResurrection += DisplayResurrection;
            DisplayHealthPoints();
        }

        private void DisplayHealthPointsChange(int healthPointsChange)
        {
            DisplayHealthPoints();
        }

        private void DisplayHealthPoints()
        {
            healthBarImage.fillAmount = (float)demoTarget.HealthPoints / demoTarget.MaxHealthPoints;
        }

        private void DisplayDeath()
        {
            healthBarImage.enabled = false;
        }

        private void DisplayResurrection()
        {
            healthBarImage.enabled = true;
            DisplayHealthPoints();
        }
    }
}