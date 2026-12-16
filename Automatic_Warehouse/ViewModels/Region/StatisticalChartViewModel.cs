using Automatic_Warehouse.AuxiliaryClass;
using Automatic_Warehouse.Models;
using LiveChartsCore;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using Prism.Events;
using Prism.Mvvm;
using Prism.Navigation.Regions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Automatic_Warehouse.ViewModels.Region
{
    class StatisticalChartViewModel :BindableBase, INavigationAware
    {

        #region 字段属性
        private IEventAggregator _eventAggregator;

        public ObservableCollection<ISeries> InOutSeries { get; set; }
        public ObservableCollection<Axis> XAxisSeries { get; set; }
        public ObservableCollection<Axis> YAxisSeries { get; set; }

        private ISeries<PieDataModel>[] pieSeries;

        public ISeries<PieDataModel>[] PieSeries
        {
            get { return pieSeries; }
            set { SetProperty(ref pieSeries, value); }
        }

        Dictionary<int, CellDetail> _cells;

        public PieDataModel EmptyModel { get; set; } 
        public PieDataModel FullModel { get; set; }


        private ObservableCollection<int> InValues = new ObservableCollection<int> { 0 };
        private ObservableCollection<int> OutValues = new ObservableCollection<int> { 0 };
        private ObservableCollection<string> XAxisLabels = new ObservableCollection<string> { DateTime.Now.Minute+"" };
        public FuncInfo FunctionInfo { get; set; }

        #endregion

        #region 命令
        #endregion


        public StatisticalChartViewModel(IEventAggregator eventAggregator, Dictionary<int, CellDetail> cells)
        {
            //依赖注入
            _eventAggregator = eventAggregator;
            _cells = cells;

            //初始化
            FunctionInfo = new FuncInfo() { Title = "图表统计", Description = "库位占用，占用比例统计" };
            EmptyModel = new PieDataModel {Name = "剩余比例", Ratio = cells.Values.Where(ce=>ce.State==StateEnum.Empty||ce.State==StateEnum.EmptyDis).Count() };
            FullModel = new PieDataModel {Name = "使用比例", Ratio = cells.Values.Where(ce=>ce.State==StateEnum.Full||ce.State==StateEnum.FullDis).Count()  };


            PieSeries = new PieSeries<PieDataModel>[]
            {
                 new PieSeries<PieDataModel>
                {
                    Values = new PieDataModel[]{EmptyModel},
                    Mapping = (item,index)=>{return new LiveChartsCore.Kernel.Coordinate(0,item.Ratio); },
                    Name = "剩余库位"
                },
                new PieSeries<PieDataModel>
                {
                    Values = new PieDataModel[]{FullModel},
                    Mapping = (item,index)=>{return new LiveChartsCore.Kernel.Coordinate(0,item.Ratio); },
                    Name = "已使用库位",
                    
                } 

            };

            InOutSeries = new ObservableCollection<ISeries>
            {
                new ColumnSeries<int>
                {
                    Name = "入库数量",
                    Values =InValues,
                    ShowDataLabels = true,
                    MaxBarWidth = 50,
                },
                new ColumnSeries<int>
                {
                    Name = "出库数量",
                    Values =OutValues,
                    ShowDataLabels = true,
                    MaxBarWidth=50,
                }
            };

            XAxisSeries = new ObservableCollection<Axis>
            {
                new Axis
                {
                    Labels = XAxisLabels,
                    
                }
            };

            YAxisSeries = new ObservableCollection<Axis>
            {
                new Axis
                {
                    MinLimit = 0,
                    MaxLimit = 10

                }
            };

            _eventAggregator.GetEvent<UpdataStatisticalEvent>().Subscribe(UpdataStatistcal, ThreadOption.UIThread);
        }

        private void UpdataStatistcal(int count)
        {
            FullModel.Ratio = _cells.Values.Where(ce => ce.State == StateEnum.Full || ce.State == StateEnum.FullDis).Count();
            EmptyModel.Ratio = _cells.Values.Where(ce => ce.State == StateEnum.Empty || ce.State == StateEnum.EmptyDis).Count();
            string minute = DateTime.Now.Minute + "";
            if (count > 0)
            {
                ColumnSeries<int> series = (ColumnSeries<int>)InOutSeries[0];
                //入库
                if (InValues.Count() < 12)
                {
                    if (!XAxisLabels.Contains(minute))
                    {
                        InValues.Add(1);
                        OutValues.Add(0);

                        XAxisLabels.Add(minute);
                    }
                    else
                    {
                        InValues[InValues.Count - 1] += 1;
                    }
                }
                else
                {
                    if (!XAxisLabels.Contains(minute))
                    {
                        InValues.Append(1);
                        OutValues.Append(0);
                        InValues.RemoveAt(0);
                        OutValues.RemoveAt(0);

                        XAxisLabels.Append(minute);
                        XAxisLabels.RemoveAt(0);
                    }
                    else
                    {
                        InValues[InValues.Count - 1] += 1;
                    }
                }
            }
            else
            {
                ColumnSeries<int> series = (ColumnSeries<int>)InOutSeries[1];
                //出库
             
                if (OutValues.Count() < 12)
                {
                    if (!XAxisLabels.Contains(minute))
                    {
                        InValues.Add(0);
                        OutValues.Add(1);

                        XAxisLabels.Add(minute);
                    }
                    else
                    {
                        OutValues[OutValues.Count - 1] += 1;
                    }
                }
                else
                {
                    if (!XAxisLabels.Contains(minute))
                    {

                        InValues.Append(0);
                        OutValues.Append(1);
                        InValues.RemoveAt(0);
                        OutValues.RemoveAt(0);

                        XAxisLabels.Append(minute);
                        XAxisLabels.RemoveAt(0);
                    }
                    else
                    {
                        OutValues[InValues.Count - 1] += 1;
                    }
                }
            }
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
