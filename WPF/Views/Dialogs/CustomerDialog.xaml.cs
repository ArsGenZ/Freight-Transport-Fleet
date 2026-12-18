using System.Windows;
using FreightTransportFleet.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF.Views.Dialogs;

/// <summary>
/// Диалог добавления/редактирования заказчика.
/// </summary>
public partial class CustomerDialog : Window
{
    private readonly CustomerViewModel _vm;

    public CustomerDialog()
    {
        InitializeComponent();
        _vm = App.Services.GetRequiredService<CustomerViewModel>();
        DataContext = _vm;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_vm.SelectedItem?.Name))
        {
            MessageBox.Show("Заполните название заказчика", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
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
