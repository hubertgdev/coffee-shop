using System.Collections.Generic;

using UnityEngine;

namespace Game
{

    /// <summary>
    /// 
    /// </summary>
    [AddComponentMenu("Game/UI/UI - Coffees Display")]
    public class UI_CoffeesDisplay : MonoBehaviour
    {

        #region Fields

        [SerializeField]
        private RectTransform _coffeesItemsContainer = null;

        [SerializeField]
        private RectTransform _displayContainer = null;

        [SerializeField]
        private RectTransform _selectionFrameTransform = null;

        [Header("Watched Events")]

        [SerializeField]
        private CoffeeDisplayChannelAsset _onAddCoffee = null;

        [SerializeField]
        private CoffeeDisplayChannelAsset _onRemoveCoffee = null;

        [SerializeField]
        private CoffeeDisplayChannelAsset _onSelectCoffee = null;

        private List<UI_CoffeeItemComponent> _coffeeItems = new List<UI_CoffeeItemComponent>();

        #endregion


        #region Lifecycle

        /// <summary>
        /// Called when this component is loaded.
        /// </summary>
        private void Awake()
        {
            if (_coffeesItemsContainer == null)
                _coffeesItemsContainer = GetComponent<RectTransform>();

            foreach (Transform child in _coffeesItemsContainer.transform)
            {
                if (child == _coffeesItemsContainer.transform)
                    continue;

                if (child.TryGetComponent(out UI_CoffeeItemComponent coffeeItem))
                {
                    _coffeeItems.Add(coffeeItem);
                    coffeeItem.Coffee = null;
                }
            }

            _selectionFrameTransform.gameObject.SetActive(false);
        }

        /// <summary>
        /// Called when this component is enabled.
        /// </summary>
        private void OnEnable()
        {
            _onAddCoffee.AddListener(HandleAddCoffee);
            _onRemoveCoffee.AddListener(HandleRemoveCoffee);
            _onSelectCoffee.AddListener(HandleSelectCoffee);
        }

        /// <summary>
        /// Called when this component is disabled.
        /// </summary>
        private void OnDisable()
        {
            _onAddCoffee.RemoveListener(HandleAddCoffee);
            _onRemoveCoffee.RemoveListener(HandleRemoveCoffee);
            _onSelectCoffee.RemoveListener(HandleSelectCoffee);
        }

        /// <summary>
        /// Called when this component changes.
        /// </summary>
        private void OnValidate()
        {
            if (_coffeesItemsContainer == null)
                _coffeesItemsContainer = GetComponent<RectTransform>();
        }

        #endregion


        #region Public API

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        public void SelectItem(int index)
        {
            _selectionFrameTransform.gameObject.SetActive(true);
            Vector2 position = _coffeeItems[index].GetComponent<RectTransform>().anchoredPosition;
            Vector2 offset = _displayContainer.offsetMin;
            position.x += offset.x;
            _selectionFrameTransform.anchoredPosition = position;
        }

        #endregion


        #region Private API

        /// <summary>
        /// 
        /// </summary>
        /// <param name="coffeeEventInfo"></param>
        private void HandleAddCoffee(CoffeeDisplayEventInfo coffeeEventInfo)
        {
            if (coffeeEventInfo.index >= _coffeeItems.Count)
            {
                Debug.LogWarning($"Not enough coffee items to use for displaying the added one ({coffeeEventInfo.coffee}, at index {coffeeEventInfo.index})");
                return;
            }

            _coffeeItems[coffeeEventInfo.index].Coffee = coffeeEventInfo.coffee;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="coffeeEventInfo"></param>
        private void HandleRemoveCoffee(CoffeeDisplayEventInfo coffeeEventInfo)
        {

            if (coffeeEventInfo.index >= _coffeeItems.Count)
                return;

            _coffeeItems[coffeeEventInfo.index].Coffee = null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="coffeeEventInfo"></param>
        private void HandleSelectCoffee(CoffeeDisplayEventInfo coffeeEventInfo)
        {
            if (coffeeEventInfo.index >= _coffeeItems.Count)
            {
                Debug.LogWarning($"Not enough coffee items to use for the selected one ({coffeeEventInfo.coffee}, at index {coffeeEventInfo.index})");
                _selectionFrameTransform.gameObject.SetActive(false);
                return;
            }

            SelectItem(coffeeEventInfo.index);
        }

        #endregion

    }

}