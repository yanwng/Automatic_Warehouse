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
    class SettingsViewModel : INavigationAware
    {

        #region 字段属性
        private IEventAggregator _eventAggregator;

        public Config AppConfig { get; set; }


        public FuncInfo FunctionInfo { get; set; }

        #endregion

        #region 命令
        #endregion


        public SettingsViewModel(IEventAggregator eventAggregator ,Config config)
        {
            //依赖注入
            _eventAggregator = eventAggregator;
            AppConfig = config;

            //初始化
            FunctionInfo = new FuncInfo() { Title = "设置", Description = "工艺参数与常用设置项" };
        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return false;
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
