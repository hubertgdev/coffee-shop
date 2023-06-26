using UnityEngine;

using TMPro;

namespace Game
{

    /// <summary>
    /// 
    /// </summary>
    [AddComponentMenu("Game/UI/UI - Current Order")]
    public class UI_CurrentOrderComponent : MonoBehaviour
    {

        #region Fields

        [SerializeField]
        private GameRefAsset _gameRef = null;

        [SerializeField]
        private TMP_Text _text = null;

        [Header("Watched Events")]

        [SerializeField]
        private OrderChannelAsset _onSetOrder = null;

        #endregion


        #region Lifecycle

        private void OnEnable()
        {
            _onSetOrder.AddListener(HandleSetOrder);
        }

        private void OnDisable()
        {
            _onSetOrder.RemoveListener(HandleSetOrder);
        }

        #endregion


        #region Private API

        private void HandleSetOrder(Order order)
        {
            if (order != null)
            {
                string text = string.Empty;
                foreach (OrderItem item in order.Items)
                {
                    if (!string.IsNullOrEmpty(text))
                        text += "\n";
                    text += $"- {item.Measures * _gameRef.Config.Orders.MeasureQuantity:F0}g {item.Coffee.Name}";
                }
                _text.text = text;
            }
            else
            {
                _text.text = string.Empty;
            }
        }

        #endregion

    }

}