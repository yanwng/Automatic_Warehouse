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
    public class StateConverter : IValueConverter
    {
        /// 0-空闲 
        /// 1-使用中
        /// 2-禁用
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            StateEnum state = (StateEnum)value;
            switch (state)
            {
                case StateEnum.Empty: return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8b9bcc"));
                case StateEnum.Full: return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#30426b"));
                case StateEnum.EmptyDis: 
                case StateEnum.FullDis: return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#9B2423"));
                default: return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
