using UnityEngine;

namespace Game
{

    /// <summary>
    /// 
    /// </summary>
    //[AddComponentMenu("UI_GrinderComponent")]
    public class UI_GrinderComponent : MonoBehaviour
    {

        #region Fields

        [SerializeField]
        private GameRefAsset _gameRef = null;

        [SerializeField]
        [Tooltip("The angle to add when grind input is used (in °/s).")]
        private float _grinderSpeed = 3f;

        [SerializeField]
        private float _lerpSpeed = 0.2f * 60f;

        [SerializeField]
        private Transform _handle = null;

        private float _expectedAngle = 0f;
        private float _angle = 0f;

        #endregion


        #region Lifecycle

        private void OnEnable()
        {
            _gameRef.Inputs.OnGrind += HandleGrind;
        }

        private void OnDisable()
        {
            _gameRef.Inputs.OnGrind += HandleGrind;
        }

        private void Update()
        {
            _angle = Mathf.Lerp(_angle, _expectedAngle, _lerpSpeed * Time.deltaTime);
            _handle.rotation = Quaternion.AngleAxis(_angle, Vector3.forward);
        }

        #endregion


        #region Private API

        private void HandleGrind(int direction)
        {
            if (direction > 0)
                _expectedAngle -= _grinderSpeed;
            else if (direction < 0)
                _expectedAngle += _grinderSpeed;
        }

        #endregion

    }

}