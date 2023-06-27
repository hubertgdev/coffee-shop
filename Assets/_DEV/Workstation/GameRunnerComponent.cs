using SideXP.Broadcaster;

using System.Collections.Generic;

using UnityEngine;

namespace Game
{

    /// <summary>
    /// 
    /// </summary>
    [AddComponentMenu("Game/Game Runner (main runner)")]
    [RequireComponent(typeof(CoffeesDisplayRunnerComponent))]
    [RequireComponent(typeof(OrdersRunnerComponent))]
    [RequireComponent(typeof(MixRunnerComponent))]
    public class GameRunnerComponent : RunnerComponent
    {

        #region Fields

        [SerializeField]
        private GameRefAsset _gameRef = null;

        [SerializeField]
        private CoffeesDisplayRunnerComponent _coffeeDisplayRunner = null;

        [SerializeField]
        private OrdersRunnerComponent _ordersRunner = null;

        [SerializeField]
        private MixRunnerComponent _mixRunner = null;

        [Header("Emitted Events")]

        [SerializeField]
        private FloatChannelAsset _onSatisfactionChange = null;

        /// <summary>
        /// The number of orders to fulfill before unlocking a new coffee in the display.
        /// </summary>
        private int _ordersBeforeUnlockCoffee = 0;

        /// <summary>
        /// The current satisfaction amount.
        /// </summary>
        private float _satisfaction = 0f;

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

            if (_mixRunner == null)
                _mixRunner = GetComponent<MixRunnerComponent>();
        }

        /// <summary>
        /// Called when this component is enabled.
        /// </summary>
        private void OnEnable()
        {
            _ordersRunner.OnFulfillOrder.AddListener(HandleOrderFulfilled);
            _coffeeDisplayRunner.OnSelectCoffee.AddListener(HandleSelectCoffee);
            _mixRunner.OnFlushMix.AddListener(HandleFlushMix);
        }

        /// <summary>
        /// Called when this component is disabled.
        /// </summary>
        private void OnDisable()
        {
            _ordersRunner.OnFulfillOrder.RemoveListener(HandleOrderFulfilled);
            _coffeeDisplayRunner.OnSelectCoffee.RemoveListener(HandleSelectCoffee);
            _mixRunner.OnFlushMix.AddListener(HandleFlushMix);
        }

        /// <inheritdoc cref="RunnerComponent.OnRunStart"/>
        protected override void OnRunStart()
        {
            _coffeeDisplayRunner.IsRunning = true;
            _ordersRunner.IsRunning = true;
            _mixRunner.IsRunning = true;

            _satisfaction = Mathf.Clamp01(_gameRef.Config.SatisfactionOnStartup);
            _onSatisfactionChange.Invoke(_satisfaction);
            _ordersBeforeUnlockCoffee = _gameRef.Config.CoffeesDisplay.CoffeeUnlockInterval;
            _ordersRunner.GenerateOrder(_coffeeDisplayRunner.Coffees);
        }

        /// <inheritdoc cref="RunnerComponent.OnRunStop"/>
        protected override void OnRunStop()
        {
            _coffeeDisplayRunner.IsRunning = false;
            _ordersRunner.IsRunning = false;
            _mixRunner.IsRunning = false;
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="coffeeInfo"></param>
        private void HandleSelectCoffee(CoffeeDisplayEventInfo coffeeInfo)
        {
            _mixRunner.SelectedCoffee = coffeeInfo.coffee;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mix"></param>
        private void HandleFlushMix(MixItem[] mix)
        {
            if (mix.Length <= 0)
                return;

            List<OrderItem> orderItems = new List<OrderItem>(_ordersRunner.CurrentOrder.Items);
            float totalQuantityOffset = 0f;
            float totalQuantity = 0f;

            foreach (MixItem mixItem in mix)
            {
                int orderItemIndex = orderItems.FindIndex(oi => oi.Coffee == mixItem.Coffee);
                totalQuantity += mixItem.Quantity;

                // Skip if the current mix item was not ordered
                if (orderItemIndex < 0)
                    continue;

                totalQuantityOffset += mixItem.Quantity - orderItems[orderItemIndex].Measures * _gameRef.Config.Orders.MeasureQuantity;
                orderItems.RemoveAt(orderItemIndex);
            }

            // If there's not enough quantity, consider the mix as discarded
            if (totalQuantity <= _gameRef.Config.Mix.MinQuantity)
                return;

            // If one or more ordered items are missing in the current mix, or if the order has an offset way too low
            if (orderItems.Count > 0 || totalQuantityOffset < -_gameRef.Config.Orders.MaxQuantityMalus)
            {
                _satisfaction = Mathf.Clamp01(_satisfaction - _ordersRunner.CurrentOrder.Difficulty.satisfactionMalus);
                Debug.Log("Player receives a malus because of an invalid order");
                _onSatisfactionChange.Invoke(_satisfaction);
                _ordersRunner.CompleteOrder(false);
                _ordersRunner.GenerateOrder(_coffeeDisplayRunner.Coffees);
                return;
            }

            float satisfactionGain = _ordersRunner.CurrentOrder.Difficulty.satisfaction;
            if (totalQuantityOffset >= 0)
            {
                if (totalQuantityOffset > _gameRef.Config.Orders.MinQuantityBonus)
                {
                    Debug.Log("Player receives a bonus because of an offset of " + totalQuantityOffset);
                    totalQuantityOffset -= _gameRef.Config.Orders.MinQuantityBonus;
                    satisfactionGain += _ordersRunner.CurrentOrder.Difficulty.satisfactionBonus * Mathf.Clamp01(totalQuantityOffset / (_gameRef.Config.Orders.MaxQuantityBonus - _gameRef.Config.Orders.MinQuantityBonus));
                }
                _ordersRunner.CompleteOrder(true);
            }
            else
            {
                totalQuantityOffset = Mathf.Abs(totalQuantityOffset);
                if (totalQuantityOffset > _gameRef.Config.Orders.MinQuantityMalus)
                {
                    Debug.Log("Player receives a malus because of an offset of " + totalQuantityOffset);
                    totalQuantityOffset -= _gameRef.Config.Orders.MinQuantityBonus;
                    satisfactionGain -= _ordersRunner.CurrentOrder.Difficulty.satisfactionMalus * Mathf.Clamp01(totalQuantityOffset / (_gameRef.Config.Orders.MaxQuantityMalus - _gameRef.Config.Orders.MinQuantityMalus));
                }
                _ordersRunner.CompleteOrder(true);
            }

            _satisfaction = Mathf.Clamp01(_satisfaction + satisfactionGain);
            _onSatisfactionChange.Invoke(_satisfaction);
            _ordersRunner.GenerateOrder(_coffeeDisplayRunner.Coffees);
        }

        #endregion

    }

}