using UnityEngine;

namespace Game
{

    /// <summary>
    /// 
    /// </summary>
    [AddComponentMenu("Game/Game Runner (main runner)")]
    [RequireComponent(typeof(CoffeesDisplayRunnerComponent))]
    public class GameRunnerComponent : RunnerComponent
    {

        #region Fields

        [SerializeField]
        private CoffeesDisplayRunnerComponent _coffeeDisplayRunner = null;

        #endregion


        #region Lifecycle

        /// <summary>
        /// Called when this component is loaded.
        /// </summary>
        private void Awake()
        {
            if (_coffeeDisplayRunner == null)
                _coffeeDisplayRunner = GetComponent<CoffeesDisplayRunnerComponent>();
        }

        /// <inheritdoc cref="RunnerComponent.OnRunStart"/>
        protected override void OnRunStart()
        {
            _coffeeDisplayRunner.IsRunning = true;
        }

        /// <inheritdoc cref="RunnerComponent.OnRunStop"/>
        protected override void OnRunStop()
        {
            _coffeeDisplayRunner.IsRunning = false;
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