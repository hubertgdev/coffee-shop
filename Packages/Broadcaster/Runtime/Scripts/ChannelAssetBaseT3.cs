/**
 * Muffin Dev (c) 2022
 * Author: contact@muffindev.com
 */

using UnityEngine;
using UnityEngine.Events;

namespace SideXP.Broadcaster
{

    /// <summary>
    /// Represents a channel for an event with four parameters that can be invoked and trigger callbacks.
    /// </summary>
    public abstract class ChannelAssetBase<T0, T1, T2, T3> : ChannelAssetBaseGeneric
    {

        [SerializeField]
        [Tooltip("Called when this channel is triggered.")]
        private UnityEvent<T0, T1, T2, T3> _onTrigger = new UnityEvent<T0, T1, T2, T3>();

        /// <inheritdoc cref="ChannelAssetBase.Invoke"/>
        public void Invoke(T0 param0, T1 param1, T2 param2, T3 param3)
        {
            OnTriggerParameterless.Invoke();
            _onTrigger.Invoke(param0, param1, param2, param3);
        }

        /// <summary>
        /// Invokes this channel event using default parameter values.
        /// </summary>
        public override void Invoke()
        {
            base.Invoke();
            _onTrigger.Invoke(default, default, default, default);
        }

        /// <inheritdoc cref="ChannelAssetBase.AddListener(UnityAction)"/>
        public void AddListener(UnityAction<T0, T1, T2, T3> call)
        {
            _onTrigger.AddListener(call);
        }

        /// <inheritdoc cref="ChannelAssetBase.AddListener(UnityAction)"/>
        public override void AddListener(UnityAction call)
        {
            base.AddListener(call);
        }

        /// <inheritdoc cref="ChannelAssetBase.RemoveListener(UnityAction)"/>
        public void RemoveListener(UnityAction<T0, T1, T2, T3> call)
        {
            _onTrigger.RemoveListener(call);
        }

        /// <inheritdoc cref="ChannelAssetBase.RemoveListener(UnityAction)"/>
        public override void RemoveListener(UnityAction call)
        {
            base.RemoveListener(call);
        }

        /// <inheritdoc cref="UnityEventBase.RemoveAllListeners"/>
        public override void RemoveAllListeners()
        {
            base.RemoveAllListeners();
            _onTrigger.RemoveAllListeners();
        }

    }

}