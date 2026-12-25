using System.Windows;
using FreightTransportFleet.ViewModel.Details;

namespace FreightTransportFleet.WPF.Views.Dialogs;

/// <summary>
/// Универсальный диалог просмотра всей информации о выбранном объекте.
/// ViewModel (DetailsViewModel) уже содержит все свойства, собранные через рефлексию.
/// </summary>
public partial class DetailsDialog : Window
{
    public DetailsDialog()
    {
        InitializeComponent();
    }

    // DataContext устанавливается DialogService как DetailsViewModel
}