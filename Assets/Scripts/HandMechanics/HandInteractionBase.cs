using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace HandMechanics
{
    [RequireComponent(typeof(Collider))]
    public abstract class HandInteractionBase : MonoBehaviour
    {
        private bool _isBeingInteractedWith;
        private bool _interactionStartedWithLeftHand;
        private InteractionArgs _interactionArgs;

        /// <summary>
        /// Will be invoked when the object starts being grabbed.
        /// </summary>
        protected abstract void OnGrab(InteractionArgs interactionArgs);
    
        /// <summary>
        /// Will be invoked every frame the object is being grabbed.
        /// </summary>
        protected abstract void OnUpdate(InteractionArgs interactionArgs);
    
        /// <summary>
        /// Will be invoked when the object stops being grabbed.
        /// </summary>
        protected abstract void OnRelease(InteractionArgs isLeftHand);
    
        private void Start()
        {
            if (!TryGetComponent(out XRSimpleInteractable grabInteractable))
            {
                grabInteractable = gameObject.AddComponent<XRSimpleInteractable>();
            }
        
            grabInteractable.firstSelectEntered.AddListener(OnGrab);
            grabInteractable.lastSelectExited.AddListener(OnRelease);

            if (!InteractionLayerMask.LayerToName(1).Equals("Left", StringComparison.InvariantCultureIgnoreCase))
            {
                Debug.LogError("The interaction layer mask layer 1 is not set to left. This script will not work correctly.");
                // If the layer is not set to 1, the script will not work correctly since it assumes that the left hand layer is 1.
                // Also, the script will not work correctly the left hand's controller is not set to the left hand layer.
            }
        }
    
        protected virtual void Update()
        {
            if (!_isBeingInteractedWith) return;
            OnUpdate(_interactionArgs);
        }
    
        private void OnGrab(SelectEnterEventArgs args)
        {
            var rightHand = (args.interactorObject.interactionLayers & (1 << 1)) == 0;
            _interactionStartedWithLeftHand = !rightHand;
            _interactionArgs = new InteractionArgs(_interactionStartedWithLeftHand, args.interactorObject);
            _isBeingInteractedWith = true;
            OnGrab(_interactionArgs);
        }

        private void OnRelease(SelectExitEventArgs args)
        {
            _isBeingInteractedWith = false;
            OnRelease(_interactionArgs);
        }
    }
}