using UnityEngine;

namespace Game
{

    /// <summary>
    /// 
    /// </summary>
    [AddComponentMenu("Game/UI/UI - Grinder QTE")]
    public class UI_GrinderQTE : MonoBehaviour
    {

        #region Fields

        [SerializeField]
        [Tooltip("The bar transform is used to compute the available space for moving the cursor and placing the area.")]
        private RectTransform _barTransform = null;

        [SerializeField]
        private RectTransform _validAreaTransform = null;
        public RectTransform ValidAreaTransform => _validAreaTransform;

        [SerializeField]
        private RectTransform _cursorTransform = null;
        public RectTransform CursorTransform => _cursorTransform;

        //#if UNITY_EDITOR
        //        [Header("/!\\ DEBUG")]

        //        [SerializeField, Range(0, 1f)]
        //        private float _areaPosition = .5f;

        //        [SerializeField, Range(0, 1f)]
        //        private float _areaSize = .2f;

        //        [SerializeField, Range(0, 1f)]
        //        private float _cursorPosition = 0f;
        //#endif

        #endregion


        #region Lifecycle

        /// <summary>
        /// Called when this component is loaded.
        /// </summary>
        private void Awake()
        {
            if (_barTransform == null)
                _barTransform = GetComponent<RectTransform>();
        }

        /// <summary>
        /// Called when this component changes.
        /// </summary>
        private void OnValidate()
        {
            Awake();

            // DEBUG
//#if UNITY_EDITOR
//            if (_barTransform == null)
//                return;

//            if (_validAreaTransform != null)
//            {
//                Vector2 size = _validAreaTransform.sizeDelta;
//                size.y = _areaSize != 0
//                    ? _barTransform.rect.height * _areaSize
//                    : 0;
//                _validAreaTransform.sizeDelta = size;

//                Vector2 position = _validAreaTransform.anchoredPosition;
//                position.y = _barTransform.rect.height * _areaPosition;
//                _validAreaTransform.anchoredPosition = position;
//            }

//            if (_cursorTransform != null)
//            {
//                Vector2 position = _cursorTransform.anchoredPosition;
//                position.y = _barTransform.rect.height * _cursorPosition;
//                _cursorTransform.anchoredPosition = position;
//            }
//#endif
        }

        #endregion


        #region Public API
        #endregion

    }

}