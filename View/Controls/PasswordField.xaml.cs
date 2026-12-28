using college_events_desktop.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace college_events_desktop.View.Controls
{
    public partial class PasswordField : UserControl
    {
        private bool _isUpdating;

        public PasswordField()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty PasswordProperty =
            DependencyProperty.Register(
                "Password",
                typeof(string),
                typeof(PasswordField),
                new FrameworkPropertyMetadata(
                    string.Empty,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnPasswordPropertyChanged));

        public string Password
        {
            get { return (string)GetValue(PasswordProperty); }
            set { SetValue(PasswordProperty, value); }
        }

        public static readonly DependencyProperty PaddingProperty =
            DependencyProperty.Register(
                "Padding",
                typeof(Thickness),
                typeof(PasswordField),
                new PropertyMetadata(new Thickness(2, 4, 28, 4)));

        public Thickness Padding
        {
            get { return (Thickness)GetValue(PaddingProperty); }
            set { SetValue(PaddingProperty, value); }
        }

        public static readonly DependencyProperty InnerPaddingProperty =
            DependencyProperty.Register(
                "InnerPadding",
                typeof(Thickness),
                typeof(PasswordField),
                new PropertyMetadata(new Thickness(2, 4, 28, 4)));

        public Thickness InnerPadding
        {
            get { return (Thickness)GetValue(InnerPaddingProperty); }
            set { SetValue(InnerPaddingProperty, value); }
        }

        public event RoutedEventHandler PasswordChanged;

        private static void OnPasswordPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (PasswordField)d;
            if (control._isUpdating)
                return;

            var value = (e.NewValue as string) ?? string.Empty;
            control.SetInnerValues(value);
        }

        private void edit_password_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (_isUpdating)
                return;

            ApplyInput(edit_password.Password);
        }

        private void edit_password_view_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isUpdating)
                return;

            ApplyInput(edit_password_view.Text);
        }

        private async void tgbtn_see_pw_Click(object sender, RoutedEventArgs e)
        {
            if (tgbtn_see_pw.IsChecked == true)
            {
                Color newColor = Color.FromArgb(0xFF, 0x00, 0x8C, 0xFF);
                await UIAnimations.ChangeColorAsync<ToggleButton>(sender as ToggleButton, newColor, 1, System.Windows.Media.Animation.EasingMode.EaseOut);

                edit_password_view.Focus();
                edit_password_view.CaretIndex = edit_password_view.Text.Length;
            }
            else
            {
                Color newColor = Color.FromArgb(0xFF, 0xFF, 0xFF, 0xFF);
                await UIAnimations.ChangeColorAsync<ToggleButton>(sender as ToggleButton, newColor, 1, System.Windows.Media.Animation.EasingMode.EaseOut);

                edit_password.Focus();
            }
        }

        private void ApplyInput(string value)
        {
            _isUpdating = true;
            try
            {
                SetInnerValues(value);
                Password = value;
            }
            finally
            {
                _isUpdating = false;
            }

            var handler = PasswordChanged;
            if (handler != null)
                handler(this, new RoutedEventArgs());
        }

        private void SetInnerValues(string value)
        {
            _isUpdating = true;
            try
            {
                if (edit_password.Password != value)
                    edit_password.Password = value;

                if (edit_password_view.Text != value)
                    edit_password_view.Text = value;
            }
            finally
            {
                _isUpdating = false;
            }
        }
    }
}
