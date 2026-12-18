using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using практикаРауль.Data;

namespace практикаРауль
{
    /// <summary>Строка списка преступлений: квадратик для выбора + название + очки.</summary>
    public class CrimeItem : Control
    {
        public Crimes.Crime Crime { get; }
        private readonly Border _border;
        private readonly Border _box;
        private readonly Border _fill;
        private bool _checked;

        public bool IsChecked
        {
            get => _checked;
            set
            {
                if (_checked == value) return;
                _checked = value;
                _fill.Visibility = value ? Visibility.Visible : Visibility.Collapsed;
                _border.Background = value
                    ? new SolidColorBrush(Color.FromRgb(0xFF, 0xF1, 0xF1))
                    : Brushes.White;
                Toggled?.Invoke();
            }
        }

        public event Action? Toggled;

        public CrimeItem(Crimes.Crime crime)
        {
            Crime = crime;

            var grid = new Grid { Margin = new Thickness(12, 9, 12, 9) };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _fill = new Border
            {
                Margin = new Thickness(4),
                CornerRadius = new CornerRadius(3),
                Background = new SolidColorBrush(Color.FromRgb(0xD3, 0x2F, 0x2F)),
                Visibility = Visibility.Collapsed,
            };
            _box = new Border
            {
                Width = 24,
                Height = 24,
                CornerRadius = new CornerRadius(6),
                BorderThickness = new Thickness(2),
                BorderBrush = new SolidColorBrush(Color.FromRgb(0x9A, 0xA0, 0xA8)),
                Background = Brushes.White,
                Child = _fill,
                VerticalAlignment = VerticalAlignment.Center,
            };

            var title = new TextBlock
            {
                Text = $"{crime.Article} — {crime.Title}",
                Foreground = Brushes.Black,
                TextWrapping = TextWrapping.Wrap,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 12, 0),
                FontSize = 13.5,
            };

            var points = new Border
            {
                CornerRadius = new CornerRadius(9),
                Background = new SolidColorBrush(Color.FromRgb(0xFF, 0xE9, 0xE9)),
                Padding = new Thickness(9, 3, 9, 3),
                VerticalAlignment = VerticalAlignment.Center,
                Child = new TextBlock
                {
                    Text = $"+{crime.Points}",
                    Foreground = new SolidColorBrush(Color.FromRgb(0xC6, 0x28, 0x28)),
                    FontWeight = FontWeights.Bold,
                }
            };

            Grid.SetColumn(title, 0);
            Grid.SetColumn(points, 1);
            Grid.SetColumn(_box, 2);
            grid.Children.Add(title);
            grid.Children.Add(points);
            grid.Children.Add(_box);

            _border = new Border
            {
                CornerRadius = new CornerRadius(12),
                Background = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromRgb(0xE4, 0xE7, 0xEB)),
                BorderThickness = new Thickness(1),
                Child = grid,
                Cursor = Cursors.Hand,
                Margin = new Thickness(0, 0, 0, 8),
            };
            _border.MouseLeftButtonUp += (_, _) => IsChecked = !IsChecked;
            _box.MouseLeftButtonUp += (_, e) => { e.Handled = true; IsChecked = !IsChecked; };

            AddVisualChild(_border);
            AddLogicalChild(_border);
        }

        protected override int VisualChildrenCount => 1;
        protected override Visual GetVisualChild(int index) => _border;
        protected override Size MeasureOverride(Size c) { _border.Measure(c); return _border.DesiredSize; }
        protected override Size ArrangeOverride(Size c) { _border.Arrange(new Rect(c)); return c; }
    }
}
