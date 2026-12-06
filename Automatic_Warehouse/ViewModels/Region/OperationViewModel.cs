using Automatic_Warehouse.AuxiliaryClass;
using Prism.Commands;
using Prism.Events;
using Prism.Navigation.Regions;
using S7.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Automatic_Warehouse.ViewModels.Region
{
    class OperationViewModel : INavigationAware
    {

        #region 字段属性
        private IEventAggregator _eventAggregator;

        private Plc _plc;

        public FuncInfo FunctionInfo { get; set; }

        #endregion

        #region 命令

        public DelegateCommand<string> WriteExecuteCoil { get; set; }
        public DelegateCommand<string> WriteResetCoil { get; set; }
        public DelegateCommand<string> Move { get; set; }

        #endregion


        public OperationViewModel(IEventAggregator eventAggregator, Plc plc)
        {
            //依赖注入
            _eventAggregator = eventAggregator;
            _plc = plc;

            //命令初始化
            WriteExecuteCoil = new DelegateCommand<string>(WriteExecuteCoil_Method);
            WriteResetCoil = new DelegateCommand<string>(WriteResetCoil_Method);
            Move = new DelegateCommand<string>(Move_Method);
            //初始化

            FunctionInfo = new FuncInfo() { Title = "手动操作", Description = "操作拉带与提升机" };
        }

        private void Move_Method(string direction)
        {
            uint value = (uint)_plc.Read("MD200");
            byte[] bytes = BitConverter.GetBytes(value);
            int currentPlace = BitConverter.ToInt32(bytes);

            switch (direction)
            {
                case "上":
                    {
                        if (currentPlace == 100) return;

                        currentPlace += 9;
                        if (currentPlace > 54)
                            return;
                        else
                            _plc.Write("MD200", currentPlace);
                    }
                    break;

                case "下":
                    {
                        if (currentPlace == 100) return;


                        currentPlace -= 9;
                        if (currentPlace <= 0)
                            return;
                        else
                            _plc.Write("MD200", currentPlace);
                    }
                    break;

                case "左":
                    {
                        if (currentPlace == 100)
                        {
                            _plc.Write("MD200", 1);
                            return;
                        }

                        if (currentPlace % 9 == 0) return;

                        currentPlace++;
                        if (currentPlace > 54)
                            return;
                        else
                            _plc.Write("MD200", currentPlace);
                    }

                    break;

                case "右":
                    {
                        if (currentPlace == 100) return;

                        currentPlace--;
                        if (currentPlace == 0)
                            _plc.Write("MD200", 100);
                        else if ((currentPlace+1)%9==1)
                        {
                            return;
                        }
                        else
                            _plc.Write("MD200", currentPlace);
                    }
                    break;

                case "回原": _plc.Write("MD200", 100); break;
            }
        }




        private async void WriteResetCoil_Method(string addr)
        {
            await _plc.WriteAsync(addr, false);
        }

        private async void WriteExecuteCoil_Method(string addr)
        {
            //await _plc.WriteAsync(addr,true);
            _plc.Write(addr, true);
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
