using UnityEngine;

namespace Game
{

    /// <summary>
    /// 
    /// </summary>
    [CreateAssetMenu(fileName = "NewCoffeesDisplayConfigAsset", menuName = "Game/Config/Coffees Display")]
    public class CoffeesDisplayConfigAsset : ScriptableObject
    {

        #region Fields

        [SerializeField]
        [Tooltip("The number of orders to fulfill to unlock before unlocking a new coffee item.")]
        private int _coffeeUnlockInterval = 9;

        [SerializeField]
        private CoffeeAsset[] _coffeesAvailableOnStartup = null;

        [SerializeField]
        private CoffeeAsset[] _coffeesToUnlock = null;

        #endregion


        #region Public API

        /// <inheritdoc cref="_coffeeUnlockInterval"/>
        public int CoffeeUnlockInterval => _coffeeUnlockInterval;

        /// <inheritdoc cref="_coffeesAvailableOnStartup"/>
        public CoffeeAsset[] CoffeesAvailableOnStartup => _coffeesAvailableOnStartup;

        /// <inheritdoc cref="_coffeesToUnlock"/>
        public CoffeeAsset[] CoffeesToUnlock => _coffeesToUnlock;

        #endregion

    }

}