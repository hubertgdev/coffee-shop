using UnityEngine;

namespace Game
{

    /// <summary>
    /// 
    /// </summary>
    [CreateAssetMenu(fileName = "NewMixConfigAsset", menuName = "Game/Config/Mix")]
    public class MixConfigAsset : ScriptableObject
    {

        #region Fields

        [SerializeField, Min(0)]
        [Tooltip("The amount of a measure ground for each grind signal.")]
        private float _grindSpeed = 0.01f;

        [SerializeField, Min(0)]
        private float _maxQuantity = 500;

        #endregion


        #region Public API

        /// <inheritdoc cref="_grindSpeed"/>
        public float GrindSpeed => _grindSpeed;

        /// <inheritdoc cref="_maxQuantity"/>
        public float MaxQuantity => _maxQuantity;

        #endregion

    }

}