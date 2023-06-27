using UnityEngine;

namespace Game
{

    /// <summary>
    /// 
    /// </summary>
    [CreateAssetMenu(fileName = "NewGameConfigAsset", menuName = "Game/Config/Game Config (main config)", order = -1)]
    public class GameConfigAsset : ScriptableObject
    {

        #region Fields

        [SerializeField]
        private CoffeesDisplayConfigAsset _coffeesDisplay = null;

        [SerializeField]
        private OrdersConfigAsset _orders = null;

        [SerializeField]
        private MixConfigAsset _mix = null;

        [Space]

        [SerializeField, Range(0, 1)]
        private float _satisfactionOnStartup = 1f;

        #endregion


        #region Public API

        /// <inheritdoc cref="_coffeesDisplay"/>
        public CoffeesDisplayConfigAsset CoffeesDisplay => _coffeesDisplay;

        /// <inheritdoc cref="_orders"/>
        public OrdersConfigAsset Orders => _orders;

        /// <inheritdoc cref="_mix"/>
        public MixConfigAsset Mix => _mix;

        /// <inheritdoc cref="_satisfactionOnStartup"/>
        public float SatisfactionOnStartup => _satisfactionOnStartup;

        #endregion

    }

}