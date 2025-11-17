using Avalonia.Data.Converters;
using TeamWise.Models;
using System;
using System.Globalization;

namespace TeamWise.Services;

public class OrderProgressToTextConverter : IValueConverter
{
    public static OrderProgressToTextConverter Instance { get; } = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is OrderProgress progress)
        {
            return progress switch
            {
                OrderProgress.NewOrder => LocalizationService.Instance.ProgressNewOrder,
                OrderProgress.Preview => LocalizationService.Instance.ProgressPreview,
                OrderProgress.InPreparation => LocalizationService.Instance.ProgressInPreparation,
                OrderProgress.InProgress => LocalizationService.Instance.ProgressInProgress,
                OrderProgress.Finalized => LocalizationService.Instance.ProgressFinalized,
                OrderProgress.Shipped => LocalizationService.Instance.ProgressShipped,
                _ => progress.ToString()
            };
        }
        return string.Empty;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}