using System.Windows;
using System.Windows.Controls;
using FreightTransportFleet.ViewModel;
using FreightTransportFleet.WPF.Views.Dialogs;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF.Views.Pages;

/// <summary>
/// Страница управления заправками / расходами топлива.
/// </summary>
public partial class FuelTransactionsPage : UserControl
{
    public FuelTransactionsPage()
    {
        InitializeComponent();
    }

    private async void Add_Click(object sender, RoutedEventArgs e)
    {
        var vm = App.Services.GetRequiredService<FuelTransactionViewModel>();
        vm.StartAdd();

        var dialog = new FuelTransactionDialog();
        if (dialog.ShowDialog() == true)
        {
            await vm.SaveAsync();
        }
    }

    private async void Edit_Click(object sender, RoutedEventArgs e)
    {
        var vm = App.Services.GetRequiredService<FuelTransactionViewModel>();
        if (vm.SelectedItem == null) return;

        vm.StartEdit();

        var dialog = new FuelTransactionDialog();
        if (dialog.ShowDialog() == true)
        {
            await vm.SaveAsync();
        }
    }

    private async void Delete_Click(object sender, RoutedEventArgs e)
    {
        var vm = App.Services.GetRequiredService<FuelTransactionViewModel>();
        if (vm.SelectedItem == null) return;

        var result = MessageBox.Show("Удалить транзакцию заправки?", "Подтверждение",
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result == MessageBoxResult.Yes)
        {
            await vm.DeleteAsync();
        }
    }

    private void Details_Click(object sender, RoutedEventArgs e)
    {
        var vm = App.Services.GetRequiredService<FuelTransactionViewModel>();
        if (vm.SelectedItem == null) return;

        var dialog = new Views.Dialogs.DetailsDialog(vm.SelectedItem);
        dialog.ShowDialog();
    }
}
