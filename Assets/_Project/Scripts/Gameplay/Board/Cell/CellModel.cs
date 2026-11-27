namespace UndergroundBusinessGame.Gameplay
{
    public class CellModel
    {
        public int Index { get; }
        public CellDataSO Data { get; }
        public CellType CellType { get; }
        public string CellName { get; }

        public CellModel(int index, CellDataSO data)
        {
            Index = index;
            Data = data;

            if (data != null)
            {
                CellType = data.CellType;
                CellName = data.CellName;
            }
            else
            {
                CellType = CellType.Empty;
                CellName = "Empty";
            }
        }
    }
}