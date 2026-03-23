using UnityEngine;

namespace GameCore.Player
{
    public class MouseInputHandler : IInputHandler
    {
        private Vector2 _mouseStartPos;
        private bool _isMouseDown = false;

        public void HandleInput(ref Vector2 moveDirection)
        {
            if (Input.GetMouseButtonDown(0))
            {
                _mouseStartPos = Core.GameManager.MainCamera.ScreenToWorldPoint(Input.mousePosition);
                _isMouseDown = true;
            }

            if (Input.GetMouseButton(0) && _isMouseDown)
            {
                Vector2 mouseEndPos = Core.GameManager.MainCamera.ScreenToWorldPoint(Input.mousePosition);
                Vector2 swipeDelta = mouseEndPos - _mouseStartPos;

                if (swipeDelta.magnitude > 0.1f)
                    moveDirection = swipeDelta.normalized;
            }

            if (Input.GetMouseButtonUp(0))
            {
                _isMouseDown = false;
            }
        }
    }
}