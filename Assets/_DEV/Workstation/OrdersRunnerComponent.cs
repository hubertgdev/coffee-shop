using SideXP.Broadcaster;

using System.Collections.Generic;

using UnityEngine;

namespace Game
{

    /// <summary>
    /// 
    /// </summary>
    [AddComponentMenu("Game/Orders Runner")]
    public class OrdersRunnerComponent : RunnerComponent
    {

        #region Fields

        private const int GENERATE_ORDER_MAX_ATTEMPTS = 10;

        [SerializeField]
        private GameRefAsset _gameRef = null;

        [Header("Emitted Events")]

        [SerializeField]
        private OrderChannelAsset _onSetOrder = null;

        [SerializeField]
        private OrderChannelAsset _onFulfillOrder = null;

        [SerializeField]
        private OrderChannelAsset _onFailOrder = null;

        [SerializeField]
        private IntChannelAsset _onGainOrderLevel = null;

        /// <summary>
        /// The current level for picking up order dificulty.
        /// </summary>
        private int _orderLevel = 0;

        /// <summary>
        /// The number of fulfilled orders since the last level gain.
        /// </summary>
        private int _fulfilledOrders = 0;

        /// <summary>
        /// The current order.
        /// </summary>
        private Order _order = null;

        #endregion


        #region Lifecycle

        /// <inheritdoc cref="RunnerComponent.OnRunStart"/>
        protected override void OnRunStart()
        {
            _orderLevel = _gameRef.Config.Orders.LevelOnStartup;
        }

        #endregion


        #region Public API

        /// <inheritdoc cref="_onFulfillOrder"/>
        public OrderChannelAsset OnFulfillOrder => _onFulfillOrder;

        /// <inheritdoc cref="_order"/>
        public Order CurrentOrder => _order;

        /// <summary>
        /// Marks the current order as completed.
        /// </summary>
        /// <param name="success">Was the order completed successfully?</param>
        /// <returns>Returns true if a current order exist, otherwise false.</returns>
        public bool CompleteOrder(bool success)
        {
            if (_order == null)
                return false;

            if (success)
            {
                _onFulfillOrder.Invoke(_order);

                _fulfilledOrders++;
                if (_fulfilledOrders >= _gameRef.Config.Orders.LevelIncreaseInterval && _orderLevel < _gameRef.Config.Orders.Difficulties.Length - 1)
                {
                    _orderLevel++;
                    _onGainOrderLevel.Invoke(_orderLevel);
                }
            }
            else
            {
                _onFailOrder.Invoke(_order);
            }

            _order = null;
            _onSetOrder.Invoke(_order);

            return true;
        }

        /// <summary>
        /// Generates a new order (if no one is active).
        /// </summary>
        /// <param name="availableCoffees">The available items for the order to generate.</param>
        /// <returns>Returns true if the order can be generated, otherwise false.</returns>
        public bool GenerateOrder(CoffeeAsset[] availableCoffees)
        {
            if (_order != null || availableCoffees.Length <= 0)
                return false;

            OrderDifficulty difficulty = default;
            for (int i = 0; i < GENERATE_ORDER_MAX_ATTEMPTS; i++)
            {
                int difficultyIndex = Random.Range(0, _orderLevel + 1);
                difficulty = _gameRef.Config.Orders.Difficulties[difficultyIndex];

                // Stop if there's enough items to set in the order
                if (availableCoffees.Length >= difficulty.itemsCount)
                {
                    break;
                }
            }

            List<CoffeeAsset> unselectedCoffees = new List<CoffeeAsset>(availableCoffees);
            List<(CoffeeAsset, int)> itemsMeasures = new List<(CoffeeAsset, int)>();
            int measures = 0;
            
            // Ensure there's at least one measure of each coffee
            for(int i = 0; i < Mathf.Min(availableCoffees.Length, difficulty.itemsCount); i++)
            {
                int randomCoffeeIndex = Random.Range(0, unselectedCoffees.Count);
                itemsMeasures.Add((unselectedCoffees[randomCoffeeIndex], 1));
                unselectedCoffees.RemoveAt(randomCoffeeIndex);
                measures++;
            }

            // Add measures to reach the expected amount for the picked difficulty
            for (int i = measures; i < difficulty.measures; i++)
            {
                int randomItemIndex = Random.Range(0, itemsMeasures.Count);
                (CoffeeAsset, int) im = itemsMeasures[randomItemIndex];
                im.Item2++;
                itemsMeasures[randomItemIndex] = im;
            }

            OrderItem[] orderItems = new OrderItem[itemsMeasures.Count];
            for (int i = 0; i < itemsMeasures.Count; i++)
                orderItems[i] = new OrderItem(itemsMeasures[i].Item1, itemsMeasures[i].Item2);

            _order = new Order(orderItems, difficulty);
            _onSetOrder.Invoke(_order);
            return true;
        }

        #endregion

    }

}