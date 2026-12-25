using System.Windows;
using FreightTransportFleet.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF.Views.Dialogs;

/// <summary>
/// Диалог создания/редактирования рейса.
/// Все логика валидации и сохранения находится в TripViewModel.
/// </summary>
public partial class TripDialog : Window
{
    private readonly TripViewModel _vm;

    public TripDialog()
    {
        InitializeComponent();
        _vm = App.Services.GetRequiredService<TripViewModel>();
        DataContext = _vm;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        _vm.CancelCommand.Execute(null);
    }
}