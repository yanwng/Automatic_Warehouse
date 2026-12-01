using Automatic_Warehouse.AuxiliaryClass;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Navigation.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Automatic_Warehouse.ViewModels
{
    public class MainViewModel:BindableBase
    {
        #region 字段属性
        private IRegionManager _regionManager;
        private IEventAggregator _eventAggregator;
        public string Title { get; set; } = "自动仓储";
        public string FunctionTitle { get; set; } = "自动仓储";

        public FuncInfo FunctionInfo { get; set; }

        #endregion

        #region 命令
        public DelegateCommand<string> Navigate { get; set; }
        #endregion


        public MainViewModel(IRegionManager regionManager,IEventAggregator eventAggregator)
        {
            //依赖注入
            _regionManager = regionManager;
            _eventAggregator = eventAggregator;

            //命令初始化
            Navigate = new DelegateCommand<string>(Navigate_Method);


            eventAggregator.GetEvent<FunctionTitleEvent>().Subscribe(ChangeFuncInfo,ThreadOption.UIThread);

            //初始化
            FunctionInfo = new FuncInfo { Title = "", Description = "" };
        }

        /// <summary>
        /// 更新功能区标题和描述
        /// </summary>
        /// <param name="info"></param>
        private void ChangeFuncInfo(FuncInfo info)
        {
            FunctionInfo.Title = info.Title;
            FunctionInfo.Description = info.Description;
        }

        #region 命令执行方法

        /// <summary>
        /// 执行导航
        /// </summary>
        /// <param name="viewName">导航到的页面名称</param>
        private void Navigate_Method(string viewName)
        {
            _regionManager.RequestNavigate("MainRegion", viewName);
        }

        #endregion
    }
}
