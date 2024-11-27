using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace Dialogue
{
    public class ItemResponse : MonoBehaviour
    {
        [SerializeField, ReadOnly] private bool _inRange;
        [SerializeField, ReadOnly] private bool _isFarEnoughAway;
        [SerializeField] private float _distanceFromPlayer;
        [SerializeField] private string _response;
        [SerializeField] private UnityEvent<string> _responseEvent;
        
        private Transform _mainCamera;
        private bool _isGrabbed;
        private bool _hasBeenFired;
        
        private void Start()
        {
            _mainCamera = Camera.main.transform;
        }

        private void Update()
        {
            if (_isGrabbed) return;

            _isFarEnoughAway = IsFarEnoughAway();
            
            if (!_inRange || !_isFarEnoughAway || _hasBeenFired) return;
            
            _responseEvent.Invoke(_response);
            _hasBeenFired = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("ItemRadius")) return;
            
            _inRange = true;
        }
        
        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("ItemRadius")) return;
            
            _inRange = false;
            _hasBeenFired = false;
        }

        public void SetResponse(string response)
        {
            _response = response;
        }
        
        public void SetIsGrabbed(bool isGrabbed)
        {
            _isGrabbed = isGrabbed;
            _hasBeenFired = false;
        }

        private bool IsFarEnoughAway()
        {
            var itemHorizontalPosition = new Vector3(transform.position.x, 0, transform.position.z);
            var playerHorizontalPosition = new Vector3(_mainCamera.position.x, 0, _mainCamera.position.z);
            return Vector3.Distance(itemHorizontalPosition, playerHorizontalPosition) > _distanceFromPlayer;
        }
    }
}