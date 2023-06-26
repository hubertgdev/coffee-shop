using UnityEngine;

using SideXP.Core;

namespace Game
{

    /// <summary>
    /// 
    /// </summary>
    [AddComponentMenu("Game/Inputs/Game Inputs Trigger")]
    public class GameInputsTriggerComponent : MonoBehaviour
    {

        #region Fields

        [SerializeField]
        private GameRefAsset _gameRef = null;

        [SerializeField]
        private bool _logInputs = false;

        [Header("Click Events")]
        [Space]

        [SerializeField]
        private BoolEvent _onClick = new BoolEvent();

        [SerializeField]
        private VoidEvent _onClickPress = new VoidEvent();

        [SerializeField]
        private VoidEvent _onClickRelease = new VoidEvent();

        [Header("Drawer Events")]
        [Space]

        [SerializeField]
        private BoolEvent _onDrawer = new BoolEvent();

        [SerializeField]
        private VoidEvent _onDrawerOpen = new VoidEvent();

        [SerializeField]
        private VoidEvent _onDrawerClose = new VoidEvent();

        [Header("Grind Events")]
        [Space]

        [SerializeField]
        private IntEvent _onGrind = new IntEvent();

        [SerializeField]
        private VoidEvent _onGrindClockwise = new VoidEvent();

        [SerializeField]
        private VoidEvent _onGrindCounterclockwise = new VoidEvent();

        #endregion


        #region Lifecycle

        /// <summary>
        /// Called when this asset is loaded.
        /// </summary>
        private void OnEnable()
        {
            _gameRef.Inputs.OnClick += HandleClick;
            _gameRef.Inputs.OnDrawer += HandleDrawer;
            _gameRef.Inputs.OnGrind += HandleGrind;
        }

        /// <summary>
        /// Called when this asset is loaded.
        /// </summary>
        private void OnDisable()
        {
            _gameRef.Inputs.OnClick -= HandleClick;
            _gameRef.Inputs.OnDrawer -= HandleDrawer;
            _gameRef.Inputs.OnGrind -= HandleGrind;
        }

        #endregion


        #region Private API

        private void HandleClick(bool pressed)
        {
            _onClick?.Invoke(pressed);
            if (pressed)
                _onClickPress?.Invoke();
            else
                _onClickRelease?.Invoke();

            if (_logInputs)
                Debug.Log($"INPUT Click ({(pressed ? "pressed" : "released")})");
        }

        private void HandleDrawer(bool open)
        {
            _onDrawer?.Invoke(open);
            if (open)
                _onDrawerOpen?.Invoke();
            else
                _onDrawerClose?.Invoke();

            if (_logInputs)
                Debug.Log($"INPUT Drawer ({(open ? "open" : "close")})");
        }

        private void HandleGrind(int direction)
        {
            _onGrind?.Invoke(direction);
            if (direction > 0)
                _onGrindClockwise?.Invoke();
            else
                _onGrindCounterclockwise?.Invoke();

            if (_logInputs)
                Debug.Log($"INPUT Grind ({(direction > 0 ? "clockwise" : "counterclockwise")})");
        }

        #endregion

    }

}