using System.Windows;
using System.Windows.Controls;
using FreightTransportFleet.ViewModel;
using FreightTransportFleet.WPF.Services;
using FreightTransportFleet.WPF.Views.Dialogs;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF.Views.Pages;

/// <summary>
/// Страница учёта заправок топлива.
/// </summary>
public partial class FuelTransactionsPage : UserControl
{
    public FuelTransactionsPage()
    {
        InitializeComponent();
        ApplyRolePermissions();
    }

    private void ApplyRolePermissions()
    {
        var role = App.Services.GetRequiredService<MainViewModel>().CurrentUserRole;

        bool canAdd = RolePermissionService.CanAddMaintenanceFuel(role);
        bool canEdit = RolePermissionService.CanEditMaintenanceFuel(role);
        bool canDelete = RolePermissionService.CanDelete(role);

        BtnAdd.Visibility = canAdd ? Visibility.Visible : Visibility.Collapsed;
        BtnEdit.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
        BtnDelete.Visibility = canDelete ? Visibility.Visible : Visibility.Collapsed;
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

        var result = MessageBox.Show("Удалить выбранную заправку?", "Подтверждение",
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