using Automatic_Warehouse.AuxiliaryClass;
using Automatic_Warehouse.Models;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Navigation.Regions;
using S7.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Automatic_Warehouse.ViewModels
{
    public class MainViewModel : BindableBase
    {
        #region 字段属性
        private IRegionManager _regionManager;
        private IEventAggregator _eventAggregator;

        private Plc _plc;
        private Dictionary<int, CellDetail> _cells;
        public string Title { get; set; } = "自动仓储";
        public string FunctionTitle { get; set; } = "自动仓储";

        public FuncInfo FunctionInfo { get; set; }

        #endregion

        #region 命令
        public DelegateCommand<string> Navigate { get; set; }
        public DelegateCommand PlcCommunicationInit { get; set; }
        #endregion


        public MainViewModel(IRegionManager regionManager, IEventAggregator eventAggregator,Plc plc, Dictionary<int, CellDetail> cells)
        {
            //依赖注入
            _regionManager = regionManager;
            _eventAggregator = eventAggregator;
            _plc = plc;
            _cells = cells;

            //命令初始化
            Navigate = new DelegateCommand<string>(Navigate_Method);
            PlcCommunicationInit = new DelegateCommand(PlcCommunicationInit_Method);


            eventAggregator.GetEvent<FunctionTitleEvent>().Subscribe(ChangeFuncInfo, ThreadOption.UIThread);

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
        /// PLC通讯初始准备
        /// </summary>
        private void PlcCommunicationInit_Method()
        {
            Task.Run(async () =>
            {
                await Task.Delay(1000);
                while (true)
                {
                   bool isNeedSetPlace = (bool)_plc.Read("M30.0");
                   bool isNeedGetPlace = (bool)_plc.Read("M30.1");

                    if (isNeedSetPlace)
                    {
                        try
                        {

                            CellDetail emptyPalce = _cells.Values.First(cell => cell.State == StateEnum.Empty);
                            _plc.Write("MD32", emptyPalce.SerialName);
                            _plc.Write("M30.0", false);
                            _cells.TryGetValue(emptyPalce.SerialName,out CellDetail cell);
                            cell.State = StateEnum.Full;
                            cell.InputTime = DateTime.Now;
                        }
                        catch (Exception ex) 
                        {
                            MessageBox.Show("仓库位已满"); 
                        }
                        
                    }

                    if (isNeedGetPlace&&_cells.Values.Where(cell=>cell.State==StateEnum.Full).Count()>3)
                    {
                        try
                        {

                            CellDetail fullPalce = _cells.Values.OrderBy(ce=>ce.InputTime).First(cell => cell.State == StateEnum.Full);
                            _plc.Write("MD36", fullPalce.SerialName);
                            _plc.Write("M30.1", false);
                            _cells.TryGetValue(fullPalce.SerialName, out CellDetail cell);
                            cell.State = StateEnum.Empty;
                            
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("仓库位已空");
                        }

                    }

                }

            });
        }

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
