using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using практикаРауль.Data;

namespace практикаРауль
{
    /// <summary>Окно 1 — анкета будущего «друга».</summary>
    public partial class MainWindow : Window
    {
        private readonly List<CrimeItem> _items = new();
        private string? _photoPath;

        public MainWindow()
        {
            InitializeComponent();

            Db.SeedDemoIfNeeded(); // демо-друзья, чтобы рейтинг был живым

            foreach (var crime in Crimes.List)
            {
                var item = new CrimeItem(crime);
                item.Toggled += OnCrimeToggled;
                _items.Add(item);
                CrimeList.Children.Add(item);
            }
        }

        // ---------- фото ----------
        private void Photo_Click(object sender, MouseButtonEventArgs e)
        {
            if (ReferenceEquals(e.OriginalSource, PhotoClear) || IsChildOf(PhotoClear, e.OriginalSource)) return;

            var dlg = new OpenFileDialog
            {
                Title = "Выберите своё фото",
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.webp|Все файлы|*.*"
            };
            if (dlg.ShowDialog(this) == true) SetPhoto(dlg.FileName);
        }

        private static bool IsChildOf(DependencyObject parent, object child) =>
            child is DependencyObject d && System.Windows.Media.VisualTreeHelper.GetParent(d) == parent;

        private void Photo_DragOver(object sender, DragEventArgs e) =>
            e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;

        private void Photo_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(DataFormats.FileDrop) is string[] { Length: > 0 } files)
                SetPhoto(files[0]);
        }

        private void PhotoClear_Click(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            SetPhoto(null);
        }

        private void SetPhoto(string? path)
        {
            _photoPath = path;
            var bmp = Assets.Bitmap(path, 400);
            PhotoImg.Source = bmp;
            PhotoHint.Visibility = bmp == null ? Visibility.Visible : Visibility.Collapsed;
            PhotoClear.Visibility = bmp == null ? Visibility.Collapsed : Visibility.Visible;
        }

        // ---------- валидация ----------
        private int SelectedCount => _items.Count(i => i.IsChecked);

        private void OnCrimeToggled()
        {
            int n = SelectedCount;
            CounterText.Text = n < 3
                ? $"Выбрано: {n} / нужно минимум 3"
                : $"Выбрано: {n} из {Crimes.List.Count}";
            Validate();
        }

        private void Validate(object sender, TextChangedEventArgs e) => Validate();

        private void Validate()
        {
            LastPh.Visibility = string.IsNullOrEmpty(LastNameBox.Text) ? Visibility.Visible : Visibility.Collapsed;
            FirstPh.Visibility = string.IsNullOrEmpty(FirstNameBox.Text) ? Visibility.Visible : Visibility.Collapsed;

            bool hasNames = !string.IsNullOrWhiteSpace(LastNameBox.Text) &&
                            !string.IsNullOrWhiteSpace(FirstNameBox.Text);
            int n = SelectedCount;
            bool ok = hasNames && n >= 3;

            BecomeFriendBtn.IsEnabled = ok;
            HintText.Text = ok
                ? ""
                : !hasNames
                    ? "Введите имя и фамилию"
                    : $"Выберите ещё хотя бы {3 - n} преступлени{(3 - n == 1 ? "е" : "я")}";
        }

        // ---------- стать другом ----------
        private void BecomeFriend_Click(object sender, RoutedEventArgs e)
        {
            if (!BecomeFriendBtn.IsEnabled) { Sounds.PlayError(); return; }

            var chosen = _items.Where(i => i.IsChecked).Select(i => i.Crime).ToList();
            string id = Db.SaveFriend(LastNameBox.Text, FirstNameBox.Text, _photoPath, chosen);

            var win = new FriendWindow(id, $"{LastNameBox.Text.Trim()} {FirstNameBox.Text.Trim()}",
                                        _photoPath, chosen.Sum(c => c.Points));
            Application.Current.MainWindow = win;
            Hide();
            win.Show();
        }
    }
}
