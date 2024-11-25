using UnityEngine;

namespace Dialogue
{
    public class FaceCamera : MonoBehaviour
    {
        [SerializeField] private bool _includeTilt;
        
        private Camera _mainCamera;
        
        private void Start()
        {
            _mainCamera = Camera.main;
        }
        
        private void Update()
        {
            if (_includeTilt)
            {
                transform.LookAt(_mainCamera.transform);
                transform.localEulerAngles += transform.up * 180;
            }
            else
            {
                transform.LookAt(_mainCamera.transform.position);
                transform.eulerAngles = new Vector3(0, transform.eulerAngles.y + 180, 0);
            }
        }
    }
}