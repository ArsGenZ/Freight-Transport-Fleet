using System.Windows;
using System.Windows.Controls;
using FreightTransportFleet.WPF.Services;
using FreightTransportFleet.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF.Views.Pages;

/// <summary>
/// Страница учёта технического обслуживания и ремонтов.
/// Все действия привязаны к командам ViewModel через XAML.
/// Code-behind содержит только логику проверки прав доступа.
/// </summary>
public partial class MaintenancePage : UserControl
{
    public MaintenancePage()
    {
        InitializeComponent();
        ApplyRolePermissions();
    }

    private void ApplyRolePermissions()
    {
        var role = ViewModelLocator.Main.CurrentUserRole;

        bool canAdd = RolePermissionService.CanAddMaintenanceFuel(role);
        bool canEdit = RolePermissionService.CanEditMaintenanceFuel(role);
        bool canDelete = RolePermissionService.CanDelete(role);

        BtnAdd.Visibility = canAdd ? Visibility.Visible : Visibility.Collapsed;
        BtnEdit.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
        BtnDelete.Visibility = canDelete ? Visibility.Visible : Visibility.Collapsed;
    }
}