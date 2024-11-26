using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace HandMechanics
{
    public class ToggleMechanic : HandInteractionBase
    {
        [FormerlySerializedAs("_onLeft")]
        [Tooltip("The event that will be invoked when the left hand interacts with the object.")]
        [SerializeField] private UnityEvent _onLeftGrab;
        [Tooltip("The event that will be invoked when the left hand releases the object.")]
        [SerializeField] private UnityEvent _onLeftRelease;
        [FormerlySerializedAs("_onRight")]
        [Tooltip("The event that will be invoked when the right hand interacts with the object.")]
        [SerializeField] private UnityEvent _onRightGrab;
        [Tooltip("The event that will be invoked when the right hand releases the object.")]
        [SerializeField] private UnityEvent _onRightRelease;
        [Tooltip("If true, the mechanic will allow the same hand to trigger it multiple times in a row.")]
        [SerializeField] private bool _allowRepeats;

        private bool _alreadyTriggered;
        private bool _lastWasLeft;

        protected override void OnGrab(InteractionArgs interactionArgs)
        {
            var isLeftHand = interactionArgs.IsLeftHand;
            if (_lastWasLeft == isLeftHand && !_allowRepeats && _alreadyTriggered) return;
            _alreadyTriggered = true;
        
            if (isLeftHand)
            {
                _onLeftGrab.Invoke();
            }
            else
            {
                _onRightGrab.Invoke();
            }
        }

        protected override void OnUpdate(InteractionArgs interactionArgs)
        {
        }

        protected override void OnRelease(InteractionArgs interactionArgs)
        {
            var isLeftHand = interactionArgs.IsLeftHand;
        
            if (isLeftHand)
            {
                _onLeftRelease.Invoke();
            }
            else
            {
                _onRightRelease.Invoke();
            }
        }
    }
}