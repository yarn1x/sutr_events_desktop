using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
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

using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace college_events_desktop.View.Controls.Containers
{
    public partial class auto_stack : UserControl
    {
        public static readonly DependencyProperty OrientationProperty =
            DependencyProperty.Register(
                nameof(Orientation),
                typeof(Orientation),
                typeof(auto_stack),
                new PropertyMetadata(Orientation.Vertical, OnOrientationChanged));

        public Orientation Orientation
        {
            get => (Orientation)GetValue(OrientationProperty);
            set => SetValue(OrientationProperty, value);
        }

        private static void OnOrientationChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is auto_stack control && control.stack != null)
            {
                control.stack.Orientation = (Orientation)e.NewValue;
            }
        }

        public static readonly DependencyProperty EnableScrollProperty =
            DependencyProperty.Register(
                nameof(EnableScroll),
                typeof(bool),
                typeof(auto_stack),
                new PropertyMetadata(false, OnEnableScrollChanged));

        /// <summary>
        /// false (по умолчанию): скролл внутри контейнера отключён, колесо уходит родителю.
        /// true: включает вертикальный/горизонтальный скролл в зависимости от Orientation.
        /// </summary>
        public bool EnableScroll
        {
            get => (bool)GetValue(EnableScrollProperty);
            set => SetValue(EnableScrollProperty, value);
        }

        private static void OnEnableScrollChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is auto_stack control)
            {
                control.UpdateScrollModes();
            }
        }

        private ObservableCollection<UIElement> _children;

        public IList<UIElement> Children
        {
            get => _children;
            set
            {
                if (_children != null)
                    _children.CollectionChanged -= OnChildrenChanged;

                _children = value != null
                    ? new ObservableCollection<UIElement>(value)
                    : new ObservableCollection<UIElement>();

                _children.CollectionChanged += OnChildrenChanged;
                RebuildVisualTree();
            }
        }

        public auto_stack()
        {
            InitializeComponent();
            UpdateScrollModes();
            Children = new ObservableCollection<UIElement>();
        }

        private void UpdateScrollModes()
        {
            if (scrollViewer == null) return;

            if (!EnableScroll)
            {
                scrollViewer.VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;
                scrollViewer.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
            }
            else if (Orientation == Orientation.Horizontal)
            {
                scrollViewer.HorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
                scrollViewer.VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;
            }
            else
            {
                scrollViewer.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
                scrollViewer.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
            }
        }

        // Пробрасываем колесо мыши родительскому ScrollViewer, если сами не скроллим или дошли до края
        private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            var parentScroll = FindParent<ScrollViewer>(this);
            if (parentScroll == null) return;

            bool canScrollVertically = EnableScroll &&
                scrollViewer.ScrollableHeight > 0 &&
                ((e.Delta > 0 && scrollViewer.VerticalOffset > 0) ||
                 (e.Delta < 0 && scrollViewer.VerticalOffset < scrollViewer.ScrollableHeight));

            if (canScrollVertically) return;

            e.Handled = true;
            var forwardedEvent = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
            {
                RoutedEvent = MouseWheelEvent,
                Source = sender
            };
            parentScroll.RaiseEvent(forwardedEvent);
        }

        private static T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            DependencyObject current = VisualTreeHelper.GetParent(child);
            while (current != null)
            {
                if (current is T match)
                    return match;
                current = VisualTreeHelper.GetParent(current);
            }
            return null;
        }

        private void OnChildrenChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            RebuildVisualTree();
        }

        private void RebuildVisualTree()
        {
            stack.Children.Clear();
            if (_children == null) return;

            for (int i = 0; i < _children.Count; i++)
            {
                var element = _children[i];
                RemoveVisualParent(element);
                stack.Children.Add(element);
            }
        }

        private void RemoveVisualParent(UIElement element)
        {
            if (element is FrameworkElement fe && fe.Parent is Panel parent)
            {
                parent.Children.Remove(element);
            }
        }
    }
}