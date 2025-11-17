using Avalonia.Data.Converters;
using Avalonia.Media;
using TeamWise.Models;
using System;
using System.Globalization;

namespace TeamWise.Services;

public class OrderProgressToColorConverter : IValueConverter
{
    public static OrderProgressToColorConverter Instance { get; } = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is OrderProgress progress)
        {
            return progress switch
            {
                OrderProgress.NewOrder => new SolidColorBrush(Colors.Gray),
                OrderProgress.Preview => new SolidColorBrush(Colors.Orange),
                OrderProgress.InPreparation => new SolidColorBrush(Colors.Blue),
                OrderProgress.InProgress => new SolidColorBrush(Colors.Purple),
                OrderProgress.Finalized => new SolidColorBrush(Colors.Green),
                OrderProgress.Shipped => new SolidColorBrush(Colors.Teal),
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