using Automatic_Warehouse.AuxiliaryClass;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Automatic_Warehouse.Models
{
    public class CellDetail:BindableBase
    {
        private int serialName;
        public int SerialName { get { return serialName; } set { SetProperty(ref serialName, value); } }
        private StateEnum state;
        public StateEnum State { get { return state; } set { SetProperty(ref state, value); } }
        private DateTime inputTime;
        public DateTime InputTime { get { return inputTime; } 
            set { 
                SetProperty(ref inputTime, value); } }
        private DateTime outputTime;
        public DateTime OutputTime { get { return outputTime; } set { SetProperty(ref outputTime, value); } }
        private bool isSelected;
        public bool IsSelected { get { return isSelected; } set { SetProperty(ref isSelected, value); } }
        private double duration;
        public double Duration { get { return duration; } set { SetProperty(ref duration, value); } }

    }
}
