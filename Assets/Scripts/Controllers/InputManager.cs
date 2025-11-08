using UnityEngine;
using System;

namespace Wargame.Controllers
{
    public class InputManager : MonoBehaviour
    {
        public static event Action<Vector3> OnLeftClick;
        public static event Action<Vector3> OnRightClick;
        public static event Action<Vector3> OnMouseMove;
        public static event Action<float> OnCameraZoom;
        public static event Action<Vector2> OnCameraMove;

        private void Update()
        {
            HandleMouseInput();
            HandleKeyboardInput();
        }

        private void HandleMouseInput()
        {
            // Clic gauche
            if (Input.GetMouseButtonDown(0))
            {
                OnLeftClick?.Invoke(Input.mousePosition);
            }

            // Clic droit
            if (Input.GetMouseButtonDown(1))
            {
                OnRightClick?.Invoke(Input.mousePosition);
            }

            // Mouvement de la souris
            if (Input.GetAxis("Mouse X") != 0 || Input.GetAxis("Mouse Y") != 0)
            {
                OnMouseMove?.Invoke(Input.mousePosition);
            }

            // Zoom avec la molette
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll != 0)
            {
                OnCameraZoom?.Invoke(scroll);
            }
        }

        private void HandleKeyboardInput()
        {
            // Déplacement de la caméra avec WASD ou flèches
            Vector2 cameraMovement = Vector2.zero;

            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
                cameraMovement.y += 1;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
                cameraMovement.y -= 1;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
                cameraMovement.x -= 1;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
                cameraMovement.x += 1;

            if (cameraMovement != Vector2.zero)
            {
                OnCameraMove?.Invoke(cameraMovement);
            }
        }
    }
}
