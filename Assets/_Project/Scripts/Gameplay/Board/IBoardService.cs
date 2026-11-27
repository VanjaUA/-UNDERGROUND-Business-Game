#region

using System.Collections.Generic;

#endregion

namespace UndergroundBusinessGame.Gameplay
{
    public interface IBoardService
    {
        IReadOnlyList<CellPresenter> Cells { get; }
        void GenerateBoard();
        CellPresenter GetCell(int index);
    }
}