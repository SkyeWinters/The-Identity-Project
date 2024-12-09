using System;
using UnityEngine;

namespace CharacterSelection
{
    public class ConfirmationScreen : MonoBehaviour
    {
        [SerializeField] private GameObject _confirmationScreen;
        
        private Action _onConfirm;
        private Action _onCancel;
        
        private void Awake()
        {
            Hide();
        }

        public void Display(Action onConfirm, Action onCancel)
        {
            _onConfirm = onConfirm;
            _onCancel = onCancel;
            _confirmationScreen.SetActive(true);
        }

        public void Hide()
        {
            _confirmationScreen.SetActive(false);
        }
        
        public void OnConfirm()
        {
            _onConfirm?.Invoke();
        }

        public void OnCancel()
        {
            _onCancel?.Invoke();
        }
    }
    
    public class SelectionTransitionHandler : MonoBehaviour
    {
        public void StartSelection()
        {
            
        }

        public void OnSelectionMade()
        {
            
        }
        
        public void OnSelectionConfirmed()
        {
            
        }
    }
    
    public class CharacterOption : MonoBehaviour
    {
        public void OnSelect()
        {
            
        }
    }
    
    public class SelectionScreen : MonoBehaviour
    {
        [SerializeField] private CharacterOption[] _characterOptions;
    }
}