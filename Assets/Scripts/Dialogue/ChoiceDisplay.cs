using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Dialogue
{
    [RequireComponent(typeof(Button))]
    public class ChoiceDisplay : MonoBehaviour
    {
        [SerializeField] private GameObject _display;
        [SerializeField] private TMP_Text _text;

        private Button _button;
        private Action<ChoiceDisplay> _onClick;

        private void Reset()
        {
            _display = transform.gameObject;
            _text = _display.GetComponentInChildren<TMP_Text>();
        }

        private void Awake()
        {
            _button = GetComponent<Button>();
            _button.onClick.AddListener(OnClick);
        }

        public void SetChoice(string text, Action<ChoiceDisplay> onClick)
        {
            _display.SetActive(true);
            _text.text = text;
            _onClick = onClick;
        }

        public void Hide()
        {
            _display.SetActive(false);
        }

        private void OnClick()
        {
            _onClick?.Invoke(this);
        }
    }
}