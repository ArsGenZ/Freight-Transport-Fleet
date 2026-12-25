using System.Windows;
using System.Windows.Controls;
using FreightTransportFleet.WPF.Services;
using FreightTransportFleet.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF.Views.Pages;

/// <summary>
/// Страница управления пользователями.
/// Все действия (Добавить, Редактировать, Удалить, Подробнее) привязаны к командам ViewModel через XAML.
/// Code-behind содержит только логику проверки прав доступа.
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
        var role = ViewModelLocator.Main.CurrentUserRole;

        if (RolePermissionService.CanViewUsers(role))
            return;

        // Раздел недоступен — скрываем содержимое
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
}