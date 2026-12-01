using Automatic_Warehouse.Views;
using Automatic_Warehouse.Views.Region;
using Prism.Ioc;
using Prism.Unity;
using System.Configuration;
using System.Data;
using System.Windows;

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
           
        }
    }

}
