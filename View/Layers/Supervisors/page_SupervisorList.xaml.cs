using college_events_desktop.DataModels;
using college_events_desktop.Model;
using college_events_desktop.Services;
using college_events_desktop.View.Windows;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace college_events_desktop.View.Layers.Supervisors
{


    public partial class page_SupervisorList : Page
    {
        #region Поля класса
        private readonly MainWindow _mainWindow;
        DataService _dataService;
        #endregion


        #region Конструктор
        public page_SupervisorList(MainWindow mainWindow, DataService dataService)
        {
            InitializeComponent();

            _mainWindow = mainWindow;
            _dataService = dataService;

            Loaded += Page_SupervisorList_Loaded;
        }

        private void Page_SupervisorList_Loaded(object sender, RoutedEventArgs e)
        {
            Load();
        }
        #endregion


        #region Обработчики событий
        private void goback_Click(object sender, RoutedEventArgs e)
        {
            _mainWindow.mainframe.GoBack();
        }
        #endregion


        #region Методы класса
        private async void Load()
        {
            _mainWindow.Title = StringConstants.mainWindow_Title_SupervisorList;

            using (LoadingService.StartLoading())
            {
                try
                {
                    await _dataService.LoadSupervisorsListAsync();
                    double_stack_content.Children = BuildSupervisorCards(_dataService.supervisors);
                }
                catch (HttpRequestException ex)
                {
                    UserNotificationService.ShowError("Возникла ошибка отправки запроса на сервер.", ex, "page_SupervisorListAA001");
                }
                catch (Exception ex)
                {
                    UserNotificationService.ShowError("Непредвиденная ошибка загрузки списка кураторов.", ex, "page_SupervisorListAA002");
                }
            }
        }

        private List<UIElement> BuildSupervisorCards(List<Supervisor> supervisors)
        {
            List<UIElement> cards = new List<UIElement>();
            supervisors.ForEach(supervisor =>
            {
                var card = new control_supervisor_card(_mainWindow, _dataService, supervisor)
                {
                    Margin = new Thickness(0, 0, 0, 10)
                };
                cards.Add(card);
            });

            return cards;
        }


        #endregion

        private void SearchBar_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void btn_update_page_Click(object sender, RoutedEventArgs e)
        {
            Load();
        }
    }
}
