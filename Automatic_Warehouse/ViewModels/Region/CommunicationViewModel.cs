using Automatic_Warehouse.AuxiliaryClass;
using Automatic_Warehouse.Models;
using Prism.Events;
using Prism.Navigation.Regions;
using S7.Net;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Automatic_Warehouse.ViewModels.Region
{
    class CommunicationViewModel : INavigationAware
    {

        #region 字段属性
        private IEventAggregator _eventAggregator;

        public FuncInfo FunctionInfo { get; set; }

        private Plc _plc;

        private Config AppConfig { get; set; }
        public ObservableCollection<SinglePoint> SinglePoints { get; set; } = new ObservableCollection<SinglePoint>();

        string[] names = new string[20];
        string[] names2 = new string[20];
        #endregion

        #region 命令
        #endregion


        public CommunicationViewModel(IEventAggregator eventAggregator, Plc plc,Config config)
        {
            AppConfig = config;
            names[0] = "进料口有料感应";
            names[1] = "进料口到位感应";
            names[2] = "挪移机构左移到位感应";
            names[3] = "挪移机构中位到位感应";
            names[4] = "挪移机构右移到位感应";
            names[5] = "卸料有料感应1";
            names[6] = "卸料有料感应2";
            names[7] = "提升机移动信号";
            names[8] = "挪移机构抬升中信号";
            names[9] = "启动按钮";
            names[10] = "复位按钮";
            names[11] = "停止按钮";
            names[12] = "急停信号";
            names[13] = "自动";
            names[14] = "手动";
            names[15] = "卸料中间到位感应";
            names[16] = "卸料右伸出位感应";
            names[17] = "卸料左伸出到位感应";
            names[18] = "卸料抬升到位感应";
            names[19] = "卸料提升机移动信号";

            names2[0] = "进料拉带1";
            names2[1] = "进料拉带2";
            names2[2] = "挪移机构左移";
            names2[3] = "挪移机构右移";
            names2[4] = "挪移机构抬升";
            names2[5] = "卸料拉带1";
            names2[6] = "卸料拉带2";
            names2[7] = "启动信号灯";
            names2[8] = "复位信号灯";
            names2[9] = "停止信号灯";
            names2[10] = "产料执行器";
            names2[11] = "出料执行器";
            names2[12] = "卸料左气缸";
            names2[13] = "卸料右气缸";
            names2[14] = "卸料抬升气缸";

            //依赖注入
            _eventAggregator = eventAggregator;
            _plc = plc;


            //初始化
            FunctionInfo = new FuncInfo() { Title = "通讯IO", Description = "西门子PLC通讯状态" };

            Task.Run(async () =>
            {
                while (true)
                {
                    await Task.Delay(AppConfig.ScanInterval);
                    try
                    {

                        uint resoult = (uint)_plc.Read("DB13.DBD0");
                        byte[] bytes = BitConverter.GetBytes(resoult).Reverse().ToArray();
                        int index = 0;
                        for (int j = 0; j < 4; j++)
                        {
                            for (int i = 0; i < 8; i++)
                            {
                                if (index >= 20)
                                    continue;
                                byte va = bytes[j];
                                bool re = (va & (1 << i)) != 0;

                                if (SinglePoints.Where(p => p.Name == names[index]).Count() == 0)
                                {
                                    Application.Current.Dispatcher.Invoke(() =>
                                    {
                                        SinglePoints.Add(new SinglePoint { Name = names[index], Value = re });
                                    });

                                }
                                else
                                {
                                    Application.Current.Dispatcher.Invoke(() => { SinglePoints.Where(p => p.Name == names[index]).First().Value = re; });
                                }

                                index++;

                            }
                        }

                    }
                    catch
                    {

                    }

                    try
                    {

                        uint resoult = (uint)_plc.Read("DB13.DBD4");
                        byte[] bytes = BitConverter.GetBytes(resoult).Reverse().ToArray();
                        int index = 0;
                        for (int j = 0; j < 4; j++)
                        {
                            for (int i = 0; i < 8; i++)
                            {
                                if (index > 14)
                                    continue;
                                byte va = bytes[j];
                                bool re = (va & (1 << i)) != 0;

                                if (SinglePoints.Where(p => p.Name == names2[index]).Count() == 0)
                                {
                                    Application.Current.Dispatcher.Invoke(() =>
                                    {
                                        SinglePoints.Add(new SinglePoint { Name = names2[index], Value = re });
                                    });

                                }
                                else
                                {
                                    Application.Current.Dispatcher.Invoke(() => { SinglePoints.Where(p => p.Name == names2[index]).First().Value = re; });
                                }
                                index++;

                            }
                        }

                    }
                    catch
                    {

                    }
                }
            });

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
