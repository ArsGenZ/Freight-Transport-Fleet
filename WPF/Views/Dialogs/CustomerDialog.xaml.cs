using System.Windows;
using FreightTransportFleet.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF.Views.Dialogs;

/// <summary>
/// Диалог добавления/редактирования заказчика.
/// Все логика валидации и сохранения находится в CustomerViewModel.
/// </summary>
public partial class CustomerDialog : Window
{
    private readonly CustomerViewModel _vm;

    public CustomerDialog()
    {
        InitializeComponent();
        _vm = App.Services.GetRequiredService<CustomerViewModel>();
        DataContext = _vm;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        _vm.CancelCommand.Execute(null);
    }
}