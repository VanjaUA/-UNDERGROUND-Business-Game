#region

using UnityEngine;

#endregion

namespace UndergroundBusinessGame.Gameplay
{
    [CreateAssetMenu(fileName = "PropertyCellDataConfig", menuName = "UndergroundBusinessGame/Cells/PropertyCellDataConfig")]
    public class PropertyCellDataSO : CellDataSO
    {
        [SerializeField] private int price;
        [SerializeField] private int baseRent;
        [SerializeField] private Color groupColor = Color.white;

        public override CellType CellType => CellType.Property;
        public int Price => price;
        public int BaseRent => baseRent;
        public Color GroupColor => groupColor;
    }
}