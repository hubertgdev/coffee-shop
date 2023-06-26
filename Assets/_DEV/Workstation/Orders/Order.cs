using System.Collections.Generic;

using UnityEngine;

namespace Game
{

    /// <summary>
    /// Represents an order for the player to fullfill.
    /// </summary>
    [System.Serializable]
    public class Order
    {

        #region Fields

        [SerializeField]
        private List<OrderItem> _items = new List<OrderItem>();

        #endregion


        #region Lifecycle

        /// <inheritdoc cref="Order"/>
        /// <param name="items"></param>
        public Order(IEnumerable<OrderItem> items)
        {
            _items.AddRange(items);
        }

        #endregion


        #region Public API

        /// <inheritdoc cref="_items"/>
        public OrderItem[] Items => _items.ToArray();

        /// <summary>
        /// The total quantity required for this order.
        /// </summary>
        public float TotalMeasures
        {
            get
            {
                int measures = 0;
                foreach (OrderItem item in _items)
                    measures += item.Measures;
                return measures;
            }
        }

        #endregion

    }

}