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
        public WarehouseCell()
        {
            InitializeComponent();
        }




        /// <summary>
        /// 0-空闲
        /// 1-使用中
        /// 2-禁用
        /// </summary>
        public int State
        {
            get { return (int)GetValue(StateProperty); }
            set { SetValue(StateProperty, value); }
        }

        // Using a DependencyProperty as the backing store for State.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty StateProperty =
            DependencyProperty.Register(nameof(State), typeof(int), typeof(WarehouseCell), new PropertyMetadata(0));



        public bool IsSelected
        {
            get { return (bool)GetValue(IsSelectedProperty); }
            set { SetValue(IsSelectedProperty, value); }
        }

        // Using a DependencyProperty as the backing store for IsSelected.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty IsSelectedProperty =
            DependencyProperty.Register(nameof(IsSelected), typeof(bool), typeof(WarehouseCell), new PropertyMetadata(false));

        private void SelecteCell(object sender, MouseButtonEventArgs e)
        {
            IsSelected = !IsSelected;
        }
    }
}
