using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Teaching_the_World.Views.Services;

namespace Teaching_the_World.Views
{
    public partial class TeacherWindow : Window
    {
        private readonly AuthService _auth = new AuthService();
        private List<StudentInfo> _students = new List<StudentInfo>();
        private int _userId;

        private readonly (string Name, int Lessons)[] _subjects = new (string, int)[]
        {
            ("Английский язык", 18),
            ("Математика", 18),
            ("Русский язык", 18),
            ("Чтение", 18),
            ("Программирование", 18),
            ("Шахматы", 18),
            ("Моё тело", 18),
            ("Космос", 18)
        };

        private int _totalAllLessons = 144;

        public TeacherWindow(int userId, string displayName)
        {
            InitializeComponent();

            _userId = userId;
            txtWelcome.Text = $"Здравствуйте, {displayName}!";

            LoadTeacherAvatar();

            LoadStudents();
            UpdateSummary();
            DrawEmptyChart();
        }

        // ─────────────────────────────────────────────
        //  Управление окном
        // ─────────────────────────────────────────────

        private void DragArea_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is Button) return;
            if (e.ButtonState == MouseButtonState.Pressed)
                this.DragMove();
        }

        private void BtnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // ─────────────────────────────────────────────
        //  Профиль учителя
        // ─────────────────────────────────────────────

        private void TeacherProfile_Click(object sender, MouseButtonEventArgs e)
        {
            var profile = new ProfileWindow(_userId);
            profile.Owner = this;
            profile.ShowDialog();

            // После закрытия профиля — обновляем аватарку и приветствие
            LoadTeacherAvatar();

            var p = _auth.GetProfile(_userId);
            if (p != null && !string.IsNullOrWhiteSpace(p.DisplayName))
                txtWelcome.Text = $"Здравствуйте, {p.DisplayName}!";
        }

        private void LoadTeacherAvatar()
        {
            var p = _auth.GetProfile(_userId);
            if (p == null || string.IsNullOrWhiteSpace(p.AvatarPath)) return;
            if (!System.IO.File.Exists(p.AvatarPath)) return;

            try
            {
                var bmp = new System.Windows.Media.Imaging.BitmapImage();
                bmp.BeginInit();
                bmp.UriSource = new System.Uri(p.AvatarPath);
                bmp.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                bmp.EndInit();

                teacherProfileEllipse.Fill = new ImageBrush(bmp) { Stretch = Stretch.UniformToFill };
            }
            catch { }
        }

        // ─────────────────────────────────────────────
        //  Загрузка данных
        // ─────────────────────────────────────────────

        private void LoadStudents()
        {
            _students = _auth.GetAllStudents();

            lstStudents.Items.Clear();

            foreach (var s in _students)
            {
                var item = new ListBoxItem();
                item.Content = s.DisplayName;
                item.Padding = new Thickness(10, 8, 10, 8);
                item.Tag = s;
                lstStudents.Items.Add(item);
            }

            if (lstStudents.Items.Count > 0)
                lstStudents.SelectedIndex = 0;
        }

        private void UpdateSummary()
        {
            int totalStudents = _students.Count;
            txtTotalStudents.Text = totalStudents.ToString();

            int totalCompleted = 0;
            string bestName = "—";
            int bestCompleted = -1;

            foreach (var s in _students)
            {
                int c = _auth.GetTotalCompletedLessons(s.UserID);
                totalCompleted += c;

                if (c > bestCompleted)
                {
                    bestCompleted = c;
                    bestName = s.DisplayName;
                }
            }

            txtTotalCompleted.Text = totalCompleted.ToString();

            int possibleTotal = totalStudents * _totalAllLessons;
            double avgPercent = possibleTotal == 0
                ? 0
                : (totalCompleted / (double)possibleTotal) * 100;

            txtAverageProgress.Text = $"{avgPercent:F0}%";

            if (totalStudents > 0 && bestCompleted > 0)
                txtBestStudent.Text = $"{bestName} ({bestCompleted})";
            else
                txtBestStudent.Text = "—";
        }

        // ─────────────────────────────────────────────
        //  Выбор ученика
        // ─────────────────────────────────────────────

        private void LstStudents_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstStudents.SelectedItem is ListBoxItem item && item.Tag is StudentInfo student)
            {
                ShowStudent(student);
            }
        }

        private void ShowStudent(StudentInfo student)
        {
            txtSelectedStudent.Text = student.DisplayName;

            int totalCompleted = _auth.GetTotalCompletedLessons(student.UserID);
            double percent = _totalAllLessons == 0
                ? 0
                : (totalCompleted / (double)_totalAllLessons) * 100;

            txtSelectedInfo.Text =
                $"Пройдено уроков: {totalCompleted} из {_totalAllLessons}   •   " +
                $"Общий прогресс: {percent:F0}%";

            DrawChart(student);
        }

        // ─────────────────────────────────────────────
        //  Диаграмма
        // ─────────────────────────────────────────────

        private void DrawEmptyChart()
        {
            chartCanvas.Children.Clear();

            var empty = new TextBlock
            {
                Text = "Выберите ученика слева, чтобы увидеть прогресс по предметам",
                FontSize = 14,
                Foreground = new SolidColorBrush(Color.FromRgb(0x90, 0xA4, 0xAE)),
                TextWrapping = TextWrapping.Wrap,
                Width = 500,
                TextAlignment = TextAlignment.Center
            };
            Canvas.SetLeft(empty, 50);
            Canvas.SetTop(empty, 100);
            chartCanvas.Children.Add(empty);
        }

        private void DrawChart(StudentInfo student)
        {
            chartCanvas.Children.Clear();

            // Размеры
            double chartWidth = 680;
            double chartHeight = 380;
            double leftPadding = 60;
            double topPadding = 50;
            double barSpacing = 14;

            // Заголовок
            var title = new TextBlock
            {
                Text = "Прогресс по предметам",
                FontSize = 15,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(0x2D, 0x3E, 0x50))
            };
            Canvas.SetLeft(title, leftPadding);
            Canvas.SetTop(title, 5);
            chartCanvas.Children.Add(title);

            double areaTop = topPadding + 20;
            double areaBottom = areaTop + chartHeight;
            double areaLeft = leftPadding;
            double areaRight = leftPadding + chartWidth;

            // Сетка
            for (int i = 0; i <= 4; i++)
            {
                double pct = i * 25;
                double y = areaBottom - (pct / 100.0) * chartHeight;

                var line = new Line
                {
                    X1 = areaLeft,
                    Y1 = y,
                    X2 = areaRight,
                    Y2 = y,
                    Stroke = new SolidColorBrush(Color.FromRgb(0xE0, 0xE6, 0xED)),
                    StrokeThickness = 1
                };
                chartCanvas.Children.Add(line);

                var label = new TextBlock
                {
                    Text = $"{pct}%",
                    FontSize = 11,
                    Foreground = new SolidColorBrush(Color.FromRgb(0x90, 0xA4, 0xAE))
                };
                Canvas.SetLeft(label, 10);
                Canvas.SetTop(label, y - 8);
                chartCanvas.Children.Add(label);
            }

            // Столбцы
            int count = _subjects.Length;
            double totalSpacing = barSpacing * (count + 1);
            double barWidth = (chartWidth - totalSpacing) / count;

            var colors = new string[]
            {
                "#4A90D9", "#7CB342", "#FB8C00", "#E74C3C",
                "#9C27B0", "#00BCD4", "#FF9800", "#3F51B5"
            };

            for (int i = 0; i < count; i++)
            {
                string subject = _subjects[i].Name;
                int total = _subjects[i].Lessons;

                var completedSet = _auth.GetCompletedLessons(student.UserID, subject);

                int completed = 0;
                foreach (var n in completedSet)
                {
                    if (n < 100) completed++;
                }

                double percent = total == 0
                    ? 0
                    : (completed / (double)total) * 100;

                // Минимальная высота 8 px, если что-то пройдено — иначе 3 px «нулевой маркер»
                double barHeight = (percent / 100.0) * chartHeight;
                if (percent > 0 && barHeight < 8) barHeight = 8;
                if (percent == 0) barHeight = 3;

                double x = areaLeft + barSpacing + i * (barWidth + barSpacing);
                double y = areaBottom - barHeight;

                // Столбик
                var bar = new Rectangle
                {
                    Width = barWidth,
                    Height = barHeight,
                    RadiusX = 6,
                    RadiusY = 6,
                    Fill = (Brush)new BrushConverter().ConvertFrom(colors[i % colors.Length])
                };
                Canvas.SetLeft(bar, x);
                Canvas.SetTop(bar, y);
                chartCanvas.Children.Add(bar);

                // Процент над столбиком
                var percentText = new TextBlock
                {
                    Text = $"{percent:F0}%",
                    FontSize = 11,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = new SolidColorBrush(Color.FromRgb(0x2D, 0x3E, 0x50))
                };
                Canvas.SetLeft(percentText, x + barWidth / 2 - 13);
                Canvas.SetTop(percentText, y - 20);
                chartCanvas.Children.Add(percentText);

                // Подпись под столбиком: короткое имя + «N/18»
                string shortName = ShortenSubject(subject);

                var label = new TextBlock
                {
                    Text = shortName,
                    FontSize = 11,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = new SolidColorBrush(Color.FromRgb(0x54, 0x6E, 0x7A)),
                    Width = barWidth + barSpacing,
                    TextAlignment = TextAlignment.Center,
                    TextWrapping = TextWrapping.Wrap
                };
                Canvas.SetLeft(label, x - barSpacing / 2);
                Canvas.SetTop(label, areaBottom + 5);
                chartCanvas.Children.Add(label);

                var countLabel = new TextBlock
                {
                    Text = $"{completed}/{total}",
                    FontSize = 10,
                    Foreground = new SolidColorBrush(Color.FromRgb(0x90, 0xA4, 0xAE)),
                    Width = barWidth + barSpacing,
                    TextAlignment = TextAlignment.Center
                };
                Canvas.SetLeft(countLabel, x - barSpacing / 2);
                Canvas.SetTop(countLabel, areaBottom + 25);
                chartCanvas.Children.Add(countLabel);
            }
        }

        private string ShortenSubject(string subject)
        {
            switch (subject)
            {
                case "Английский язык": return "Англ.";
                case "Математика": return "Матем.";
                case "Русский язык": return "Рус.";
                case "Чтение": return "Чтение";
                case "Программирование": return "Прогр.";
                case "Шахматы": return "Шахматы";
                case "Моё тело": return "Тело";
                case "Космос": return "Космос";
                default: return subject;
            }
        }
    }
}