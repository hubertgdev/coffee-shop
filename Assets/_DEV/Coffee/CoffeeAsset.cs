using UnityEngine;

namespace Game
{

    /// <summary>
    /// 
    /// </summary>
    [CreateAssetMenu(fileName = "NewCoffeeAsset", menuName = "Game/Coffee")]
    public class CoffeeAsset : ScriptableObject
    {

        #region Fields

        [SerializeField]
        private string _customName = string.Empty;

        [SerializeField, TextArea(3, 8)]
        private string _description = string.Empty;

        [SerializeField]
        private Sprite _sprite = null;

        [SerializeField]
        [Tooltip("Used for debug purposes.")]
        private Color _color = Color.white;

        #endregion


        #region Public API

        /// <inheritdoc cref="_customName"/>
        public string Name => string.IsNullOrEmpty(_customName) ? name : _customName;

        /// <inheritdoc cref="_description"/>
        public string Description => _description;

        /// <inheritdoc cref="_sprite"/>
        public Sprite Sprite => _sprite;

        /// <inheritdoc cref="_color"/>
        public Color Color => _color;

        #endregion

    }

}