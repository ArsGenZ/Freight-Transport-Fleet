using System.Windows;
using FreightTransportFleet.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF.Views.Dialogs;

/// <summary>
/// Диалог добавления/редактирования транзакции заправки.
/// </summary>
public partial class FuelTransactionDialog : Window
{
    private readonly FuelTransactionViewModel _vm;

    public FuelTransactionDialog()
    {
        InitializeComponent();
        _vm = App.Services.GetRequiredService<FuelTransactionViewModel>();
        DataContext = _vm;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var item = _vm.SelectedItem;
        if (item == null) return;

        // Валидация обязательных полей
        if (item.VehicleId == 0)
        {
            MessageBox.Show("Выберите транспортное средство", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (item.DriverId == 0)
        {
            MessageBox.Show("Выберите водителя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (item.FuelDate == default)
        {
            MessageBox.Show("Укажите дату заправки", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(item.FuelType))
        {
            MessageBox.Show("Выберите тип топлива", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (item.QuantityLiters <= 0)
        {
            MessageBox.Show("Количество литров должно быть больше 0", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (item.PricePerLiter <= 0)
        {
            MessageBox.Show("Цена за литр должна быть больше 0", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
