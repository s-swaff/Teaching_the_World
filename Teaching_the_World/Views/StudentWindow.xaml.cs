using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Teaching_the_World.Views.Services;

namespace Teaching_the_World.Views
{
    public partial class StudentWindow : Window
    {
        private int _userId;
        private readonly AuthService _auth = new AuthService();

        public StudentWindow(int userId)
        {
            InitializeComponent();
            _userId = userId;

            LoadProfileName();
            lstSubjects.SelectedIndex = 0;
            UpdateTotalProgress();
            LoadAvatar();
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
        //  Профиль
        // ─────────────────────────────────────────────

        private void Profile_Click(object sender, MouseButtonEventArgs e)
        {
            var profile = new ProfileWindow(_userId);
            profile.Owner = this;
            profile.ShowDialog();

            LoadAvatar();
            LoadProfileName();
        }

        private void LoadAvatar()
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

                profileEllipse.Fill = new ImageBrush(bmp) { Stretch = Stretch.UniformToFill };
            }
            catch { }
        }

        private void LoadProfileName()
        {
            var p = _auth.GetProfile(_userId);
            if (p != null && !string.IsNullOrWhiteSpace(p.DisplayName))
                txtProfileName.Text = p.DisplayName;
            else
                txtProfileName.Text = "Ученик";
        }

        // ─────────────────────────────────────────────
        //  Смена предмета
        // ─────────────────────────────────────────────

