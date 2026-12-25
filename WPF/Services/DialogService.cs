using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using FreightTransportFleet.ViewModel;
using FreightTransportFleet.ViewModel.Details;
using FreightTransportFleet.ViewModel.Services;

namespace FreightTransportFleet.WPF.Services;

/// <summary>
/// Реализация IDialogService. Сопоставляет ViewModel с соответствующим View (Window)
/// и показывает диалог модально. ViewModel не знает о Window, ShowDialog или Close.
/// </summary>
public class DialogService : IDialogService
{
    private readonly Dictionary<Type, Type> _viewModelToViewMap = new();

    public DialogService()
    {
        // Регистрируем пары ViewModel → View (Window)
        Register<UserViewModel, Views.Dialogs.UserDialog>();
        Register<DriverViewModel, Views.Dialogs.DriverDialog>();
        Register<VehicleViewModel, Views.Dialogs.VehicleDialog>();
        Register<CustomerViewModel, Views.Dialogs.CustomerDialog>();
        Register<TripViewModel, Views.Dialogs.TripDialog>();
        Register<FuelTransactionViewModel, Views.Dialogs.FuelTransactionDialog>();
        Register<MaintenanceViewModel, Views.Dialogs.MaintenanceDialog>();
        Register<DetailsViewModel, Views.Dialogs.DetailsDialog>();
    }

    private void Register<TViewModel, TView>() where TViewModel : BaseViewModel where TView : Window
    {
        _viewModelToViewMap[typeof(TViewModel)] = typeof(TView);
    }

    public Task<bool?> ShowDialogAsync<TViewModel>(TViewModel viewModel) where TViewModel : BaseViewModel
    {
        if (!_viewModelToViewMap.TryGetValue(viewModel.GetType(), out var viewType))
        {
            throw new InvalidOperationException($"Не найдено View для ViewModel типа {viewModel.GetType().Name}");
        }

        // Создаём окно через Activator (окна не зарегистрированы в DI)
        var window = (Window)Activator.CreateInstance(viewType)!;
        window.DataContext = viewModel;
        window.WindowStartupLocation = WindowStartupLocation.CenterOwner;

        var tcs = new TaskCompletionSource<bool?>();

        // Подписываемся на событие RequestClose — ViewModel сообщает, когда нужно закрыть диалог
        EventHandler<bool?> handler = (sender, dialogResult) =>
        {
            window.DialogResult = dialogResult;
            window.Close();
            tcs.TrySetResult(dialogResult);
        };

        viewModel.RequestClose += handler;

        try
        {
            // Показываем модально
            window.ShowDialog();
        }
        finally
        {
            // Отписываемся, чтобы избежать утечки памяти
            viewModel.RequestClose -= handler;
        }

        return tcs.Task;
    }
}