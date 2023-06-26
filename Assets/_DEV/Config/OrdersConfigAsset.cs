using UnityEngine;

namespace Game
{

    /// <summary>
    /// Configuration related to orders module.
    /// </summary>
    [CreateAssetMenu(fileName = "NewOrdersConfigAsset", menuName = "Game/Config/Orders")]
    public class OrdersConfigAsset : ScriptableObject
    {

        #region Fields

        [Header("Quantities")]

        [SerializeField]
        [Tooltip("The value of 1 measure in the game.")]
        private float _measureQuantity = 50f;

        [SerializeField]
        [Tooltip("The minimum quantity to add on an order before generating more satisfaction.")]
        private float _minQuantityBonus = 10f;

        [SerializeField]
        [Tooltip("The maximum quantity to add on an order before generating the maximum satisfaction.")]
        private float _maxQuantityBonus = 50f;

        [SerializeField]
        [Tooltip("The minimum quantity to remove on an order before generating frustration.")]
        private float _minQuantityMalus = 10f;

        [SerializeField]
        [Tooltip("The maximum quantity to remove on an order to generate the maximum frustration.")]
        private float _maxQuantityMalus = 100f;

        [Header("Levels")]

        [SerializeField, Min(0)]
        private int _levelOnStartup = 0;

        [SerializeField]
        [Tooltip("The number of orders to fullfill before gaining a level.")]
        private int _levelIncreaseInterval = 6;

        [Space]

        [SerializeField]
        [Tooltip("The items must be ordered by ascending difficulty level.")]
        private OrderDifficulty[] _difficulties = { };

        #endregion


        #region Public API

        /// <inheritdoc cref="_measureQuantity"/>
        public float MeasureQuantity => _measureQuantity;

        /// <inheritdoc cref="_minQuantityBonus"/>
        public float MinQuantityBonus => _minQuantityBonus;

        /// <inheritdoc cref="_maxQuantityBonus"/>
        public float MaxQuantityBonus => _maxQuantityBonus;

        /// <inheritdoc cref="_minQuantityMalus"/>
        public float MinQuantityMalus => _minQuantityMalus;

        /// <inheritdoc cref="_maxQuantityMalus"/>
        public float MaxQuantityMalus => _maxQuantityMalus;

        /// <inheritdoc cref="_levelOnStartup"/>
        public int LevelOnStartup => _levelOnStartup;

        /// <inheritdoc cref="_levelIncreaseInterval"/>
        public int LevelIncreaseInterval => _levelIncreaseInterval;

        /// <inheritdoc cref="_difficulties"/>
        public OrderDifficulty[] Difficulties => _difficulties;

        #endregion

    }

}