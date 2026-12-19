using System.Windows;
using System.Windows.Controls;
using FreightTransportFleet.ViewModel;
using FreightTransportFleet.WPF.Services;
using FreightTransportFleet.WPF.Views.Dialogs;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF.Views.Pages;

/// <summary>
/// Страница управления пользователями.
/// </summary>
public partial class UsersPage : UserControl
{
    public UsersPage()
        {
            InitializeComponent();
            ApplyRolePermissions();
        }

        private void ApplyRolePermissions()
        {
            var role = App.Services.GetRequiredService<MainViewModel>().CurrentUserRole;

            if (RolePermissionService.CanViewUsers(role))
                return;

            // Раздел недоступен — скрываем содержимое, чтобы не показать данные пользователей.
            MsgText.Text = "Раздел «Пользователи» доступен только администратору.";
            MsgText.Visibility = Visibility.Visible;
            SearchBox.Visibility = Visibility.Collapsed;
            RefreshButton.Visibility = Visibility.Collapsed;
            BtnAdd.Visibility = Visibility.Collapsed;
            UsersGrid.Visibility = Visibility.Collapsed;
            BtnDetails.Visibility = Visibility.Collapsed;
            BtnEdit.Visibility = Visibility.Collapsed;
            BtnDelete.Visibility = Visibility.Collapsed;
        }

    private async void Add_Click(object sender, RoutedEventArgs e)
    {
        var vm = App.Services.GetRequiredService<UserViewModel>();
        vm.StartAdd();

        var dialog = new UserDialog();
        if (dialog.ShowDialog() == true)
        {
            await vm.SaveAsync();
        }
    }

    private async void Edit_Click(object sender, RoutedEventArgs e)
    {
        var vm = App.Services.GetRequiredService<UserViewModel>();
        if (vm.SelectedItem == null) return;

        vm.StartEdit();

        var dialog = new UserDialog();
        if (dialog.ShowDialog() == true)
        {
            await vm.SaveAsync();
        }
    }

    private async void Delete_Click(object sender, RoutedEventArgs e)
    {
        var vm = App.Services.GetRequiredService<UserViewModel>();
        if (vm.SelectedItem == null) return;

        var result = MessageBox.Show("Удалить выбранного пользователя?", "Подтверждение",
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result == MessageBoxResult.Yes)
        {
            await vm.DeleteAsync();
        }
    }

    private void Details_Click(object sender, RoutedEventArgs e)
    {
        var vm = App.Services.GetRequiredService<UserViewModel>();
        if (vm.SelectedItem == null) return;

        var dialog = new Views.Dialogs.DetailsDialog(vm.SelectedItem);
        dialog.ShowDialog();
    }
}
