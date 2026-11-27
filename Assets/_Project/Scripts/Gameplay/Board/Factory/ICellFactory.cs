#region

using UnityEngine;

#endregion

namespace UndergroundBusinessGame.Gameplay
{
    public interface ICellFactory
    {
        CellPresenter Create(CellDataSO cellData, int index, Vector3 position, Transform parent);
    }
}