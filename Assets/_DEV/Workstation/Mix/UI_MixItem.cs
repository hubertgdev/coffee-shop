using UnityEngine;
using UnityEngine.UI;

using TMPro;

namespace Game
{

    /// <summary>
    /// 
    /// </summary>
    [AddComponentMenu("Game/UI/UI - Mix Item")]
    public class UI_MixItem : MonoBehaviour
    {

        #region Fields

        [SerializeField]
        private CoffeeAsset _coffee = null;

        [SerializeField]
        private float _quantity = 0f;

        [Header("UI Components")]

        [SerializeField]
        private Image _background = null;

        [SerializeField]
        private Image _coffeeSprite = null;

        [SerializeField]
        private TMP_Text _nameText = null;

        [SerializeField]
        private TMP_Text _quantityText = null;

        #endregion


        #region Lifecyclex

        /// <summary>
        /// Called when this component changes.
        /// </summary>
        private void OnValidate()
        {
            Coffee = _coffee;
            Quantity = _quantity;
        }

        #endregion


        #region Public API

        public CoffeeAsset Coffee
        {
            get => _coffee;
            set
            {
                _coffee = value;
                _background.color = _coffee != null ? _coffee.BackgroundColor : Color.white;
                _coffeeSprite.sprite = _coffee != null ? _coffee.Sprite : null;
                _nameText.text = _coffee != null ? _coffee.Name : "Unknown";
                _nameText.color = _coffee != null ? _coffee.TextColor : Color.black;
                _quantityText.color = _nameText.color;
            }
        }

        public float Quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                _quantityText.text = $"{_quantity:F0}g";
            }
        }

        #endregion

    }

}