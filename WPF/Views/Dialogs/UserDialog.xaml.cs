using System.Windows;
using FreightTransportFleet.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF.Views.Dialogs;

/// <summary>
/// Диалог добавления/редактирования пользователя.
/// </summary>
public partial class UserDialog : Window
{
    private readonly UserViewModel _vm;

    public UserDialog()
    {
        InitializeComponent();
        _vm = App.Services.GetRequiredService<UserViewModel>();
        DataContext = _vm;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_vm.SelectedItem?.Username))
        {
            MessageBox.Show("Заполните логин", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(_vm.SelectedItem?.FullName))
        {
            MessageBox.Show("Заполните ФИО", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(PasswordBox.Password) && _vm.SelectedItem?.Id == 0)
        {
            MessageBox.Show("Введите пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // Передаём пароль в ViewModel для хеширования
        if (_vm.SelectedItem?.Id == 0)
        {
            _vm.NewPassword = PasswordBox.Password;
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
