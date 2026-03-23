using UnityEngine;

namespace GameCore.Player
{
    public class TouchInputHandler : IInputHandler
    {
        private Vector2 _touchStartPos;
        private Vector2 _touchEndPos;
        private bool _isTouching = false;

        public void HandleInput(ref Vector2 moveDirection)
        {
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);

                switch (touch.phase)
                {
                    case TouchPhase.Began:
                        _touchStartPos = touch.position;
                        _isTouching = true;
                        break;

                    case TouchPhase.Moved:
                        if (_isTouching)
                        {
                            _touchEndPos = touch.position;
                            Vector2 swipeDelta = _touchEndPos - _touchStartPos;
                            if (swipeDelta.magnitude > 50)
                                moveDirection = swipeDelta.normalized;
                        }
                        break;

                    case TouchPhase.Ended:
                        _isTouching = false;
                        break;
                }
            }
        }
    }
}