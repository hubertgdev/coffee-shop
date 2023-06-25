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
        private Image _background = null;

        [SerializeField]
        private TMP_Text _label = null;

        #endregion


        #region Lifecycle

        /// <summary>
        /// Called when this component is loaded.
        /// </summary>
        private void Awake()
        {
            if (_background == null)
                _background = GetComponentInChildren<Image>();

            if (_label == null)
                _label = GetComponentInChildren<TMP_Text>();
        }

        /// <summary>
        /// Called when this component changes.
        /// </summary>
        private void OnValidate()
        {
            Awake();
        }

        #endregion


        #region Public API

        /// <summary>
        /// Gets/sets the color of the represented mix item.
        /// </summary>
        public Color Color
        {
            get => _background.color;
            set => _background.color = value;
        }

        /// <inheritdoc cref="_label"/>
        public string Label
        {
            get => _label.text;
            set => _label.text = value;
        }

        #endregion

    }

}