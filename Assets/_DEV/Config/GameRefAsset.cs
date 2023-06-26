using UnityEngine;

namespace Game
{

    /// <summary>
    /// Represents a main instance of the game.
    /// </summary>
    [CreateAssetMenu(fileName = "NewGameRefAsset", menuName = "Game/Game Ref")]
    public class GameRefAsset : ScriptableObject
    {

        #region Fields

        [SerializeField]
        private GameConfigAsset _config = null;

        [SerializeField]
        private GameInputsHandlerAsset _inputs = null;

        #endregion


        #region Public API

        /// <inheritdoc cref="_config"/>
        public GameConfigAsset Config => _config;

        /// <inheritdoc cref="_inputs"/>
        public GameInputsHandlerAsset Inputs
        {
            get
            {
                if (_inputs == null)
                    _inputs = CreateInstance<GameInputsHandlerAsset>();
                return _inputs;
            }
        }

        #endregion

    }

}