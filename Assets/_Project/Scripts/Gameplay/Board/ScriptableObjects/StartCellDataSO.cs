#region

using UnityEngine;

#endregion

namespace UndergroundBusinessGame.Gameplay
{
    [CreateAssetMenu(fileName = "StartCellDataConfig", menuName = "UndergroundBusinessGame/Cells/StartCellDataConfig")]
    public class StartCellDataSO : CellDataSO
    {
        [SerializeField] private int salary = 200;

        public override CellType CellType => CellType.Start;
        public int Salary => salary;
    }
}