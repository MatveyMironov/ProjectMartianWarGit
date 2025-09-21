using TMPro;
using UnityEngine;

namespace WeaponSystem.Feeder.UI
{
    internal class FeederUI_MB : MonoBehaviour, IFeederUI
    {
        [SerializeField] private TextMeshProUGUI loadedAmmunitionText;

        private FeederUI _feederUIController;
        public FeederUI FeederUIController
        {
            get
            {
                _feederUIController ??= new(loadedAmmunitionText);
                return _feederUIController;
            }
        }

        public void DisplayFeeder(IFeederExposedData feeder) => FeederUIController.DisplayFeeder(feeder);
    }
}
