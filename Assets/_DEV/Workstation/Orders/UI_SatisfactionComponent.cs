using SideXP.Broadcaster;

using TMPro;

using UnityEngine;

namespace Game
{

    /// <summary>
    /// 
    /// </summary>
    [AddComponentMenu("Game/UI/UI - Satisfaction")]
    public class UI_SatisfactionComponent : MonoBehaviour
    {

        #region Fields

        [SerializeField]
        private TMP_Text _label = null;

        [Header("Watched Events")]

        [SerializeField]
        private FloatChannelAsset _onSatisfactionChange = null;

        #endregion


        #region Lifecycle

        private void OnEnable()
        {
            _onSatisfactionChange.AddListener(HandleSatisfaction);
        }

        private void OnDisable()
        {
            _onSatisfactionChange.AddListener(HandleSatisfaction);
        }

        #endregion


        #region Private API

        private void HandleSatisfaction(float satisfaction)
        {
            _label.text = $"{satisfaction * 100:F1}%";
        }

        #endregion

    }

}