using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace Automatic_Warehouse.AuxiliaryClass.Converters
{
    public class PlcHeartConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool heart = (bool)value;

            if ((string)parameter == "color")
            {
                if (heart) 
                {
                    return Brushes.Green;
                }
                else
                {
                    return Brushes.Red;
                }
            }


            if ((string)parameter == "text")
            {
                if (heart)
                {
                    return "系统就绪";
                }
                else
                {
                    return "系统中断";
                }
            }

            return null;

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