        private void LstSubjects_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstSubjects.SelectedItem is ListBoxItem item)
            {
                string subject = item.Content.ToString();
                txtContentTitle.Text = subject;
                BuildLessonMap(subject);
                UpdateSubjectProgress(subject);
            }
        }

        // ─────────────────────────────────────────────
        //  Модули
        // ─────────────────────────────────────────────

        private class ModuleDef
        {
            public string Title;
            public List<(double X, double Y)> Lessons;

            public ModuleDef(string title)
            {
                Title = title;
                Lessons = new List<(double, double)>();
            }
        }

        private List<ModuleDef> GetModules(string subject)
        {
            var modules = new List<ModuleDef>();

            if (subject == "Английский язык")
            {
                var m1 = new ModuleDef("Модуль 1 · Цвета");
                m1.Lessons.Add((120, 80));
                m1.Lessons.Add((300, 160));
                m1.Lessons.Add((480, 240));
                m1.Lessons.Add((350, 340));
                m1.Lessons.Add((180, 430));
                m1.Lessons.Add((320, 530));
                modules.Add(m1);

                var m2 = new ModuleDef("Модуль 2 · Животные");
                m2.Lessons.Add((480, 800));
                m2.Lessons.Add((320, 900));
                m2.Lessons.Add((160, 1000));
                m2.Lessons.Add((330, 1100));
                m2.Lessons.Add((490, 1200));
                m2.Lessons.Add((330, 1300));
                modules.Add(m2);

                var m3 = new ModuleDef("Модуль 3 · Числа");
                m3.Lessons.Add((150, 1570));
                m3.Lessons.Add((330, 1670));
                m3.Lessons.Add((490, 1770));
                m3.Lessons.Add((330, 1870));
                m3.Lessons.Add((170, 1970));
                m3.Lessons.Add((350, 2070));
                modules.Add(m3);
            }
            else if (subject == "Математика")
            {
                var m1 = new ModuleDef("Модуль 1 · Счёт до 10");
                m1.Lessons.Add((130, 80));
                m1.Lessons.Add((310, 170));
                m1.Lessons.Add((480, 260));
                m1.Lessons.Add((340, 360));
                m1.Lessons.Add((180, 460));
                m1.Lessons.Add((330, 560));
                modules.Add(m1);

                var m2 = new ModuleDef("Модуль 2 · Сложение");
                m2.Lessons.Add((480, 830));
                m2.Lessons.Add((320, 930));
                m2.Lessons.Add((160, 1030));
                m2.Lessons.Add((330, 1130));
                m2.Lessons.Add((490, 1230));
                m2.Lessons.Add((330, 1330));
                modules.Add(m2);

                var m3 = new ModuleDef("Модуль 3 · Вычитание");
                m3.Lessons.Add((160, 1600));
                m3.Lessons.Add((340, 1700));
                m3.Lessons.Add((490, 1800));
                m3.Lessons.Add((330, 1900));
                m3.Lessons.Add((170, 2000));
                m3.Lessons.Add((350, 2100));
                modules.Add(m3);
            }
            else if (subject == "Русский язык")
            {
                var m1 = new ModuleDef("Модуль 1 · Буквы и звуки");
                m1.Lessons.Add((130, 80));
                m1.Lessons.Add((310, 170));
                m1.Lessons.Add((480, 260));
                m1.Lessons.Add((340, 360));
                m1.Lessons.Add((180, 460));
                m1.Lessons.Add((330, 560));
                modules.Add(m1);

                var m2 = new ModuleDef("Модуль 2 · Слоги и слова");
                m2.Lessons.Add((480, 830));
                m2.Lessons.Add((320, 930));
                m2.Lessons.Add((160, 1030));
                m2.Lessons.Add((330, 1130));
                m2.Lessons.Add((490, 1230));
                m2.Lessons.Add((330, 1330));
                modules.Add(m2);

                var m3 = new ModuleDef("Модуль 3 · Предложения");
                m3.Lessons.Add((160, 1600));
                m3.Lessons.Add((340, 1700));
                m3.Lessons.Add((490, 1800));
                m3.Lessons.Add((330, 1900));
                m3.Lessons.Add((170, 2000));
                m3.Lessons.Add((350, 2100));
                modules.Add(m3);
            }
            else if (subject == "Чтение")
            {
                var m1 = new ModuleDef("Модуль 1 · Сказки");
                m1.Lessons.Add((130, 80));
                m1.Lessons.Add((310, 170));
                m1.Lessons.Add((480, 260));
                m1.Lessons.Add((340, 360));
                m1.Lessons.Add((180, 460));
                m1.Lessons.Add((330, 560));
                modules.Add(m1);

                var m2 = new ModuleDef("Модуль 2 · Рассказы о природе");
                m2.Lessons.Add((480, 830));
                m2.Lessons.Add((320, 930));
                m2.Lessons.Add((160, 1030));
                m2.Lessons.Add((330, 1130));
                m2.Lessons.Add((490, 1230));
                m2.Lessons.Add((330, 1330));
                modules.Add(m2);

                var m3 = new ModuleDef("Модуль 3 · Стихи");
                m3.Lessons.Add((160, 1600));
                m3.Lessons.Add((340, 1700));
                m3.Lessons.Add((490, 1800));
                m3.Lessons.Add((330, 1900));
                m3.Lessons.Add((170, 2000));
                m3.Lessons.Add((350, 2100));
                modules.Add(m3);
            }
            else if (subject == "Программирование")
            {
                var m1 = new ModuleDef("Модуль 1 · Основы");
                m1.Lessons.Add((130, 80));
                m1.Lessons.Add((310, 170));
                m1.Lessons.Add((480, 260));
                m1.Lessons.Add((340, 360));
                m1.Lessons.Add((180, 460));
                m1.Lessons.Add((330, 560));
                modules.Add(m1);

                var m2 = new ModuleDef("Модуль 2 · Алгоритмы");
                m2.Lessons.Add((480, 830));
                m2.Lessons.Add((320, 930));
                m2.Lessons.Add((160, 1030));
                m2.Lessons.Add((330, 1130));
                m2.Lessons.Add((490, 1230));
                m2.Lessons.Add((330, 1330));
                modules.Add(m2);

                var m3 = new ModuleDef("Модуль 3 · Первые программы");
                m3.Lessons.Add((160, 1600));
                m3.Lessons.Add((340, 1700));
                m3.Lessons.Add((490, 1800));
                m3.Lessons.Add((330, 1900));
                m3.Lessons.Add((170, 2000));
                m3.Lessons.Add((350, 2100));
                modules.Add(m3);
            }
            else if (subject == "Шахматы")
            {
                var m1 = new ModuleDef("Модуль 1 · Доска и фигуры");
                m1.Lessons.Add((130, 80));
                m1.Lessons.Add((310, 170));
                m1.Lessons.Add((480, 260));
                m1.Lessons.Add((340, 360));
                m1.Lessons.Add((180, 460));
                m1.Lessons.Add((330, 560));
                modules.Add(m1);

                var m2 = new ModuleDef("Модуль 2 · Как ходят фигуры");
                m2.Lessons.Add((480, 830));
                m2.Lessons.Add((320, 930));
                m2.Lessons.Add((160, 1030));
                m2.Lessons.Add((330, 1130));
                m2.Lessons.Add((490, 1230));
                m2.Lessons.Add((330, 1330));
                modules.Add(m2);

                var m3 = new ModuleDef("Модуль 3 · Первые ходы");
                m3.Lessons.Add((160, 1600));
                m3.Lessons.Add((340, 1700));
                m3.Lessons.Add((490, 1800));
                m3.Lessons.Add((330, 1900));
                m3.Lessons.Add((170, 2000));
                m3.Lessons.Add((350, 2100));
                modules.Add(m3);
            }
            else if (subject == "Моё тело")
            {
                var m1 = new ModuleDef("Модуль 1 · Части тела");
                m1.Lessons.Add((130, 80));
                m1.Lessons.Add((310, 170));
                m1.Lessons.Add((480, 260));
                m1.Lessons.Add((340, 360));
                m1.Lessons.Add((180, 460));
                m1.Lessons.Add((330, 560));
                modules.Add(m1);

                var m2 = new ModuleDef("Модуль 2 · Органы чувств");
                m2.Lessons.Add((480, 830));
                m2.Lessons.Add((320, 930));
                m2.Lessons.Add((160, 1030));
                m2.Lessons.Add((330, 1130));
                m2.Lessons.Add((490, 1230));
                m2.Lessons.Add((330, 1330));
                modules.Add(m2);

                var m3 = new ModuleDef("Модуль 3 · Как мы устроены внутри");
                m3.Lessons.Add((160, 1600));
                m3.Lessons.Add((340, 1700));
                m3.Lessons.Add((490, 1800));
                m3.Lessons.Add((330, 1900));
                m3.Lessons.Add((170, 2000));
                m3.Lessons.Add((350, 2100));
                modules.Add(m3);
            }
            else if (subject == "Космос")
            {
                var m1 = new ModuleDef("Модуль 1 · Солнечная система");
                m1.Lessons.Add((130, 80));
                m1.Lessons.Add((310, 170));
                m1.Lessons.Add((480, 260));
                m1.Lessons.Add((340, 360));
                m1.Lessons.Add((180, 460));
                m1.Lessons.Add((330, 560));
                modules.Add(m1);

                var m2 = new ModuleDef("Модуль 2 · Звёзды и галактики");
                m2.Lessons.Add((480, 830));
                m2.Lessons.Add((320, 930));
                m2.Lessons.Add((160, 1030));
                m2.Lessons.Add((330, 1130));
                m2.Lessons.Add((490, 1230));
                m2.Lessons.Add((330, 1330));
                modules.Add(m2);

                var m3 = new ModuleDef("Модуль 3 · Космонавты");
                m3.Lessons.Add((160, 1600));
                m3.Lessons.Add((340, 1700));
                m3.Lessons.Add((490, 1800));
                m3.Lessons.Add((330, 1900));
                m3.Lessons.Add((170, 2000));
                m3.Lessons.Add((350, 2100));
                modules.Add(m3);
            }
            else
            {
                var m = new ModuleDef("Основные уроки");
                m.Lessons.Add((150, 100));
                m.Lessons.Add((330, 220));
                m.Lessons.Add((480, 340));
                modules.Add(m);
            }

            return modules;
        }

        // ─────────────────────────────────────────────
        //  Построение карты
        // ─────────────────────────────────────────────

        private void BuildLessonMap(string subject)
        {
            lessonCanvas.Children.Clear();

            var modules = GetModules(subject);
            HashSet<int> completed = _auth.GetCompletedLessons(_userId, subject);

            int totalLessons = 0;
            foreach (var m in modules) totalLessons += m.Lessons.Count;

            int currentLesson = -1;
            for (int n = 1; n <= totalLessons; n++)
            {
                if (!completed.Contains(n))
                {
                    currentLesson = n;
                    break;
                }
            }
            if (currentLesson == -1) currentLesson = totalLessons + 1;

            int globalNumber = 1;

            foreach (var module in modules)
            {
                if (module.Lessons.Count > 0)
                {
                    double firstY = module.Lessons[0].Y;

                    var titleBorder = new Border
                    {
                        Background = new SolidColorBrush(Color.FromRgb(0xF1, 0xF8, 0xE9)),
                        BorderBrush = new SolidColorBrush(Color.FromRgb(0xC5, 0xE1, 0xA5)),
                        BorderThickness = new Thickness(2),
                        CornerRadius = new CornerRadius(12),
                        Padding = new Thickness(16, 8, 16, 8)
                    };

                    var titleText = new TextBlock
                    {
                        Text = module.Title,
                        FontSize = 18,
                        FontWeight = FontWeights.Bold,
                        Foreground = new SolidColorBrush(Color.FromRgb(0x33, 0x69, 0x1E))
                    };

                    titleBorder.Child = titleText;

                    Canvas.SetLeft(titleBorder, 40);
                    Canvas.SetTop(titleBorder, firstY - 70);
                    lessonCanvas.Children.Add(titleBorder);
                }

                for (int i = 0; i < module.Lessons.Count - 1; i++)
                {
                    var line = new Line
                    {
                        X1 = module.Lessons[i].X + 40,
                        Y1 = module.Lessons[i].Y + 40,
                        X2 = module.Lessons[i + 1].X + 40,
                        Y2 = module.Lessons[i + 1].Y + 40,
                        Stroke = Brushes.LightGray,
                        StrokeThickness = 6,
                        StrokeDashArray = new DoubleCollection { 2, 1 },
                        StrokeStartLineCap = PenLineCap.Round,
                        StrokeEndLineCap = PenLineCap.Round
                    };
                    lessonCanvas.Children.Add(line);
                }

                for (int i = 0; i < module.Lessons.Count; i++)
                {
                    int number = globalNumber;
                    globalNumber++;

                    string state;
                    if (completed.Contains(number))
                        state = "done";
                    else if (number == currentLesson)
                        state = "current";
                    else
                        state = "locked";

                    var circle = CreateLessonCircle(number, state, subject);
                    Canvas.SetLeft(circle, module.Lessons[i].X);
                    Canvas.SetTop(circle, module.Lessons[i].Y);
                    lessonCanvas.Children.Add(circle);
                }
            }

            // Бонусные кружки — теперь для ВСЕХ предметов по 3
            (double X, double Y)[] bonusPositions = new (double, double)[]
            {
                (620, 400), (620, 1100), (620, 1800)
            };

            for (int i = 0; i < bonusPositions.Length; i++)
            {
                int bonusNumber = 100 + i + 1;
                var bonus = CreateBonusCircle(bonusNumber, subject);
                Canvas.SetLeft(bonus, bonusPositions[i].X);
                Canvas.SetTop(bonus, bonusPositions[i].Y);
                lessonCanvas.Children.Add(bonus);
            }

            UpdateTotalProgress();
            UpdateSubjectProgress(subject);
        }

        private Border CreateLessonCircle(int number, string state, string subject)
        {
            string bgColor;
            string symbol;

            switch (state)
            {
                case "done":
                    bgColor = "#7CB342";
                    symbol = "⭐";
                    break;
                case "current":
                    bgColor = "#FB8C00";
                    symbol = number.ToString();
                    break;
                default:
                    bgColor = "#CFD8DC";
                    symbol = "🔒";
                    break;
            }

            var circle = new Border
            {
                Width = 80,
                Height = 80,
                CornerRadius = new CornerRadius(40),
                Background = (Brush)new BrushConverter().ConvertFrom(bgColor),
                Cursor = Cursors.Hand,
                BorderBrush = Brushes.White,
                BorderThickness = new Thickness(4)
            };

            var text = new TextBlock
            {
                Text = symbol,
                FontSize = 26,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            circle.Child = text;

            circle.MouseLeftButtonDown += (s, e) =>
            {
                if (state == "locked")
                {
                    MessageBox.Show("Этот урок ещё закрыт. Пройди предыдущие!",
                                    "Урок закрыт",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Information);
                }
                else
                {
                    var lesson = new LessonWindow(subject, number, _userId);
                    lesson.Owner = this;
                    lesson.ShowDialog();
                    BuildLessonMap(subject);
                }
            };

            return circle;
        }

        private Border CreateBonusCircle(int number, string subject)
        {
            var circle = new Border
            {
                Width = 80,
                Height = 80,
                CornerRadius = new CornerRadius(40),
                Background = (Brush)new BrushConverter().ConvertFrom("#FFD54F"),
                Cursor = Cursors.Hand,
                BorderBrush = Brushes.White,
                BorderThickness = new Thickness(4)
            };

            var text = new TextBlock
            {
                Text = "🏆",
                FontSize = 34,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            circle.Child = text;

            circle.MouseLeftButtonDown += (s, e) =>
            {
                var lesson = new LessonWindow(subject, number, _userId);
                lesson.Owner = this;
                lesson.ShowDialog();
                BuildLessonMap(subject);
            };

            return circle;
        }

        // ─────────────────────────────────────────────
        //  Прогресс
        // ─────────────────────────────────────────────

        private void UpdateTotalProgress()
        {
            // 8 предметов × 18 уроков = 144
            int totalAllLessons = 144;

            int completed = _auth.GetTotalCompletedLessons(_userId);

            double percent = totalAllLessons == 0
                ? 0
                : (completed / (double)totalAllLessons) * 100;

            totalProgressFill.Width = 200 * (percent / 100.0);
            txtTotalProgress.Text = $"{percent:F0}%";
        }

        private void UpdateSubjectProgress(string subject)
        {
            // Все предметы — по 18 уроков
            int totalLessons = 18;

            var completedSet = _auth.GetCompletedLessons(_userId, subject);

            int completed = 0;
            foreach (var n in completedSet)
            {
                if (n < 100) completed++;
            }

            double percent = totalLessons == 0
                ? 0
                : (completed / (double)totalLessons) * 100;

            subjectProgressFill.Width = 200 * (percent / 100.0);
            txtSubjectProgress.Text = $"{percent:F0}%";
        }
    }
}