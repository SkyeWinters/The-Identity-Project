using System;
using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;

namespace HandMechanics
{
    [RequireComponent(typeof(Rigidbody))]
    public class JumpToHandOnGrab : HandInteractionBase
    {
        [Tooltip("Should it jump back to original local position on release?")]
        [SerializeField] private bool _jumpBackOnRelease = true;
        [Tooltip("The offset to apply to the object when it is being held.")]
        [SerializeField] private Vector3 _positionOffset;
        [Tooltip("The rotation offset to apply to the object when it is being held.")]
        [SerializeField] private Vector3 _rotationOffset;
    
        private Rigidbody _rigidbody;
        private Vector3 _startPosition;
        private Quaternion _startRotation;
        private Transform _startParent;
        private bool _isBeingInteractedCurrently;
        
        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _rigidbody.useGravity = false;
            _rigidbody.constraints = RigidbodyConstraints.FreezeAll;
            _startPosition = transform.localPosition;
            _startRotation = transform.localRotation;
            _startParent = transform.parent;
        }

        private void OnEnable()
        {
            ResetPosition();
        }

        protected override void OnGrab(InteractionArgs interactionArgs)
        {
            _rigidbody.constraints = RigidbodyConstraints.None;
            transform.parent = interactionArgs.Interactor.transform;
            transform.localPosition = _positionOffset;
            transform.localRotation = Quaternion.Euler(_rotationOffset);
            _isBeingInteractedCurrently = true;
        }

        protected override void OnUpdate(InteractionArgs interactionArgs)
        {
            transform.localPosition = _positionOffset;
            transform.localRotation = Quaternion.Euler(_rotationOffset);
        }

        protected override void OnRelease(InteractionArgs interactionArgs)
        {
            ResetPosition();
            _rigidbody.constraints = RigidbodyConstraints.FreezeAll;
            _isBeingInteractedCurrently = false;
        }

        protected override void Update()
        {
            base.Update();
            if (_isBeingInteractedCurrently) return;
            ResetPosition();
        }

        [Button]
        private void ResetPosition()
        {
            transform.parent = _startParent;
            transform.localPosition = _startPosition;
            transform.localRotation = _startRotation;
        }
    }
}