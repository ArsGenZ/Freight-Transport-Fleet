using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using FreightTransportFleet.Domain.Entities;
using FreightTransportFleet.Domain.Repositories;

namespace FreightTransportFleet.ViewModel;

/// <summary>
/// ViewModel для журнала аудита действий пользователей.
/// Доступен только просмотр (редактирование запрещено).
/// </summary>
public class AuditLogViewModel : BaseViewModel
{
    private readonly IUnitOfWork _uow;
    private ObservableCollection<AuditLog> _items = new();
    private AuditLog? _selectedItem;
    private string? _searchText;

    public ObservableCollection<AuditLog> Items
    {
        get => _items;
        set => Set(ref _items, value);
    }

    public AuditLog? SelectedItem
    {
        get => _selectedItem;
        set => Set(ref _selectedItem, value);
    }

    public string? SearchText
    {
        get => _searchText;
        set
        {
            if (Set(ref _searchText, value))
                _ = LoadDataAsync();
        }
    }

    public ICommand RefreshCommand { get; }

    public AuditLogViewModel(IUnitOfWork uow)
    {
        _uow = uow;

        RefreshCommand = new RelayCommand(async _ => await LoadDataAsync());
        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        var list = await _uow.AuditLogs.GetAllAsync();
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var search = SearchText.ToLower();
            list = list.Where(a =>
                a.Action.ToLower().Contains(search) ||
                a.EntityType.ToLower().Contains(search) ||
                (a.Details ?? string.Empty).ToLower().Contains(search));
        }
        Items = new ObservableCollection<AuditLog>(list.OrderByDescending(a => a.CreatedAt));
        SelectedItem = null;
    }
}
