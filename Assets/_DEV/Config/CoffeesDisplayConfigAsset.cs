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
        private CoffeeAsset[] _coffeesAvailableOnStartup = null;

        #endregion


        #region Public API

        /// <inheritdoc cref="_coffeesAvailableOnStartup"/>
        public CoffeeAsset[] CoffeesAvailableOnStartup => _coffeesAvailableOnStartup;

        #endregion

    }

}