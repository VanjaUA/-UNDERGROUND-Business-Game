#region

using UnityEngine;

#endregion

namespace UndergroundBusinessGame.Gameplay
{
    public abstract class CellDataSO : ScriptableObject
    {
        [SerializeField] private string cellName;

        public string CellName => cellName;
        public abstract CellType CellType { get; }
    }
}