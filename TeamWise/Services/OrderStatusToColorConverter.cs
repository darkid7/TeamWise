using Avalonia.Data.Converters;
using Avalonia.Media;
using TeamWise.Models;
using System;
using System.Globalization;

namespace TeamWise.Services;

public class OrderStatusToColorConverter : IValueConverter
{
    public static OrderStatusToColorConverter Instance { get; } = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Pending => new SolidColorBrush(Colors.Orange),
                OrderStatus.InProgress => new SolidColorBrush(Colors.Blue),
                OrderStatus.Completed => new SolidColorBrush(Colors.Green),
                OrderStatus.Cancelled => new SolidColorBrush(Colors.Red),
                _ => new SolidColorBrush(Colors.Gray)
            };
        }
        return new SolidColorBrush(Colors.Gray);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}