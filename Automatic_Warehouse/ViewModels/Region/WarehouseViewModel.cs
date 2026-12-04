using Automatic_Warehouse.AuxiliaryClass;
using Automatic_Warehouse.CustomControl;
using Automatic_Warehouse.Models;
using Prism.Commands;
using Prism.Events;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Navigation;
using Prism.Navigation.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace Automatic_Warehouse.ViewModels.Region
{
    class WarehouseViewModel : BindableBase, INavigationAware
    {
        #region 字段属性
        private IEventAggregator _eventAggregator;
        private IContainerProvider _containerProvider;

        public FuncInfo FunctionInfo { get; set; }

        private CellDetail clickInfo;
        public CellDetail ClickInfo { get { return clickInfo; } set { SetProperty(ref clickInfo, value); } }

        //后期读取PLC状态或读取本地存储文件
        Dictionary<int, CellDetail> cells;

        #endregion

        #region 命令
        public DelegateCommand<UniformGrid> InitCell { get; set; }
        public DelegateCommand AllSelect { get; set; }
        public DelegateCommand ClearSelect { get; set; }
        public DelegateCommand EnableCell { get; set; }
        public DelegateCommand DisableCell { get; set; }

        #endregion


        public WarehouseViewModel(IEventAggregator eventAggregator, IContainerProvider containerProvider, Dictionary<int, CellDetail> cells)
        {
            //依赖注入
            _eventAggregator = eventAggregator;
            _containerProvider = containerProvider;
            this.cells = cells;

            //命令初始化
            InitCell = new DelegateCommand<UniformGrid>(InitCell_Method);
            AllSelect = new DelegateCommand(AllSelect_Method);
            ClearSelect = new DelegateCommand(ClearSelect_Method);
            EnableCell = new DelegateCommand(EnableCell_Method);
            DisableCell = new DelegateCommand(DisableCell_Method);

            //初始化
            FunctionInfo = new FuncInfo() { Title = "库位管理", Description = "出入库管理，操作库位状态" };
            _eventAggregator.GetEvent<ClickCellEvent>().Subscribe(UpdataSelectCellDetail_Method, ThreadOption.UIThread);
        }



        private void UpdataSelectCellDetail_Method(CellDetail cellDetail)
        {
            ClickInfo = cellDetail;
        }

        #region 命令执行方法

        private void InitCell_Method(UniformGrid uniformGrid)
        {
            if (uniformGrid.Children.Count != 0) return;

            foreach (int key in cells.Keys.ToArray().OrderBy(key => key))
            {


                if (cells.TryGetValue(key, out CellDetail value))
                {
                    WarehouseCell warehouseCell = _containerProvider.Resolve<WarehouseCell>();
                    warehouseCell.DataContext = value;
                    uniformGrid.Children.Add(warehouseCell);
                }

            }
        }

        private void AllSelect_Method()
        {
            foreach (CellDetail cellDetail in cells.Values)
            {
                cellDetail.IsSelected = true;
            }
        }

        private void ClearSelect_Method()
        {
            foreach (CellDetail cellDetail in cells.Values)
            {
                cellDetail.IsSelected = false;
            }
        }

        private void EnableCell_Method()
        {
            foreach (CellDetail cellDetail in cells.Values.Where(cellDetail => cellDetail.IsSelected == true &&
                (cellDetail.State == StateEnum.FullDis || cellDetail.State == StateEnum.EmptyDis)))
            {
                if (cellDetail.State == StateEnum.FullDis)
                {
                    cellDetail.State = StateEnum.Full;
                }
                else
                {
                    cellDetail.State = StateEnum.Empty;
                }
            }
        }

        private void DisableCell_Method()
        {
            foreach (CellDetail cellDetail in cells.Values.Where(cellDetail => cellDetail.IsSelected == true &&
                (cellDetail.State == StateEnum.Full || cellDetail.State == StateEnum.Empty)))
            {
                if (cellDetail.State == StateEnum.Empty)
                {
                    cellDetail.State = StateEnum.EmptyDis;
                }
                else
                {
                    cellDetail.State = StateEnum.FullDis;
                }
            }
        }

        #endregion

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {

        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            _eventAggregator.GetEvent<FunctionTitleEvent>().Publish(FunctionInfo);
        }
    }
}
