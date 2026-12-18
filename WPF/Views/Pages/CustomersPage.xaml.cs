using System.Windows;
using System.Windows.Controls;
using FreightTransportFleet.ViewModel;
using FreightTransportFleet.WPF.Views.Dialogs;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF.Views.Pages;

/// <summary>
/// Страница управления заказчиками.
/// </summary>
public partial class CustomersPage : UserControl
{
    public CustomersPage()
    {
        InitializeComponent();
    }

    private async void Add_Click(object sender, RoutedEventArgs e)
    {
        var vm = App.Services.GetRequiredService<CustomerViewModel>();
        vm.StartAdd();

        var dialog = new CustomerDialog();
        if (dialog.ShowDialog() == true)
        {
            await vm.SaveAsync();
        }
    }

    private async void Edit_Click(object sender, RoutedEventArgs e)
    {
        var vm = App.Services.GetRequiredService<CustomerViewModel>();
        if (vm.SelectedItem == null) return;

        vm.StartEdit();

        var dialog = new CustomerDialog();
        if (dialog.ShowDialog() == true)
        {
            await vm.SaveAsync();
        }
    }

    private async void Delete_Click(object sender, RoutedEventArgs e)
    {
        var vm = App.Services.GetRequiredService<CustomerViewModel>();
        if (vm.SelectedItem == null) return;

        var result = MessageBox.Show("Удалить выбранного заказчика?", "Подтверждение",
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result == MessageBoxResult.Yes)
        {
            await vm.DeleteAsync();
        }
    }

    private void Details_Click(object sender, RoutedEventArgs e)
    {
        var vm = App.Services.GetRequiredService<CustomerViewModel>();
        if (vm.SelectedItem == null) return;

        var dialog = new Views.Dialogs.DetailsDialog(vm.SelectedItem);
        dialog.ShowDialog();
    }
}
