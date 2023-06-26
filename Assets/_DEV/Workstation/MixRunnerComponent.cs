using SideXP.Broadcaster;

using System.Collections.Generic;

using UnityEngine;

namespace Game
{

    /// <summary>
    /// 
    /// </summary>
    [AddComponentMenu("Game/Mix Runner")]
    public class MixRunnerComponent : RunnerComponent
    {

        #region Fields

        [SerializeField]
        private GameRefAsset _gameRef = null;

        [Header("Emitted Events")]

        [SerializeField]
        private MixItemChannelAsset _onAddMixItem = null;

        [SerializeField]
        private MixChannelAsset _onUpdateMix = null;

        [SerializeField]
        private MixChannelAsset _onFlushMix = null;

        /// <summary>
        /// The coffee currently selected.
        /// </summary>
        private CoffeeAsset _selectedCoffee = null;
        
        /// <summary>
        /// The current mix in the grinder.
        /// </summary>
        private List<MixItem> _mix = new List<MixItem>();

        #endregion


        #region Lifecycle

        /// <summary>
        /// Called when this component is enabled.
        /// </summary>
        private void OnEnable()
        {
            _gameRef.Inputs.OnDrawer += HandleDrawer;
            _gameRef.Inputs.OnGrind += HandleGrind;
        }

        /// <summary>
        /// Called when this component is disabled.
        /// </summary>
        private void OnDisable()
        {
            _gameRef.Inputs.OnDrawer += HandleDrawer;
            _gameRef.Inputs.OnGrind -= HandleGrind;
        }

        #endregion


        #region Public API

        /// <inheritdoc cref="_selectedCoffee"/>
        public CoffeeAsset SelectedCoffee
        {
            get => _selectedCoffee;
            set => _selectedCoffee = value;
        }

        /// <inheritdoc cref="_mix"/>
        public MixItem[] MixItems => _mix.ToArray();

        /// <inheritdoc cref="_onFlushMix"/>
        public MixChannelAsset OnFlushMix => _onFlushMix;

        #endregion


        #region Private API

        /// <summary>
        /// 
        /// </summary>
        /// <param name="open"></param>
        private void HandleDrawer(bool open)
        {
            if (!open)
                return;

            MixItem[] mix = _mix.ToArray();
            _mix.Clear();
            _onFlushMix.Invoke(mix);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="direction"></param>
        private void HandleGrind(int direction)
        {
            if (!IsRunning || _gameRef.Inputs.DrawerOpen || _selectedCoffee == null)
                return;

            // Ensure mix is not already full
            float quantityToAdd = _gameRef.Config.Mix.GrindSpeed * _gameRef.Config.Orders.MeasureQuantity;
            float quantity = 0f;
            foreach (MixItem i in _mix)
                quantity += i.Quantity;
            // Cancel if the mix is already full
            if (quantity + quantityToAdd >= _gameRef.Config.Mix.MaxQuantity)
                return;

            MixItem mixItem = _mix.Find(mi => mi.Coffee == _selectedCoffee);
            // Create mix item if it doesn't exist yet
            if (mixItem == null)
            {
                mixItem = new MixItem(_selectedCoffee);
                _mix.Add(mixItem);
                _onAddMixItem.Invoke(mixItem);
            }

            // Update mix item's quantity
            mixItem.Quantity += quantityToAdd;
            _onUpdateMix.Invoke(_mix.ToArray());
        }

        #endregion

    }

}