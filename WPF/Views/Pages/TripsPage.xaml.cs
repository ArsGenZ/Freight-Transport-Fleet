using System.Windows;
using System.Windows.Controls;
using FreightTransportFleet.WPF.Services;
using FreightTransportFleet.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF.Views.Pages;

/// <summary>
/// Страница управления рейсами.
/// Все действия привязаны к командам ViewModel через XAML.
/// Code-behind содержит только логику проверки прав доступа.
/// </summary>
public partial class TripsPage : UserControl
{
    public TripsPage()
    {
        InitializeComponent();
        ApplyRolePermissions();
    }

    private void ApplyRolePermissions()
    {
        var role = ViewModelLocator.Main.CurrentUserRole;

        bool canAdd = RolePermissionService.CanAddTrips(role);
        bool canEdit = RolePermissionService.CanEditTrips(role);
        bool canDelete = RolePermissionService.CanDelete(role);

        BtnAdd.Visibility = canAdd ? Visibility.Visible : Visibility.Collapsed;
        BtnEdit.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
        BtnDelete.Visibility = canDelete ? Visibility.Visible : Visibility.Collapsed;
    }
}