using System.Threading.Tasks;
using FreightTransportFleet.ViewModel;

namespace FreightTransportFleet.ViewModel.Services;

/// <summary>
/// Абстракция для показа модальных диалогов.
/// ViewModel не знает о конкретной реализации окна (Window, ShowDialog, Close и т.д.).
/// Реализация находится в WPF-проекте (DialogService).
/// </summary>
public interface IDialogService
{
    /// <summary>
    /// Показать диалог для указанной ViewModel и вернуть результат (true = подтвердить, false = отмена).
    /// </summary>
    Task<bool?> ShowDialogAsync<TViewModel>(TViewModel viewModel) where TViewModel : BaseViewModel;
}