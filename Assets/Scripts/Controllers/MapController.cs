using UnityEngine;
using Wargame.Model.Game;
using Wargame.Model.Map;
using System.Collections.Generic;

namespace Wargame.Controllers
{
    public class MapController : MonoBehaviour
    {
        private GameState _gameState;
        private Camera _mainCamera;

        public void Initialize(GameState gameState)
        {
            _gameState = gameState;
            _mainCamera = Camera.main;
        }

        public HexCell GetCellAtScreenPosition(Vector3 screenPosition)
        {
            Ray ray = _mainCamera.ScreenPointToRay(screenPosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                // Récupérer le HexCellView du GameObject touché
                var hexCellView = hit.collider.GetComponent<View.Visual.HexCellView>();
                if (hexCellView != null)
                {
                    return hexCellView.Cell;
                }
            }

            return null;
        }

        public List<HexCell> GetNeighbors(HexCell cell)
        {
            return _gameState.Map.GetNeighbors(cell);
        }

        public List<HexCell> GetCellsInRange(HexCell center, int range)
        {
            return _gameState.Map.GetCellsInRange(center, range);
        }
    }
}
