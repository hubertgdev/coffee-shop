using UnityEngine;

namespace Game
{

    /// <summary>
    /// Represents an entity able to run a game module.
    /// </summary>
    public abstract class RunnerComponent : MonoBehaviour
    {

        #region Fields

        [SerializeField]
        private bool _runOnStartup = false;

        /// <summary>
        /// Is this game runner currently running?
        /// </summary>
        private bool _isRunning = false;

        #endregion


        #region Lifecycle

        /// <summary>
        /// Called the first time this component is enabled.
        /// </summary>
        protected virtual void Start()
        {
            IsRunning = _runOnStartup;
        }

        /// <summary>
        /// Called when this runner is now running.
        /// </summary>
        protected virtual void OnRunStart() { }

        /// <summary>
        /// Called when this runner is now stopped.
        /// </summary>
        protected virtual void OnRunStop() { }

        #endregion


        #region Public API

        /// <inheritdoc cref="_isRunning"/>
        public bool IsRunning
        {
            get => _isRunning;
            set
            {
                if (_isRunning == value)
                    return;

                _isRunning = value;
                if (_isRunning)
                    OnRunStart();
                else
                    OnRunStop();
            }
        }

        #endregion

    }

}