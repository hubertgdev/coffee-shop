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

        #region Subclasses

        [System.Serializable]
        private class MixItem
        {
            public float position;
            public float size;
            public UI_MixItem ui;
        }

        #endregion


        #region Fields

        [SerializeField]
        private RectTransform _gaugeTransform = null;

        [SerializeField]
        private UI_MixItem _mixItemPrefab = null;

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
        /// Called when this component changes.
        /// </summary>
        private void OnValidate()
        {
            Awake();
        }

        #endregion


        #region Public API
        #endregion

    }

}