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
    public class StateToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            StateEnum state = (StateEnum)value;
            switch (state)
            {
                case StateEnum.Empty: return "空闲中";
                case StateEnum.Full: return "使用中";
                case StateEnum.EmptyDis: return "无料禁用中";
                case StateEnum.FullDis: return "有料禁用中";
                default: return "Error";
            }

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
