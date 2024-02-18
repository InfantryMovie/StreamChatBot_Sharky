using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows;

namespace ChatBot_Sharky.ViewModel
{
    public class ProgressBarValueConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            double value = (double)values[0];
            double maximum = (double)values[1];
            double minimum = (double)values[2];

            // Вычисляем относительную ширину прогресс-бара на основе текущего значения, минимума и максимума значения
            double relativeWidth = (value - minimum) / (maximum - minimum);

            // Ограничиваем значение прогресса в пределах от 0 до 1
            if (relativeWidth < 0) relativeWidth = 0;
            if (relativeWidth > 1) relativeWidth = 1;

            return relativeWidth * ((FrameworkElement)values[3]).ActualWidth;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
