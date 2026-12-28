using college_events_desktop.DataModels;
using college_events_desktop.Services;
using college_events_desktop.View.Controls;
using college_events_desktop.View.Controls.Containers;
using college_events_desktop.View.Layers.Organizers;
using college_events_desktop.View.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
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
    public partial class control_supervisor_card : UserControl
    {

        MainWindow _mainWindow;
        DataService _dataService;
        Supervisor _Supervisor;
        public AuthorizedUser _User { get; private set; }


        public control_supervisor_card(MainWindow mainWindow, DataService dataService, Supervisor supervisor)
        {
            InitializeComponent();

            _mainWindow = mainWindow;
            _dataService = dataService;
            _Supervisor = supervisor;

            _User = new AuthorizedUser
            {
                AuthorizedUserId = supervisor.userId,
                user = new User
                {
                    firstName = supervisor.firstName,
                    lastName = supervisor.lastName,
                    surName = supervisor.surName,
                },
                Email = supervisor.email,
                Phone = supervisor.phone,
            };
            DataContext = supervisor;

            Loaded += Control_supervisor_card_Loaded;
        }

        private void Control_supervisor_card_Loaded(object sender, RoutedEventArgs e)
        {
            stack_groups.Children = BuildGroupBlock(_Supervisor.groups);
        }

        private void btn_open_Click(object sender, RoutedEventArgs e)
        {
            _mainWindow.mainframe.Navigate(new page_Supervisor(_mainWindow, _dataService, _User));
        }

        private List<UIElement> BuildGroupBlock(List<SVGroupSimpleView> groups)
        {
            List<UIElement> cards = new List<UIElement>();
            groups.ForEach(group =>
            {
                var card = new SimpleTextPlaceholder(group.name, Colors.White, Color.FromArgb(255, 102, 102, 102), Color.FromRgb(102, 102, 102))
                {
                    Margin = new Thickness(0, 0, 10, 0)
                };
                cards.Add(card);
            });

            return cards;
        }
    }
}
