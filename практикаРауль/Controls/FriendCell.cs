using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace практикаРауль
{
    /// <summary>
    /// Ячейка списка друзей: слева фото, справа сверху имя,
    /// справа снизу — статьи преступлений в одну горизонтальную прокручиваемую строку.
    /// </summary>
    public class FriendCell : UserControl
    {
        public FriendCell(int place, string name, ImageSource? photo, IEnumerable<string> articles)
        {

            var medal = place switch
            {
                1 => ("🥇", Color.FromRgb(0xFF, 0xC1, 0x07)),
                2 => ("🥈", Color.FromRgb(0xB0, 0xBE, 0xC9)),
                3 => ("🥉", Color.FromRgb(0xCD, 0x7F, 0x32)),
                _ => ($"№{place}", Color.FromRgb(0x5C, 0x6B, 0xF0)),
            };

            Content = new Border
            {
                CornerRadius = new CornerRadius(18),
                Background = new SolidColorBrush(Color.FromArgb(0x26, 0xFF, 0xFF, 0xFF)),
                BorderBrush = new SolidColorBrush(medal.Item2),
                BorderThickness = new Thickness(place <= 3 ? 2 : 1),
                Padding = new Thickness(14, 12, 14, 12),
                Child = BuildRow(place, medal.Item1, medal.Item2, name, photo, articles),
            };
        }

        private static FrameworkElement BuildRow(int place, string medalText, Color medalColor,
                                                 string name, ImageSource? photo, IEnumerable<string> articles)
        {
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // фото
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); // инфо

            // --- слева фото (круглое) ---
            var photoBorder = new Border
            {
                Width = 64,
                Height = 64,
                CornerRadius = new CornerRadius(32),
                Margin = new Thickness(0, 0, 14, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Background = new SolidColorBrush(Color.FromRgb(0x1B, 0x2A, 0x5E)),
                BorderBrush = new SolidColorBrush(medalColor),
                BorderThickness = new Thickness(2),
                ClipToBounds = true,
            };
            if (photo != null)
                photoBorder.Child = new Image { Source = photo, Stretch = Stretch.UniformToFill };
            else
                photoBorder.Child = new TextBlock
                {
                    Text = name.Length > 0 ? name[..1] : "?",
                    Foreground = Brushes.White,
                    FontSize = 26,
                    FontWeight = FontWeights.Bold,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                };
            RenderOptions.SetBitmapScalingMode(photoBorder, BitmapScalingMode.HighQuality);
            Grid.SetColumn(photoBorder, 0);

            // --- справа: сверху имя, снизу прокручиваемые статьи ---
            var stack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };

            var nameLine = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 6) };
            nameLine.Children.Add(new TextBlock
            {
                Text = name,
                Foreground = Brushes.White,
                FontSize = 17,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center,
            });
            nameLine.Children.Add(new TextBlock
            {
                Text = $"  {medalText}",
                Foreground = new SolidColorBrush(medalColor),
                FontSize = 15,
                FontWeight = FontWeights.Bold,
                VerticalAlignment = VerticalAlignment.Center,
            });
            stack.Children.Add(nameLine);

            var scroller = new ScrollViewer
            {
                HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden,
                VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
                MaxWidth = 520,
                Focusable = false,
            };
            var chips = new StackPanel { Orientation = Orientation.Horizontal };
            foreach (var a in articles)
            {
                chips.Children.Add(new Border
                {
                    CornerRadius = new CornerRadius(8),
                    Background = new SolidColorBrush(Color.FromArgb(0x33, 0xD3, 0x2F, 0x2F)),
                    Padding = new Thickness(8, 3, 8, 3),
                    Margin = new Thickness(0, 0, 6, 0),
                    Child = new TextBlock { Text = a, Foreground = Brushes.White, FontSize = 12 },
                });
            }
            scroller.Content = chips;
            // колёсиком — горизонтальная прокрутка статей
            scroller.PreviewMouseWheel += (_, e) =>
            {
                scroller.ScrollToHorizontalOffset(scroller.HorizontalOffset - e.Delta);
                e.Handled = true;
            };
            stack.Children.Add(scroller);

            Grid.SetColumn(stack, 1);
            grid.Children.Add(photoBorder);
            grid.Children.Add(stack);
            return grid;
        }
    }
}
