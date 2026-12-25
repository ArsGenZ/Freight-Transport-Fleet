using System.Windows;
using FreightTransportFleet.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF.Views.Dialogs;

/// <summary>
/// Диалог добавления/редактирования транзакции заправки.
/// Все логика валидации и сохранения находится в FuelTransactionViewModel.
/// </summary>
public partial class FuelTransactionDialog : Window
{
    private readonly FuelTransactionViewModel _vm;

    public FuelTransactionDialog()
    {
        InitializeComponent();
        _vm = App.Services.GetRequiredService<FuelTransactionViewModel>();
        DataContext = _vm;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        _vm.CancelCommand.Execute(null);
    }
}