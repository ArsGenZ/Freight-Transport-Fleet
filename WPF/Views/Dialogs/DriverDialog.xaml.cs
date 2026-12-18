using System.Windows;
using FreightTransportFleet.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF.Views.Dialogs;

/// <summary>
/// Диалог добавления/редактирования водителя.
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

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_vm.SelectedItem?.LastName))
        {
            MessageBox.Show("Заполните фамилию", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(_vm.SelectedItem?.FirstName))
        {
            MessageBox.Show("Заполните имя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(_vm.SelectedItem?.LicenseNumber))
                {
                    MessageBox.Show("Заполните номер ВУ", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (_vm.SelectedItem!.LicenseExpiryDate == DateOnly.MinValue)
                {
                    MessageBox.Show("Укажите срок действия водительского удостоверения", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (_vm.SelectedItem.BirthDate == DateOnly.MinValue)
                {
                    MessageBox.Show("Укажите дату рождения", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (_vm.SelectedItem.HireDate == DateOnly.MinValue)
                {
                    MessageBox.Show("Укажите дату приёма на работу", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
