using Automatic_Warehouse.AuxiliaryClass;
using Automatic_Warehouse.Models;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Automatic_Warehouse.CustomControl
{
    /// <summary>
    /// WarehouseCell.xaml 的交互逻辑
    /// </summary>
    public partial class WarehouseCell : UserControl
    {
        private IEventAggregator _eventAggregator;
        public WarehouseCell(IEventAggregator eventAggregator)
        {
            InitializeComponent();
            _eventAggregator = eventAggregator;
        }


        /// <summary>
        /// 0-空闲
        /// 1-使用中
        /// 2-禁用
        /// </summary>
        private void SelecteCell(object sender, MouseButtonEventArgs e)
        {
            ((CellDetail)DataContext).IsSelected = !((CellDetail)DataContext).IsSelected;
            _eventAggregator.GetEvent<ClickCellEvent>().Publish((CellDetail)DataContext);
        }




    }
}
