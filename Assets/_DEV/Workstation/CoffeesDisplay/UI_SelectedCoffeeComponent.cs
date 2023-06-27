using TMPro;

using UnityEngine;
using UnityEngine.UI;

namespace Game
{

    /// <summary>
    /// 
    /// </summary>
    [AddComponentMenu("Game/UI/UI - Selected Coffee")]
    public class UI_SelectedCoffeeComponent : MonoBehaviour
    {

        #region Fields

        [SerializeField]
        private CoffeeAsset _coffee = null;

        [SerializeField]
        private Sprite _defaultSprite = null;

        [Header("UI Components")]

        [SerializeField]
        private Image _sprite = null;

        [SerializeField]
        private TMP_Text _nameText = null;

        [SerializeField]
        private TMP_Text _descriptionText = null;

        [Header("Watched Events")]

        [SerializeField]
        private CoffeeDisplayChannelAsset _onSelectCoffee = null;

        #endregion


        #region Lifecycle

        private void OnEnable()
        {
            _onSelectCoffee.AddListener(HandleSelectCoffee);
        }

        private void OnDisable()
        {
            _onSelectCoffee.RemoveListener(HandleSelectCoffee);
        }

        private void OnValidate()
        {
            Coffee = _coffee;
        }

        #endregion


        #region Public API

        public CoffeeAsset Coffee
        {
            get => _coffee;
            set
            {
                _coffee = value;
                _sprite.sprite = _coffee != null ? _coffee.Sprite : _defaultSprite;
                _nameText.text = _coffee != null ? _coffee.Name : string.Empty;
                _descriptionText.text = _coffee != null ? _coffee.Description : string.Empty;
            }
        }

        #endregion


        #region Private API

        private void HandleSelectCoffee(CoffeeDisplayEventInfo coffeeDisplayInfo)
        {
            Coffee = coffeeDisplayInfo.coffee;
        }

        #endregion

    }

}