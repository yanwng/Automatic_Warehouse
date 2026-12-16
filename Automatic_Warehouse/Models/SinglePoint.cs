using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Automatic_Warehouse.Models
{
    public class SinglePoint:BindableBase
    {
		private string name;

		public string Name
		{
			get { return name; }
			set { SetProperty(ref name, value); }
		}

		private bool value;

		public bool Value
		{
			get { return value; }
			set { SetProperty(ref this.value, value); }
		}


	}
}
