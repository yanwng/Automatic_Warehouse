using Automatic_Warehouse.AuxiliaryClass;
using Prism.Commands;
using Prism.Events;
using Prism.Navigation;
using Prism.Navigation.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Automatic_Warehouse.ViewModels.Region
{
    class WarehouseViewModel : INavigationAware
    {
        #region 字段属性
        private IEventAggregator _eventAggregator;

        public FuncInfo FunctionInfo { get; set; }

        #endregion

        #region 命令
        #endregion


        public WarehouseViewModel( IEventAggregator eventAggregator)
        {
            //依赖注入
            _eventAggregator = eventAggregator;

            //初始化
            FunctionInfo = new FuncInfo() { Title = "库位管理", Description = "出入库管理，操作库位状态" };
        }


        public WarehouseViewModel()
        {
            
        }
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
