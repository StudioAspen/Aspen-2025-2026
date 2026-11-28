using UnityEngine;
using UnityEngine.UI;

namespace CharonsCorner.Runtime
{
    /// <summary>
    /// A setting that allows the user to reset all save data.
    /// When the toggle is checked and applied, it resets all progression flags and reloads the hub in title state.
    /// </summary>
    public class ResetSaveDataSetting : Setting
    {
        [SerializeField] private Toggle _resetToggle;

        private protected override string SaveKey => "ResetSaveData_Trigger";
        
        // This setting doesn't really have a persistent state in the usual sense, 
        // as applying it causes a game restart.
        private bool _currentValue = false;

        public override void Load()
        {
            // We always start with it unchecked
            _currentValue = false;
            if (_resetToggle != null)
            {
                _resetToggle.isOn = false;
            }
        }

        public override void Apply()
        {
            if (_resetToggle != null && _resetToggle.isOn)
            {
                // Reset the toggle visually before restarting (though scene will reload anyway)
                _resetToggle.isOn = false;
                _currentValue = false;

                Debug.Log("[ResetSaveDataSetting] Resetting all save data and restarting...");
                
                // Use the existing GameManager method which handles flag reset and scene switch
                GameManager.Instance.RestartGameFromScratch();
            }
        }

        public override void Discard()
        {
            if (_resetToggle != null)
            {
                _resetToggle.isOn = _currentValue;
            }
        }

        public override bool IsDirty()
        {
            return _resetToggle != null && _resetToggle.isOn != _currentValue;
        }
        
        private void OnEnable()
        {
            if (_resetToggle != null)
            {
                _resetToggle.isOn = _currentValue;
            }
        }
    }
}
