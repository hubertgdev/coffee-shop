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

        #endregion


        #region Public API

        /// <inheritdoc cref="_coffeesDisplay"/>
        public CoffeesDisplayConfigAsset CoffeesDisplay => _coffeesDisplay;

        #endregion

    }

}