using System.Windows;
using FreightTransportFleet.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF.Views.Dialogs;

/// <summary>
/// Диалог создания/редактирования рейса.
/// </summary>
public partial class TripDialog : Window
{
    private readonly TripViewModel _vm;

    public TripDialog()
    {
        InitializeComponent();
        _vm = App.Services.GetRequiredService<TripViewModel>();
        DataContext = _vm;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var item = _vm.SelectedItem;
        if (item == null) return;

        // Валидация обязательных полей
        if (string.IsNullOrWhiteSpace(item.TripNumber))
        {
            MessageBox.Show("Заполните номер рейса", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (item.DriverId == 0)
        {
            MessageBox.Show("Выберите водителя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (item.VehicleId == 0)
        {
            MessageBox.Show("Выберите транспортное средство", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (item.CustomerId == 0)
        {
            MessageBox.Show("Выберите заказчика", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (item.DepartureDate == default)
        {
            MessageBox.Show("Укажите дату отправления", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(item.OriginCity))
        {
            MessageBox.Show("Укажите пункт отправления", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(item.DestinationCity))
        {
            MessageBox.Show("Укажите пункт назначения", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // Проверка доступности водителя и машины (не заняты другим активным рейсом)
        if (!_vm.IsDriverAndVehicleAvailable(item))
        {
            MessageBox.Show("Выбранный водитель или транспортное средство уже задействованы в активном рейсе на указанную дату.",
                "Конфликт расписания", MessageBoxButton.OK, MessageBoxImage.Warning);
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
