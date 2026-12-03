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
        Dictionary<int, CellDetail> cells = new Dictionary<int, CellDetail>();

        #endregion

        #region 命令
        public DelegateCommand<object> InitCell { get; set; }

        #endregion


        public WarehouseViewModel( IEventAggregator eventAggregator,IContainerProvider containerProvider)
        {
            //依赖注入
            _eventAggregator = eventAggregator;
            _containerProvider = containerProvider;

            //命令初始化
            InitCell = new DelegateCommand<object>(InitCell_Method);

            //初始化
            FunctionInfo = new FuncInfo() { Title = "库位管理", Description = "出入库管理，操作库位状态" };
            _eventAggregator.GetEvent<ClickCellEvent>().Subscribe(UpdataSelectCellDetail_Method,ThreadOption.UIThread);
        }

        private void UpdataSelectCellDetail_Method(CellDetail cellDetail)
        {
            ClickInfo = cellDetail;
        }

        #region 命令执行方法
        private void InitCell_Method(object uniformGrid)
        {
         
            //Random random = new Random();
            //for (int i = 0; i < 54; i++)
            //{
            //    WarehouseCell warehouseCell = _containerProvider.Resolve<WarehouseCell>();
            //    //后期本地存储，读取PLC
            //    CellDetail cellDetail = new CellDetail() { SerialName=i,State=random.Next(0,3),IsSelected=false,Duration=0,InputTime=DateTime.Now};
            //    warehouseCell.DataContext = cellDetail;
            //    uniformGrid.Children.Add(warehouseCell);
            //}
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
