using UnityEngine;

namespace Game
{

    /// <summary>
    /// Represents an item required in an order.
    /// </summary>
    [System.Serializable]
    public class OrderItem
    {

        #region Fields

        [SerializeField]
        private CoffeeAsset _coffee = null;

        [SerializeField, Min(1)]
        private int _measures = 5;

        #endregion


        #region Lifecycle

        /// <summary>
        /// 
        /// </summary>
        /// <param name="coffee"></param>
        /// <param name="measures"></param>
        public OrderItem(CoffeeAsset coffee, int measures)
        {
            _coffee = coffee;
            _measures = measures;
        }

        #endregion


        #region Public API

        /// <inheritdoc cref="_coffee"/>
        public CoffeeAsset Coffee => _coffee;

        /// <inheritdoc cref="_measures"/>
        public int Measures => _measures;

        #endregion

    }

}