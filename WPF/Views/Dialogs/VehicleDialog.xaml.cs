using System.Windows;
using FreightTransportFleet.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF.Views.Dialogs;

/// <summary>
/// Диалог добавления/редактирования транспортного средства.
/// Все логика валидации и сохранения находится в VehicleViewModel.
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

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        _vm.CancelCommand.Execute(null);
    }
}