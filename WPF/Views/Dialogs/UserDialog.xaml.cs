using System.Windows;
using System.Windows.Controls;
using FreightTransportFleet.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF.Views.Dialogs;

/// <summary>
/// Диалог добавления/редактирования пользователя.
/// Все логика валидации и сохранения находится в UserViewModel.
/// View только передаёт значение пароля из PasswordBox в ViewModel.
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

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        // Передаём пароль из PasswordBox в ViewModel (PasswordBox не поддерживает привязку)
        _vm.NewPassword = PasswordBox.Password;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        _vm.CancelCommand.Execute(null);
    }
}