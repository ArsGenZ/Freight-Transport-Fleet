using System.Windows;
using System.Windows.Controls;
using FreightTransportFleet.WPF.Services;
using FreightTransportFleet.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF.Views.Pages;

/// <summary>
/// Страница управления транспортными средствами.
/// Все действия привязаны к командам ViewModel через XAML.
/// Code-behind содержит только логику проверки прав доступа.
/// </summary>
public partial class VehiclesPage : UserControl
{
    public VehiclesPage()
    {
        InitializeComponent();
        ApplyRolePermissions();
    }

    private void ApplyRolePermissions()
    {
        var role = ViewModelLocator.Main.CurrentUserRole;

        bool canManage = RolePermissionService.CanManageStandard(role);
        BtnAdd.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
        BtnEdit.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
        BtnDelete.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
    }
}