using System.Windows;
using FreightTransportFleet.Domain.Entities;
using FreightTransportFleet.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF.Views.Dialogs;

/// <summary>
/// Диалог добавления/редактирования технического обслуживания.
/// </summary>
public partial class MaintenanceDialog : Window
{
    private readonly MaintenanceViewModel _vm;

    public MaintenanceDialog(MaintenanceViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            DataContext = vm;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var item = _vm.SelectedItem;
            if (item == null) return;

            // Синхронизируем внешний ключ с выбранным в комбобоксе транспортом.
            // Важно: не присваиваем item.Vehicle выбранному экземпляру. Сущности
            // Vehicle в VehicleViewModel загружаются без трекинга (AsNoTracking),
            // поэтому EF Core может попытаться вставить её повторно и получить
            // нарушение ограничения уникальности vehicles_pkey.
            if (VehicleCombo.SelectedItem is Vehicle vehicle)
            {
                item.VehicleId = vehicle.Id;
                // null! нужен только чтобы подавить nullable-аннотацию сущности:
                // в рантайме навигация не используется, EF работает по VehicleId.
                item.Vehicle = null!;
            }

            // Валидация обязательных полей
            if (item.VehicleId == 0)
            {
                MessageBox.Show("Выберите транспортное средство", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(item.Type))
            {
                MessageBox.Show("Выберите тип ТО", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (item.ServiceDate == default)
            {
                MessageBox.Show("Укажите дату ТО", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (item.MileageAtService < 0)
            {
                MessageBox.Show("Пробег не может быть отрицательным", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (item.Cost < 0)
            {
                MessageBox.Show("Стоимость не может быть отрицательной", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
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
