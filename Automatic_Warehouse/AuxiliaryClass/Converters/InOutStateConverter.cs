using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Automatic_Warehouse.AuxiliaryClass.Converters
{
    public class InOutStateConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool allow = (bool)value;
            
            //parameter 0是入库，1是出库
            if ((string)parameter == "0")
            {
                if (allow)
                {
                    return "允许入库";
                }
                else
                {
                    return "禁止入库";
                }
            }
            else
            {
                if (allow)
                {
                    return "允许出库";
                }
                else
                {
                    return "禁止出库";
                }
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
