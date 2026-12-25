using System.Windows;
using FreightTransportFleet.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF.Views.Dialogs;

/// <summary>
/// Диалог добавления/редактирования водителя.
/// Все логика валидации и сохранения находится в DriverViewModel.
/// </summary>
public partial class DriverDialog : Window
{
    private readonly DriverViewModel _vm;

    public DriverDialog()
    {
        InitializeComponent();
        _vm = App.Services.GetRequiredService<DriverViewModel>();
        DataContext = _vm;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        _vm.CancelCommand.Execute(null);
    }
}