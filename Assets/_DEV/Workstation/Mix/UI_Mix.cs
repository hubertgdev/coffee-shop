using SideXP.Broadcaster;

using System.Collections.Generic;

using UnityEngine;

namespace Game
{

    /// <summary>
    /// 
    /// </summary>
    [AddComponentMenu("Game/UI/UI - Mix")]
    public class UI_Mix : MonoBehaviour
    {

        #region Fields

        [SerializeField]
        private GameRefAsset _gameRef = null;

        [SerializeField]
        private RectTransform _gaugeTransform = null;

        [SerializeField]
        private UI_MixItem _mixItemPrefab = null;

        [Header("Watched Events")]

        [SerializeField]
        private MixChannelAsset _onUpdateMix = null;

        [SerializeField]
        private MixChannelAsset _onFlushMix = null;

        private List<UI_MixItem> _uiMixItems = new List<UI_MixItem>();

        #endregion


        #region Lifecycle

        /// <summary>
        /// Called when this component is loaded.
        /// </summary>
        private void Awake()
        {
            if (_gaugeTransform == null)
                _gaugeTransform = GetComponent<RectTransform>();
        }

        /// <summary>
        /// 
        /// </summary>
        private void OnEnable()
        {
            _onUpdateMix.AddListener(HandleUpdateMix);
            _onFlushMix.AddListener(HandleFlushMix);
        }

        /// <summary>
        /// 
        /// </summary>
        private void OnDisable()
        {
            _onUpdateMix.RemoveListener(HandleUpdateMix);
            _onFlushMix.RemoveListener(HandleFlushMix);
        }

        /// <summary>
        /// Called when this component changes.
        /// </summary>
        private void OnValidate()
        {
            Awake();
        }

        #endregion


        #region Private API

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mixItems"></param>
        private void HandleUpdateMix(MixItem[] mixItems)
        {
            float positionY = 0f;
            foreach (MixItem mixItem in mixItems)
            {
                UI_MixItem ui = _uiMixItems.Find(mi => mi.Coffee == mixItem.Coffee);
                
                // Create UI if not exist
                if (ui == null)
                {
                    GameObject obj = Instantiate(_mixItemPrefab.gameObject, _gaugeTransform);
                    ui = obj.GetComponent<UI_MixItem>();
                    ui.Coffee = mixItem.Coffee;
                    _uiMixItems.Add(ui);
                }

                // Set quantity
                ui.Quantity = mixItem.Quantity;

                RectTransform rectTransform = ui.GetComponent<RectTransform>();
                // Set area position
                Vector2 position = rectTransform.anchoredPosition;
                position.y = positionY;
                rectTransform.anchoredPosition = position;

                // Set area size
                Vector2 size = rectTransform.sizeDelta;
                size.y = (mixItem.Quantity / _gameRef.Config.Mix.MaxQuantity) * _gaugeTransform.rect.height;
                rectTransform.sizeDelta = size;

                positionY += size.y;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void HandleFlushMix()
        {
            foreach (UI_MixItem mixItem in _uiMixItems)
                Destroy(mixItem.gameObject);

            _uiMixItems.Clear();
        }

        #endregion

    }

}