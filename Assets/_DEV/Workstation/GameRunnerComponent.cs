using UnityEngine;

namespace Game
{

    /// <summary>
    /// 
    /// </summary>
    [AddComponentMenu("Game/Game Runner (main runner)")]
    [RequireComponent(typeof(CoffeesDisplayRunnerComponent))]
    [RequireComponent(typeof(OrdersRunnerComponent))]
    public class GameRunnerComponent : RunnerComponent
    {

        #region Fields

        [SerializeField]
        private GameRefAsset _gameRef = null;

        [SerializeField]
        private CoffeesDisplayRunnerComponent _coffeeDisplayRunner = null;

        [SerializeField]
        private OrdersRunnerComponent _ordersRunner = null;

        /// <summary>
        /// The number of orders to fulfill before unlocking a new coffee in the display.
        /// </summary>
        private int _ordersBeforeUnlockCoffee = 0;

        #endregion


        #region Lifecycle

        /// <summary>
        /// Called when this component is loaded.
        /// </summary>
        private void Awake()
        {
            if (_coffeeDisplayRunner == null)
                _coffeeDisplayRunner = GetComponent<CoffeesDisplayRunnerComponent>();

            if (_ordersRunner == null)
                _ordersRunner = GetComponent<OrdersRunnerComponent>();
        }

        /// <summary>
        /// Called when this component is enabled.
        /// </summary>
        private void OnEnable()
        {
            _ordersRunner.OnFulfillOrder.AddListener(HandleOrderFulfilled);
        }

        /// <summary>
        /// Called when this component is disabled.
        /// </summary>
        private void OnDdisable()
        {
            _ordersRunner.OnFulfillOrder.RemoveListener(HandleOrderFulfilled);
        }

        /// <inheritdoc cref="RunnerComponent.OnRunStart"/>
        protected override void OnRunStart()
        {
            _coffeeDisplayRunner.IsRunning = true;
            _ordersRunner.IsRunning = true;

            _ordersBeforeUnlockCoffee = _gameRef.Config.CoffeesDisplay.CoffeeUnlockInterval;
            _ordersRunner.GenerateOrder(_coffeeDisplayRunner.Coffees);
        }

        /// <inheritdoc cref="RunnerComponent.OnRunStop"/>
        protected override void OnRunStop()
        {
            _coffeeDisplayRunner.IsRunning = false;
            _ordersRunner.IsRunning = false;
        }

        /// <summary>
        /// Called when this component changes.
        /// </summary>
        private void OnValidate()
        {
            Awake();
        }

        #endregion


        #region Private API

        /// <summary>
        /// 
        /// </summary>
        /// <param name="order"></param>
        private void HandleOrderFulfilled(Order order)
        {
            _ordersBeforeUnlockCoffee--;
            if (_ordersBeforeUnlockCoffee <= 0)
            {
                _coffeeDisplayRunner.UnlockCoffee();
                _ordersBeforeUnlockCoffee = _gameRef.Config.CoffeesDisplay.CoffeeUnlockInterval;
            }
        }

        #endregion

    }

}