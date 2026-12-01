using Automatic_Warehouse.AuxiliaryClass;
using Prism.Events;
using Prism.Navigation.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Automatic_Warehouse.ViewModels.Region
{
    class CommunicationViewModel : INavigationAware
    {

        #region 字段属性
        private IEventAggregator _eventAggregator;

        public FuncInfo FunctionInfo { get; set; }

        #endregion

        #region 命令
        #endregion


        public CommunicationViewModel(IEventAggregator eventAggregator)
        {
            //依赖注入
            _eventAggregator = eventAggregator;

            //初始化
            FunctionInfo = new FuncInfo() { Title = "通讯IO", Description = "西门子PLC通讯状态" };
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
