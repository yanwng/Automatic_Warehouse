using Automatic_Warehouse.AuxiliaryClass;
using Automatic_Warehouse.CustomControl;
using Automatic_Warehouse.Models;
using Automatic_Warehouse.Views;
using Automatic_Warehouse.Views.Region;
using Prism.Ioc;
using Prism.Unity;
using S7.Net;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Reflection;
using System.Windows;
using System.Windows.Controls.Primitives;

namespace Automatic_Warehouse
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        protected override Window CreateShell()
        {
            return Container.Resolve<MainView>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            //导航页面注册
            containerRegistry.RegisterForNavigation<WarehouseView>(); //仓库库位界面
            containerRegistry.RegisterForNavigation<OperationView>(); //操作界面
            containerRegistry.RegisterForNavigation<StatisticalChartView>(); //统计图表界面
            containerRegistry.RegisterForNavigation<CommunicationView>(); //通讯IO
            containerRegistry.RegisterForNavigation<SettingsView>(); //设置

            Dictionary<int, CellDetail> cells = new Dictionary<int, CellDetail>();
            for (int i = 1; i <= 54; i++)
            {
                //后期本地存储，读取PLC
                CellDetail cellDetail = new CellDetail() { SerialName = i, State = StateEnum.Empty, IsSelected = false, Duration = 0, InputTime = DateTime.Now };
                cells.Add(i, cellDetail);
            }

            //注册实体对象
            containerRegistry.RegisterInstance(cells);
            containerRegistry.RegisterInstance(new Config { InCellDuration = 0 });

            //注册PLC通讯
            try
            {

                Plc plc = new Plc(CpuType.S71500, "192.168.10.10", 0, 1);
                //plc.Open();
                containerRegistry.RegisterInstance(plc);
            }
            catch (Exception ex) 
            {
                MessageBox.Show("下位机未就绪");
                //Environment.Exit(0);
            }
           
        }
    }

}
