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
    public class IsSelectedConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if ((bool)value)
            {
                    //选中
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#fffffb"));
            }
            else
            {   //未选中
              return  new SolidColorBrush((Color)ColorConverter.ConvertFromString("#25334f"));
            }


        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
