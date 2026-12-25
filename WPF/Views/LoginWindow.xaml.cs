using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using FreightTransportFleet.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace FreightTransportFleet.WPF.Views;

/// <summary>
/// Окно входа в систему с валидацией и аутентификацией через БД.
/// </summary>
public partial class LoginWindow : Window
{
    private readonly LoginViewModel _vm;

    public LoginWindow()
    {
        InitializeComponent();
        _vm = App.Services.GetRequiredService<LoginViewModel>();
        DataContext = _vm;

        _vm.LoginSucceeded += OnLoginSucceeded;
        _vm.CancelRequested += OnCancelRequested;
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        _vm.Password = PasswordBox.Password;
    }

    private void Login_Click(object sender, RoutedEventArgs e)
    {
        _vm.LoginCommand.Execute(null);
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        _vm.CancelCommand.Execute(null);
    }

    private void OnLoginSucceeded(object? sender, (string userName, string userRole)? e)
    {
        if (e.HasValue)
        {
            // Сначала открываем главное окно с ролью и именем пользователя,
            // затем закрываем окно входа.
            App.OnLoginSucceeded(e.Value.userName, e.Value.userRole);
        }
        else
        {
            App.OnLoginSucceeded(string.Empty, string.Empty);
        }
        Close();
    }

    private void OnCancelRequested(object? sender, EventArgs e)
    {
        Close();
        App.OnLoginCancelled();
    }

    protected override void OnClosed(EventArgs e)
    {
        _vm.LoginSucceeded -= OnLoginSucceeded;
        _vm.CancelRequested -= OnCancelRequested;
        base.OnClosed(e);
    }
}

/// <summary>
/// Конвертер: пустая строка -> Visibility.Collapsed, непустая -> Visibility.Visible.
/// </summary>
public class EmptyToVisibleConverter : IValueConverter
{
    public static readonly EmptyToVisibleConverter Instance = new();

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var text = value as string ?? string.Empty;
        return string.IsNullOrWhiteSpace(text) ? Visibility.Collapsed : Visibility.Visible;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Конвертер: bool -> Visibility.
/// </summary>
public class BoolToVisibleConverter : IValueConverter
{
    public static readonly BoolToVisibleConverter Instance = new();

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (bool?)value == true ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
