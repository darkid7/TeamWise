using System.ComponentModel;

namespace TeamWise.Models;

public class OrderProduct : INotifyPropertyChanged
{
    private string _productName = string.Empty;
    private string _productDetails = string.Empty;

    public string ProductName
    {
        get => _productName;
        set { _productName = value; OnPropertyChanged(nameof(ProductName)); }
    }

    public string ProductDetails
    {
        get => _productDetails;
        set { _productDetails = value; OnPropertyChanged(nameof(ProductDetails)); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}