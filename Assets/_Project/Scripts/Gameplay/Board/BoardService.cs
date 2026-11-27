#region

using System.Collections.Generic;
using UnityEngine;

#endregion

namespace UndergroundBusinessGame.Gameplay
{
    public class BoardService : IBoardService
    {
        private readonly BoardConfigSO _boardConfig;
        private readonly ICellFactory _cellFactory;
        private readonly List<CellPresenter> _spawnedCells = new();

        public IReadOnlyList<CellPresenter> Cells => _spawnedCells;

        public BoardService(BoardConfigSO boardConfig, ICellFactory cellFactory)
        {
            _boardConfig = boardConfig;
            _cellFactory = cellFactory;
        }

        public void GenerateBoard()
        {
            if (_boardConfig == null)
            {
                Debug.LogError("[BoardService] BoardConfigSO is missing.");
                return;
            }

            _spawnedCells.Clear();
            Transform boardRoot = new GameObject("[BOARD]").transform;
            int totalCells = _boardConfig.TotalCellsCount;

            for (int i = 0; i < totalCells; i++)
            {
                CellDataSO data = i < _boardConfig.Cells.Count ? _boardConfig.Cells[i] : null;
                Vector3 position = CalculateCellPosition(i);
                CellPresenter presenter = _cellFactory.Create(data, i, position, boardRoot);
                if (presenter != null)
                {
                    _spawnedCells.Add(presenter);
                }
            }
        }

        public CellPresenter GetCell(int index)
        {
            if (_spawnedCells.Count == 0)
            {
                return null;
            }

            int wrappedIndex = index % _spawnedCells.Count;
            return _spawnedCells[wrappedIndex];
        }

        private Vector3 CalculateCellPosition(int index)
        {
            int sideSize = _boardConfig.BoardSideSize;
            int stepsPerSide = sideSize - 1;
            float spacing = _boardConfig.CellSpacing;
            float halfSize = stepsPerSide * spacing * 0.5f;

            int side = index / stepsPerSide;
            int step = index % stepsPerSide;

            return side switch
            {
                0 => new Vector3(-halfSize + step * spacing, 0f, -halfSize),
                1 => new Vector3(halfSize, 0f, -halfSize + step * spacing),
                2 => new Vector3(halfSize - step * spacing, 0f, halfSize),
                3 => new Vector3(-halfSize, 0f, halfSize - step * spacing),
                _ => Vector3.zero
            };
        }
    }
}