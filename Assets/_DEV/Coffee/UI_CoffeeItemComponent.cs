using UnityEngine;
using UnityEngine.UI;

using TMPro;

namespace Game
{

    /// <summary>
    /// 
    /// </summary>
    [AddComponentMenu("Game/Coffee/UI - Coffee Item")]
    public class UI_CoffeeItemComponent : MonoBehaviour
    {

        #region Fields

        [SerializeField]
        private CoffeeAsset _coffeeAsset = null;

        [SerializeField]
        private Image _icon = null;

        [SerializeField]
        private TMP_Text _label = null;

        [SerializeField]
        private Sprite _defaultIcon = null;

        #endregion


        #region Lifecycle

        /// <summary>
        /// Called when this component is loaded.
        /// </summary>
        private void Awake()
        {
            if (_icon == null)
                _icon = GetComponentInChildren<Image>();

            if (_label == null)
                _label = GetComponentInChildren<TMP_Text>();
        }

        /// <summary>
        /// Called the first time this component is enabled.
        /// </summary>
        private void Start()
        {
            Coffee = _coffeeAsset;
        }

        /// <summary>
        /// Called when this component changes.
        /// </summary>
        private void OnValidate()
        {
            Awake();
            Coffee = _coffeeAsset;
        }

        #endregion


        #region Public API

        /// <inheritdoc cref="_coffeeAsset"/>
        public CoffeeAsset Coffee
        {
            get => _coffeeAsset;
            set
            {
                _coffeeAsset = value;
                _icon.sprite = _coffeeAsset != null ? _coffeeAsset.Sprite : _defaultIcon;
                _label.text = _coffeeAsset != null ? _coffeeAsset.Name : string.Empty;
            }
        }

        #endregion

    }

}