using System;
using TMPro;

namespace WeaponSystem.Feeder.UI
{
    public class FeederUI : IFeederUI
    {
        private readonly TextMeshProUGUI _loadedAmmunitionText;

        public FeederUI(TextMeshProUGUI loadedAmmunitionText)
        {
            _loadedAmmunitionText = loadedAmmunitionText != null ? loadedAmmunitionText : throw new ArgumentNullException(nameof(loadedAmmunitionText));
        }

        private IFeederExposedData _displayedFeeder;

        public void DisplayFeeder(IFeederExposedData feeder)
        {
            _displayedFeeder = feeder ?? throw new ArgumentNullException(nameof(feeder));
            _displayedFeeder.OnLoadedAmmunitionCountChanged += DisplayLoadedAmmunitionCountChange;
            DisplayLoadedAmmunitionCount();
        }

        private void DisplayLoadedAmmunitionCountChange(int ammunitionChange)
        {
            DisplayLoadedAmmunitionCount();
        }

        private void DisplayLoadedAmmunitionCount()
        {
            if (_displayedFeeder == null)
                return;
            _loadedAmmunitionText.text = _displayedFeeder.LoadedAmmunitionCount.ToString();
        }
    }
}