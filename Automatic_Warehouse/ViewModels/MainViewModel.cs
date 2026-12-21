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
using System.Windows.Threading;

namespace Automatic_Warehouse.ViewModels
{
    public class MainViewModel : BindableBase
    {
        #region 字段属性
        private IRegionManager _regionManager;
        private IEventAggregator _eventAggregator;

        public bool AllowInput { get; set; } = false;
        public bool AllowOutput { get; set; } = false;

        private string systemTime;

        public string SystemTime
        {
            get { return systemTime; }
            set { SetProperty(ref systemTime, value); }
        }



        private Plc _plc;
        public Config AppConfig { get; set; }


        private bool plcHeart = false;
        public bool PlcHeart { get { return plcHeart; } set { SetProperty(ref plcHeart, value); } }

        private bool IsAlive = false;
        private Dictionary<int, CellDetail> _cells;
        public string Title { get; set; } = "自动仓储";
        public string FunctionTitle { get; set; } = "自动仓储";

        public FuncInfo FunctionInfo { get; set; }


        public Queue<CellDetail> OutQueue { get; set; } = new Queue<CellDetail>();
        public Queue<CellDetail> InputQueue { get; set; } = new Queue<CellDetail>();


        #endregion

        #region 命令
        public DelegateCommand<string> Navigate { get; set; }
        public DelegateCommand PlcCommunicationInit { get; set; }
        #endregion


        public MainViewModel(IRegionManager regionManager, IEventAggregator eventAggregator, 
            Config config,
            Plc plc, Dictionary<int, CellDetail> cells)
        {
            //依赖注入
            _regionManager = regionManager;
            _eventAggregator = eventAggregator;
            _plc = plc;
            _cells = cells;
            AppConfig = config;

            //命令初始化
            Navigate = new DelegateCommand<string>(Navigate_Method);
            PlcCommunicationInit = new DelegateCommand(PlcCommunicationInit_Method);


            _eventAggregator.GetEvent<FunctionTitleEvent>().Subscribe(ChangeFuncInfo, ThreadOption.UIThread);
            _eventAggregator.GetEvent<OutQueueEvent>().Subscribe(UpdataOutQueue);
            _eventAggregator.GetEvent<InputQueueEvent>().Subscribe(UpdataInputQueue);
            _eventAggregator.GetEvent<InOutStateEvent>().Subscribe(UpdataInOutState);

            //初始化
            FunctionInfo = new FuncInfo { Title = "", Description = "" };

            #region 刷新时间和仓库存放货物时长定时器
            var timer = new DispatcherTimer();
            timer.Tick += FlushData;
            timer.Interval = TimeSpan.FromMilliseconds(1000);
            timer.Start();
            #endregion
        }

        private void UpdataInOutState(bool[] states)
        {
            AllowInput = states[0];
            AllowOutput = states[1];
        }

        private void UpdataInputQueue(Queue<CellDetail> queue)
        {
            InputQueue = queue;
        }

        /// <summary>
        /// 更新需要出站队列
        /// </summary>
        /// <param name="queue">选择需要出站的队列</param>
        private void UpdataOutQueue(Queue<CellDetail> queue)
        {
            OutQueue = queue;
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
        /// PLC通讯初始化
        /// </summary>
        private void PlcCommunicationInit_Method()
        {
            //PLC取放料通讯
            Task.Run(async () =>
            {

                SetAndGetCell();
            }

            );

            //PLC心跳
            Task.Run(async () =>
            {
                PlcHeartMethod();
            });

            

        }

        private async void PlcHeartMethod()
        {
            int count = 0;
            while (true)
            {
                await Task.Delay(1000);

                try
                {
                    _plc.Open();
                }
                catch
                {
                    continue;
                }

                ushort flag = (ushort)_plc.Read("MW300");
                if (flag == 99)
                {
                    _plc.Write("MW300", 0);
                    count = 0;
                    Application.Current.Dispatcher.Invoke(() => { PlcHeart = true; });
                    if (IsAlive == false)
                    {
                        Task.Run(() => { SetAndGetCell(); });
                        //MessageBox.Show("PLC已重连");
                    }
                }
                else
                {
                    count++;
                }

                if (count != 0)
                {
                    Application.Current.Dispatcher.Invoke(() => { PlcHeart = false; });
                }

            }
        }

        /// <summary>
        /// 取放物品通信
        /// </summary>
        private async void SetAndGetCell()
        {
            IsAlive = true;
            try
            {
                while (true)
                {
                    await Task.Delay(AppConfig.ScanInterval);
                    bool isNeedSetPlace = (bool)_plc.Read("M30.0");
                    bool isNeedGetPlace = (bool)_plc.Read("M30.1");

                    if (isNeedSetPlace && AllowInput)
                    {
                        try
                        {
                            CellDetail emptyPalce;

                            if (InputQueue.Count > 0)
                            {
                                try
                                {

                                    while (true)
                                    {
                                        emptyPalce = InputQueue.Dequeue();
                                        if (emptyPalce.State == StateEnum.Empty)
                                            break;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    continue;
                                }
                            }
                            else
                            {
                                emptyPalce = _cells.Values.OrderBy(cell=>cell.InputTime).First(cell => cell.State == StateEnum.Empty);
                            }

                            _plc.Write("MD32", emptyPalce.SerialName);
                            _plc.Write("M30.0", false);
                            _cells.TryGetValue(emptyPalce.SerialName, out CellDetail cell);
                            cell.State = StateEnum.Full;
                            cell.InputTime = DateTime.Now;

                            _eventAggregator.GetEvent<UpdataStatisticalEvent>().Publish(1);
                        }
                        catch (Exception ex)
                        {
                            //MessageBox.Show("仓库位已满");
                        }

                    }
                    try
                    {
                        if (isNeedGetPlace && AllowOutput && _cells.Values.Where(cell => cell.State == StateEnum.Full&&cell.Duration>AppConfig.InCellDuration).Count() > 0)
                        {

                            CellDetail fullPalce;
                            if (OutQueue.Count > 0)
                            {
                                try
                                {

                                    while (true)
                                    {
                                        fullPalce = OutQueue.Dequeue();
                                        if (fullPalce.State == StateEnum.Full)
                                            break;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    continue;
                                }
                            }
                            else
                            {

                                fullPalce = _cells.Values.OrderBy(cell => cell.InputTime).First(cell=>cell.State == StateEnum.Full && cell.Duration > AppConfig.InCellDuration);
                            }
                            _plc.Write("MD36", fullPalce.SerialName);
                            _plc.Write("M30.1", false);
                            _cells.TryGetValue(fullPalce.SerialName, out CellDetail cell);
                            cell.State = StateEnum.Empty;
                            _eventAggregator.GetEvent<UpdataStatisticalEvent>().Publish(-1);
                        }
                    }
                    catch (Exception ex)
                    {
                        //MessageBox.Show("仓库位已空");
                    }

                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }
            finally
            {
                IsAlive = false;
            }

        }

        private void FlushData(object? sender, EventArgs e)
        {
            SystemTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            foreach (CellDetail cell in _cells.Values)
            {
                if (cell.State == StateEnum.Empty || cell.State == StateEnum.EmptyDis || cell.InputTime.Year < DateTime.Now.Year)
                    continue;
                TimeSpan timeSpan = DateTime.Now - cell.InputTime;
                cell.Duration = timeSpan.TotalMinutes;
            }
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
