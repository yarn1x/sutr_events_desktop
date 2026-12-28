using college_events_desktop.Model;
using college_events_desktop.Services;
using college_events_desktop.View.Controls;
using college_events_desktop.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace college_events_desktop.View.Windows
{
    public partial class LoginWindow : Window
    {
        #region Поля класса
        
        private readonly ApiClient _apiClient;
        private readonly SessionService _session;

        #endregion


        #region Конструктор
        public LoginWindow(ApiClient apiClient, SessionService session)
        {
            InitializeComponent();
            _apiClient = apiClient;
            _session = session;
        }
        #endregion


        #region Обработчики событий
        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            btn_login.IsEnabled = false;
            loading_interface loading_Interface = new loading_interface();
            loading_Interface.AddInterfaceToContainer(grid_main, new Thickness(0, 90, 0, 0));

            try
            {
                var response = await _apiClient.LoginAsync(edit_login.Text, edit_password.Password);

                if (response == null || string.IsNullOrEmpty(response.accessToken))
                {
                    //убираем интерфейс загрузки
                    loading_Interface.RemoveInterface(grid_main);
                    UserNotificationService.ShowWarning("Неверный логин или пароль.");
                    return;
                }

                //сохраняем токены и данные пользователя
                _session.SetSession(response);
                //убираем интерфейс загрузки
                loading_Interface.RemoveInterface(grid_main);
                //открываем MainWindow через DI
                var mainWindow = App.Services.GetRequiredService<MainWindow>();
                mainWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                UserNotificationService.ShowError("Ошибка авторизации.", ex, "LoginWindowAA001");
            }
            finally
            {
                //убираем интерфейс загрузки
                loading_Interface.RemoveInterface(grid_main);
                btn_login.IsEnabled = true;
            }
        }
        #endregion

    }
}
