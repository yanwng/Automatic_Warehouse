using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Automatic_Warehouse.Models
{
    public class PieDataModel:BindableBase
    {
        public string Name { get; set; }

        public int Total { get; set; }


        private double ratio;

        public double Ratio
        {
            get { return ratio; }
            set { SetProperty(ref ratio, value); }
        }

    


    }
}
