#region

using UnityEngine;

#endregion

namespace UndergroundBusinessGame.Gameplay
{
    public class CellFactory : ICellFactory
    {
        private readonly CellView _cellPrefab;

        public CellFactory(CellView cellPrefab)
        {
            _cellPrefab = cellPrefab;
        }

        public CellPresenter Create(CellDataSO cellData, int index, Vector3 position, Transform parent)
        {
            if (_cellPrefab == null)
            {
                Debug.LogError("[CellFactory] Cell prefab is missing.");
                return null;
            }

            CellView view = Object.Instantiate(_cellPrefab, position, Quaternion.identity, parent);
            var model = new CellModel(index, cellData);
            view.gameObject.name = $"Cell_{index}_{model.CellName}";

            return new CellPresenter(model, view);
        }
    }
}