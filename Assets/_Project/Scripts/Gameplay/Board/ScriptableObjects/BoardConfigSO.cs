#region

using System.Collections.Generic;
using UnityEngine;

#endregion

namespace UndergroundBusinessGame.Gameplay
{
    [CreateAssetMenu(fileName = "BoardConfig", menuName = "UndergroundBusinessGame/BoardConfig")]
    public class BoardConfigSO : ScriptableObject
    {
        [SerializeField] private int boardSideSize = 10;
        [SerializeField] private float cellSpacing = 1.1f;
        [SerializeField] private CellView cellPrefab;
        [SerializeField] private List<CellDataSO> cells = new();

        public int BoardSideSize => boardSideSize;
        public float CellSpacing => cellSpacing;
        public CellView CellPrefab => cellPrefab;
        public IReadOnlyList<CellDataSO> Cells => cells;
        public int TotalCellsCount => (boardSideSize - 1) * 4;
    }
}