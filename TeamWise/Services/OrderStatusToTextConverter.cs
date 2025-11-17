using Avalonia.Data.Converters;
using TeamWise.Models;
using System;
using System.Globalization;

namespace TeamWise.Services;

public class OrderStatusToTextConverter : IValueConverter
{
    public static OrderStatusToTextConverter Instance { get; } = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Pending => LocalizationService.Instance.StatusPending,
                OrderStatus.InProgress => LocalizationService.Instance.StatusInProgress,
                OrderStatus.Completed => LocalizationService.Instance.StatusCompleted,
                OrderStatus.Cancelled => LocalizationService.Instance.StatusCancelled,
                _ => status.ToString()
            };
        }
        return string.Empty;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}