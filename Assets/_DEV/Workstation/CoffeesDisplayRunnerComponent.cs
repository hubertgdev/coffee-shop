using SideXP.Broadcaster;

using System.Collections.Generic;

using UnityEngine;

namespace Game
{

    /// <summary>
    /// 
    /// </summary>
    [AddComponentMenu("Game/Coffees Display Runner")]
    public class CoffeesDisplayRunnerComponent : RunnerComponent
    {

        #region Fields

        [SerializeField]
        private GameRefAsset _gameRef = null;

        [Header("Emitted Events")]

        [SerializeField]
        private CoffeeDisplayChannelAsset _onAddCoffee = null;

        [SerializeField]
        private CoffeeDisplayChannelAsset _onRemoveCoffee = null;

        [SerializeField]
        private CoffeeDisplayChannelAsset _onSelectCoffee = null;

        /// <summary>
        /// The list of all coffees available in the display.
        /// </summary>
        private List<CoffeeAsset> _coffeeAssets = new List<CoffeeAsset>();

        /// <summary>
        /// The list of all coffees to unlock.
        /// </summary>
        private Queue<CoffeeAsset> _coffeesToUnlock = new Queue<CoffeeAsset>();

        /// <summary>
        /// The index of the selected coffee in the display.
        /// </summary>
        private int _selectedCoffeeIndex = -1;

        #endregion


        #region Lifecycle

        /// <summary>
        /// Called the first time the component is enabled.
        /// </summary>
        protected override void Start()
        {
            base.Start();

            foreach (CoffeeAsset coffee in _gameRef.Config.CoffeesDisplay.CoffeesAvailableOnStartup)
                AddCoffee(coffee);

            foreach (CoffeeAsset coffee in _gameRef.Config.CoffeesDisplay.CoffeesToUnlock)
                _coffeesToUnlock.Enqueue(coffee);
        }

        /// <summary>
        /// Called when this component is enabled.
        /// </summary>
        private void OnEnable()
        {
            _gameRef.Inputs.OnClick += HandleClick;
        }

        /// <summary>
        /// Called when this component is disabled.
        /// </summary>
        private void OnDisable()
        {
            _gameRef.Inputs.OnClick += HandleClick;
        }

        /// <inheritdoc cref="RunnerComponent.OnRunStart"/>
        protected override void OnRunStart()
        {
            if (_selectedCoffeeIndex < 0 && _coffeeAssets.Count > 0)
                SelectedCoffeeIndex = 0;
        }

        #endregion


        #region Public API

        /// <inheritdoc cref="_coffeeAssets"/>
        public CoffeeAsset[] Coffees => _coffeeAssets.ToArray();

        /// <inheritdoc cref="_selectedCoffeeIndex"/>
        public int SelectedCoffeeIndex
        {
            get => _selectedCoffeeIndex;
            set
            {
                if (_selectedCoffeeIndex == value)
                    return;

                _selectedCoffeeIndex = value;
                _onSelectCoffee.Invoke(new CoffeeDisplayEventInfo(_coffeeAssets[_selectedCoffeeIndex], _selectedCoffeeIndex, true));
            }
        }

        /// <inheritdoc cref="_onSelectCoffee"/>
        public CoffeeDisplayChannelAsset OnSelectCoffee => _onSelectCoffee;

        /// <summary>
        /// Adds a coffee to the display.
        /// </summary>
        /// <param name="coffee">The coffee to add.</param>
        public void AddCoffee(CoffeeAsset coffee)
        {
            if (_coffeeAssets.Contains(coffee))
                return;

            int index = _coffeeAssets.Count;
            _coffeeAssets.Insert(index, coffee);
            _onAddCoffee.Invoke(new CoffeeDisplayEventInfo(coffee, index, true));
        }

        /// <summary>
        /// Unlock the next coffee.
        /// </summary>
        /// <returns>Returns true if there's still a coffee to unlock.</returns>
        public bool UnlockCoffee()
        {
            if (_coffeesToUnlock.Count <= 0)
                return false;

            AddCoffee(_coffeesToUnlock.Dequeue());
            return true;
        }

        /// <summary>
        /// Removes a coffee from the display.
        /// </summary>
        /// <param name="coffee">The coffee to remove.</param>
        public void RemoveCoffee(CoffeeAsset coffee)
        {
            int index = _coffeeAssets.IndexOf(coffee);
            if (index < 0)
                return;

            _coffeeAssets.RemoveAt(index);
            _onRemoveCoffee.Invoke(new CoffeeDisplayEventInfo(coffee, index, false));
        }

        #endregion


        #region Private API

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pressed"></param>
        private void HandleClick(bool pressed)
        {
            if (!IsRunning || !pressed)
                return;

            int index = _selectedCoffeeIndex + 1;
            if (index >= _coffeeAssets.Count)
                index = 0;

            SelectedCoffeeIndex = index;
        }

        #endregion

    }

}