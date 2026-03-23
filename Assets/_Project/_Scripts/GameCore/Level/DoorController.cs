using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace GameCore.Level
{
    public class DoorController : MonoBehaviour
    {
        [SerializeField] private Sprite _openFrame1;
        [SerializeField] private Sprite _openFrame2;
        [SerializeField] private float _frameDelay = 0.15f;

        private Image _image;
        private Sprite _closedSprite;
        private Collider2D _collider;
        private bool _isOpening;

        public bool IsOpening => _isOpening;

        private void Awake()
        {
            _image = GetComponentInChildren<Image>();
            _collider = GetComponent<Collider2D>();

            if (_image != null)
                _closedSprite = _image.sprite;
        }

        private void OnEnable()
        {
            _isOpening = false;
            StopAllCoroutines();

            if (_image != null)
            {
                _image.sprite = _closedSprite;
                _image.enabled = true;
            }

            if (_collider != null)
                _collider.enabled = true;
        }

        public void Open()
        {
            if (_isOpening) return;
            _isOpening = true;

            StartCoroutine(OpenAnimation());
        }

        private IEnumerator OpenAnimation()
        {
            // Кадр 1
            if (_image != null && _openFrame1 != null)
                _image.sprite = _openFrame1;

            yield return new WaitForSecondsRealtime(_frameDelay);

            // Кадр 2
            if (_image != null && _openFrame2 != null)
                _image.sprite = _openFrame2;

            yield return new WaitForSecondsRealtime(_frameDelay);

            // Исчезает
            gameObject.SetActive(false);
        }
    }
}