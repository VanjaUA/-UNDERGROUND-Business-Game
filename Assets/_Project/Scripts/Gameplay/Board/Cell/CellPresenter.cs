#region

using UnityEngine;

#endregion

namespace UndergroundBusinessGame.Gameplay
{
    public class CellPresenter
    {
        public CellModel Model { get; }
        public CellView View { get; }

        public CellPresenter(CellModel model, CellView view)
        {
            Model = model;
            View = view;
            InitializeView();
        }

        private void InitializeView()
        {
            switch (Model.Data)
            {
                case PropertyCellDataSO propertyData:
                    View.SetColor(propertyData.GroupColor);
                    break;
                case StartCellDataSO:
                    View.SetColor(Color.green);
                    break;
                case TaxCellDataSO:
                    View.SetColor(Color.red);
                    break;
                case SpecialCellDataSO:
                    View.SetColor(Color.yellow);
                    break;
                default:
                    View.SetColor(Color.gray);
                    break;
            }
        }
    }
}