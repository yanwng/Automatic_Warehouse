using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Automatic_Warehouse.AuxiliaryClass
{
    public class FuncInfo:BindableBase
    {
        private string title;

        public string Title
        {
            get { return title; }
            set { SetProperty(ref title, value); }
        }


        private string description;

        public string Description
        {
            get { return description; }
            set { SetProperty(ref description, value); }
        }


       

    }
}
