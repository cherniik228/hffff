using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Microsoft.Win32;
using практикаРауль.Data;

namespace практикаРауль
{
    /// <summary>Окно 2 — анимация подсчёта очков, место и досье друзей.</summary>
    public partial class FriendWindow : Window
    {
        private readonly string _id;
        private readonly string _fullName;
        private readonly string? _photoPath;
        private readonly int _points;

        public FriendWindow(string id, string fullName, string? photoPath, int points)
        {
            InitializeComponent();
            _id = id; _fullName = fullName; _photoPath = photoPath; _points = points;
            IdLine.Text = $"Ваш уникальный ID: {id}";
            Loaded += (_, _) => StartAnimation();
        }

        // ---------- Фаза 1: очки и шкала ----------
        private async void StartAnimation()
        {
            var max = Crimes.TotalPossible;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            const double durationMs = 2600;

            double prevFrac = 0;
            int tickIdx = 0;
            var tcs = new TaskCompletionSource();

            var timer = new System.Windows.Threading.DispatcherTimer
            { Interval = TimeSpan.FromMilliseconds(30) };
            timer.Tick += (_, _) =>
            {
                double p = Math.Min(1, sw.Elapsed.TotalMilliseconds / durationMs);
                double eased = 1 - Math.Pow(1 - p, 3); // ease-out cubic
                int shown = (int)Math.Round(eased * _points);
                ScoreValue.Text = shown.ToString();

                double frac = eased * _points / max;
                ScaleFill.Width = Math.Clamp(frac, 0, 1) * 558;
                ScalePercent.Text = $"{Math.Round(frac * 100)}%";

                if (frac - prevFrac >= 0.04) { Sounds.Tick(tickIdx++); prevFrac = frac; }

                if (p >= 1)
                {
                    timer.Stop();
                    ScoreValue.Text = _points.ToString();
                    tcs.TrySetResult();
                }
            };
            timer.Start();
            await tcs.Task;
            await Task.Delay(700);

            // исчезновение текста и шкалы
            var fade = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(500))
            { EasingFunction = new QuadraticEase() };
            fade.Completed += (_, _) =>
            {
                ScorePhase.Visibility = Visibility.Hidden;
                ShowDossier();
            };
            if (ScaleFill.Parent is UIElement track)
                foreach (UIElement el in new UIElement[] { ScoreCaption, ScoreValue, ScorePointsLabel, track, IdLine })
                    el.BeginAnimation(OpacityProperty, fade);
        }

        // ---------- Фаза 2: досье ----------
        private async void ShowDossier()
        {
            var standard = Assets.Bitmap(
                Assets.Find("netanyahu.jpg", "netanyahu.png", "benjamin_netanyahu.jpg"), 400);
            NetanyahuImg.Source = Assets.Bitmap(CustomPhotoFile, 400) ?? standard;

            DossierPhase.Visibility = Visibility.Visible;
            DossierPhase.Opacity = 0;
            DossierPhase.BeginAnimation(OpacityProperty,
                new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(450)));

            var friends = Db.GetFriendsRanked();
            int myPlace = friends.FindIndex(f => f.Id == _id) + 1;

