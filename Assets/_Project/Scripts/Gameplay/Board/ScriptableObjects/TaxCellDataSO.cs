#region

using UnityEngine;

#endregion

namespace UndergroundBusinessGame.Gameplay
{
    [CreateAssetMenu(fileName = "TaxCellDataConfig", menuName = "UndergroundBusinessGame/Cells/TaxCellDataConfig")]
    public class TaxCellDataSO : CellDataSO
    {
        [SerializeField] private int taxAmount = 100;

        public override CellType CellType => CellType.Tax;
        public int TaxAmount => taxAmount;
    }
}