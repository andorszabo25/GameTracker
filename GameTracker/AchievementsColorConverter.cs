using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameTracker
{
    class AchievementsColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            double progress = (double)value;

            return progress <= 0.25 ? Colors.Red
                : progress > 0.25 && progress <= 0.5 ? Colors.Yellow
                : progress < 0.5 && progress <= 0.75 ? Colors.YellowGreen
                : Colors.Green;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}
