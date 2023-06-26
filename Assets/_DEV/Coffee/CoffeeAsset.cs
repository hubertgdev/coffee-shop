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
        [Tooltip("Used to identify it in the mix module.")]
        private Color _backgroundColor = Color.white;

        [SerializeField]
        private Color _textColor = Color.white;

        [SerializeField]
        private float _mixAreaPosition = .5f;

        [SerializeField]
        private float _mixAreaSize = .25f;

        #endregion


        #region Public API

        /// <inheritdoc cref="_customName"/>
        public string Name => string.IsNullOrEmpty(_customName) ? name : _customName;

        /// <inheritdoc cref="_description"/>
        public string Description => _description;

        /// <inheritdoc cref="_sprite"/>
        public Sprite Sprite => _sprite;

        /// <inheritdoc cref="_backgroundColor"/>
        public Color BackgroundColor => _backgroundColor;

        /// <inheritdoc cref="_textColor"/>
        public Color TextColor => _textColor;

        /// <inheritdoc cref="_mixAreaPosition"/>
        public float MixAreaPosition => _mixAreaPosition;

        /// <inheritdoc cref="_mixAreaSize"/>
        public float MixAreaSize => _mixAreaSize;

        #endregion

    }

}