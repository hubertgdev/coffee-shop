using UnityEngine;

namespace Game
{

    /// <summary>
    /// Represents a coffee grinded in a mix.
    /// </summary>
    [System.Serializable]
    public class MixItem
    {

        #region Delegates

        /// <summary>
        /// Called when the quantity of this mix item changes.
        /// </summary>
        /// <param name="quantity">The new quantity of this item.</param>
        public delegate void QuantityChangeDelegate(float quantity);
        
        #endregion


        #region Fields

        /// <inheritdoc cref="QuantityChangeDelegate"/>
        public event QuantityChangeDelegate OnQuantityChange;

        [SerializeField]
        private CoffeeAsset _coffee = null;

        [SerializeField]
        private float _quantity = 0f;

        #endregion


        #region Lifecycle

        /// <summary>
        /// 
        /// </summary>
        /// <param name="coffee"></param>
        public MixItem(CoffeeAsset coffee)
        {
            _coffee = coffee;
        }

        #endregion


        #region Public API

        /// <inheritdoc cref="_coffee"/>
        public CoffeeAsset Coffee => _coffee;

        /// <inheritdoc cref="_quantity"/>
        public float Quantity
        {
            get => _quantity;
            set
            {
                if (_quantity == value)
                    return;

                _quantity = value;
                OnQuantityChange?.Invoke(_quantity);
            }
        }

        #endregion

    }

}