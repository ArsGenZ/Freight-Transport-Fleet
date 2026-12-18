using System.Windows;
using FreightTransportFleet.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF.Views.Dialogs;

/// <summary>
/// Диалог добавления/редактирования транспортного средства.
/// </summary>
public partial class VehicleDialog : Window
{
    private readonly VehicleViewModel _vm;

    public VehicleDialog()
    {
        InitializeComponent();
        _vm = App.Services.GetRequiredService<VehicleViewModel>();
        DataContext = _vm;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_vm.SelectedItem?.PlateNumber))
        {
            MessageBox.Show("Заполните госномер", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(_vm.SelectedItem?.Brand))
        {
            MessageBox.Show("Заполните марку", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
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