            // ячейки поднимаются вверх по очереди
            for (int i = 0; i < friends.Count; i++)
            {
                var f = friends[i];
                var name = f.Id == _id ? $"{f.LastName} {f.FirstName} (вы)" : $"{f.LastName} {f.FirstName}";
                var cell = new FriendCell(i + 1, name,
                                          Assets.Bitmap(f.PhotoPath, 200) ?? (f.Id == _id ? Assets.Bitmap(_photoPath, 200) : null),
                                          f.Articles)
                {
                    Margin = new Thickness(0, 0, 0, 10),
                    Opacity = 0,
                    RenderTransform = new TranslateTransform(0, 60),
                };
                FriendList.Children.Add(cell);

                var up = new TranslateTransform(0, 60);
                cell.RenderTransform = up;
                var animMove = new DoubleAnimation(60, 0, TimeSpan.FromMilliseconds(420))
                { EasingFunction = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.35 } };
                var animFade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(300));
                up.BeginAnimation(TranslateTransform.YProperty, animMove);
                cell.BeginAnimation(OpacityProperty, animFade);

                await Task.Delay(180);
            }

            BackBtn.Visibility = Visibility.Visible;
            ShowPlace(myPlace, friends.Count);
        }

        // ---------- Место + фанфары ----------
        private async void ShowPlace(int place, int total)
        {
            var (medal, caption) = place switch
            {
                1 => ("🥇", "ПЕРВОЕ МЕСТО!"),
                2 => ("🥈", "Второе место"),
                3 => ("🥉", "Третье место"),
                _ => ($"№{place}", $"Вы на {place} месте"),
            };
            PlaceMedal.Text = medal;
            PlaceText.Text = caption;
            PlaceSub.Text = place == 1
                ? "Полные фанфары — вы лучший друг Бенджамина!"
                : place <= 3
                    ? "Фанфары покрепче — ещё чуть-чуть до вершины!"
                    : $"{_points} очков из {Crimes.TotalPossible}. Добавьте преступления, чтобы подняться выше.";

            PlaceOverlay.Visibility = Visibility.Visible;
            PlaceOverlay.Opacity = 0;
            PlaceOverlay.BeginAnimation(OpacityProperty,
                new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(350)));

            var scale = new ScaleTransform(0.4, 0.4);
            PlaceMedal.RenderTransform = scale;
            PlaceMedal.RenderTransformOrigin = new Point(0.5, 0.5);
            scale.BeginAnimation(ScaleTransform.ScaleXProperty,
                new DoubleAnimation(0.4, 1.15, TimeSpan.FromMilliseconds(500)) { EasingFunction = new BackEase { Amplitude = 0.6 } });
            scale.BeginAnimation(ScaleTransform.ScaleYProperty,
                new DoubleAnimation(0.4, 1.15, TimeSpan.FromMilliseconds(500)) { EasingFunction = new BackEase { Amplitude = 0.6 } });

            Sounds.Fanfare(place); // чем ближе к первому месту — тем сильнее фанфары
            await Task.Delay(3200);

            var outAnim = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(400));
            outAnim.Completed += (_, _) => PlaceOverlay.Visibility = Visibility.Hidden;
            PlaceOverlay.BeginAnimation(OpacityProperty, outAnim);
        }

        // ---------- своё фото для Нетаньяху ----------
        private static string CustomPhotoFile =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "netanyahu_custom.jpg");

        /// <summary>Клик по фото Нетаньяху — выбрать своё изображение.</summary>
        private void NetanyahuPhoto_Click(object sender, MouseButtonEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Title = "Выберите своё фото",
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.webp|Все файлы|*.*"
            };
            if (dlg.ShowDialog(this) == true) SetNetanyahuPhoto(dlg.FileName);
        }

        /// <summary>Устанавливает своё фото: сразу в окне и сохраняет между запусками.</summary>
        private void SetNetanyahuPhoto(string sourcePath)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(CustomPhotoFile)!);
                File.Copy(sourcePath, CustomPhotoFile, overwrite: true);
            }
            catch { /* если копирование не удалось — показываем фото из выбранного файла */ }

            var bmp = Assets.Bitmap(CustomPhotoFile, 400) ?? Assets.Bitmap(sourcePath, 400);
            if (bmp != null) NetanyahuImg.Source = bmp;
        }

        /// <summary>ПКМ по фото — вернуть стандартное изображение.</summary>
        private void NetanyahuPhoto_Reset(object sender, MouseButtonEventArgs e)
        {
            try { if (File.Exists(CustomPhotoFile)) File.Delete(CustomPhotoFile); } catch { }
            NetanyahuImg.Source = Assets.Bitmap(
                Assets.Find("netanyahu.jpg", "netanyahu.png", "benjamin_netanyahu.jpg"), 400);
            e.Handled = true;
        }

        // ---------- назад ----------
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            var main = new MainWindow();
            Application.Current.MainWindow = main;
            main.Show();
            Close();
        }
    }
}
