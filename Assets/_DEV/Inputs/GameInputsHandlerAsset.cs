using UnityEngine;
using UnityEngine.InputSystem;

namespace Game
{

    /// <summary>
    /// Handles raw input and invoke events accordingly.
    /// </summary>
    [CreateAssetMenu(fileName = "NewGameInputsHandlerAsset", menuName = "Game/Inputs/Game Inputs Handler")]
    public class GameInputsHandlerAsset : ScriptableObject
    {

        #region Delegates

        /// <summary>
        /// Called when the grinder click input is used.
        /// </summary>
        /// <param name="press">Is the grinder click pressed or released?</param>
        public delegate void ClickDelegate(bool press);

        /// <summary>
        /// Called when the grinder drawer is used.
        /// </summary>
        /// <param name="open">Is the drawer open or close?</param>
        public delegate void DrawerDelegate(bool open);

        /// <summary>
        /// Called when this grinder rotates.
        /// </summary>
        /// <param name="direction">The direction of the rotation: 1 means clockwise, -1 means counterclockwise.</param>
        public delegate void GrindDelegate(int direction);

        #endregion


        #region Fields

        /// <inheritdoc cref="ClickDelegate"/>
        public event ClickDelegate OnClick;

        /// <inheritdoc cref="DrawerDelegate"/>
        public event DrawerDelegate OnDrawer;

        /// <inheritdoc cref="GrindDelegate"/>
        public event GrindDelegate OnGrind;

        /// <summary>
        /// The input system instance.
        /// </summary>
        private GameInputs _gameInputs = null;

        private bool _drawerOpen = false;

        #endregion


        #region Lifecycle

        /// <summary>
        /// Called when this asset is loaded.
        /// </summary>
        private void OnEnable()
        {
#if UNITY_EDITOR
            if (!UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode)
                return;
#endif

            if (_gameInputs == null)
            {
                _gameInputs = new GameInputs();

                _gameInputs.Game.Click.started += HandleClickPress;
                _gameInputs.Game.Click.canceled += HandleClickRelease;

                _gameInputs.Game.Drawer.started += HandleDrawerOpen;
                _gameInputs.Game.Drawer.canceled += HandleDrawerClose;

                _gameInputs.Game.Grind.performed += HandleGrind;
            }

            _gameInputs.Enable();
        }

        /// <summary>
        /// Called when this asset is unloaded.
        /// </summary>
        private void OnDisable()
        {
            if (_gameInputs != null)
                _gameInputs.Disable();
        }

        #endregion


        #region Public API

        /// <inheritdoc cref="_drawerOpen"/>
        public bool DrawerOpen => _drawerOpen;

        #endregion


        #region Private API

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ctx"></param>
        private void HandleClickPress(InputAction.CallbackContext ctx)
        {
            OnClick?.Invoke(true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ctx"></param>
        private void HandleClickRelease(InputAction.CallbackContext ctx)
        {
            OnClick?.Invoke(false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ctx"></param>
        private void HandleDrawerOpen(InputAction.CallbackContext ctx)
        {
            _drawerOpen = true;
            OnDrawer?.Invoke(_drawerOpen);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ctx"></param>
        private void HandleDrawerClose(InputAction.CallbackContext ctx)
        {
            _drawerOpen = false;
            OnDrawer?.Invoke(_drawerOpen);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ctx"></param>
        private void HandleGrind(InputAction.CallbackContext ctx)
        {
            float axis = ctx.ReadValue<float>();
            if (axis < 0)
                OnGrind?.Invoke(1);
            else if (axis > 0)
                OnGrind?.Invoke(-1);
        }

        #endregion

    }

}