#region

using UnityEngine;

#endregion

namespace UndergroundBusinessGame.Gameplay
{
    [CreateAssetMenu(fileName = "SpecialCellDataConfig", menuName = "UndergroundBusinessGame/Cells/SpecialCellDataConfig")]
    public class SpecialCellDataSO : CellDataSO
    {
        [SerializeField] private CellType specialCellType = CellType.Chance;

        public override CellType CellType => specialCellType;
    }
}