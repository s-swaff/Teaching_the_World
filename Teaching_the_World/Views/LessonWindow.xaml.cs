using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Teaching_the_World.Views.Services;

namespace Teaching_the_World.Views
{
    public partial class LessonWindow : Window
    {
        private class Question
        {
            public string Text;
            public string[] Answers;
            public int CorrectIndex;

            public Question(string text, string[] answers, int correctIndex)
            {
                Text = text;
                Answers = answers;
                CorrectIndex = correctIndex;
            }
        }

        private List<Question> _questions = new List<Question>();
        private int _currentIndex = 0;
        private bool _answered = false;

        private string _subject;
        private int _lessonNumber;
        private int _userId;
        private readonly AuthService _auth = new AuthService();

        private DispatcherTimer _timer;
        private int _secondsLeft = 15;
        private bool _isBonus = false;

        public LessonWindow(string subject, int lessonNumber, int userId)
        {
            InitializeComponent();

            _subject = subject;
            _lessonNumber = lessonNumber;
            _userId = userId;
            _isBonus = lessonNumber >= 100;

            if (_isBonus)
            {
                txtHeader.Text = $"{subject} — 🏆 Бонусный урок";
                txtTimer.Visibility = Visibility.Visible;
            }
            else
            {
                txtHeader.Text = $"{subject} — Урок {lessonNumber}";
            }

            LoadQuestions(subject);
            ShowQuestion();
        }

        // ─────────────────────────────────────────────
        //  Таймер
        // ─────────────────────────────────────────────

        private void RestartTimer()
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Tick -= Timer_Tick;
            }

            _secondsLeft = 15;
            txtTimer.Text = $"⏱ {_secondsLeft} сек";
            txtTimer.Foreground = new SolidColorBrush(Color.FromRgb(0xE7, 0x4C, 0x3C));

            _timer = new DispatcherTimer();
            _timer.Interval = System.TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private void Timer_Tick(object sender, System.EventArgs e)
        {
            _secondsLeft--;
            txtTimer.Text = $"⏱ {_secondsLeft} сек";

            if (_secondsLeft <= 0)
            {
                _timer.Stop();

                MessageBox.Show("⏰ Время вышло! Бонусный урок не засчитан.",
                                "Время",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                this.Close();
            }
        }

        // ─────────────────────────────────────────────
        //  Вопросы
        // ─────────────────────────────────────────────

        private void LoadQuestions(string subject)
        {
            // БОНУСНЫЕ
            if (_lessonNumber >= 100)
            {
                _questions = GetBonusQuestions(subject);
                return;
            }

            // АНГЛИЙСКИЙ
            if (subject == "Английский язык")
            {
                if (_lessonNumber <= 6)
                {
                    var pool = new List<Question>
                    {
                        new Question("Как переводится «red»?",
                            new[] { "Синий", "Красный", "Зелёный", "Жёлтый" }, 1),
                        new Question("Как переводится «blue»?",
                            new[] { "Синий", "Красный", "Чёрный", "Белый" }, 0),
                        new Question("Как переводится «green»?",
                            new[] { "Оранжевый", "Розовый", "Зелёный", "Серый" }, 2),
                        new Question("Как переводится «yellow»?",
                            new[] { "Жёлтый", "Коричневый", "Фиолетовый", "Голубой" }, 0),
                        new Question("Как переводится «black»?",
                            new[] { "Белый", "Чёрный", "Красный", "Синий" }, 1),
                        new Question("Как переводится «white»?",
                            new[] { "Белый", "Серый", "Розовый", "Синий" }, 0)
                    };
                    _questions = PickFive(pool, _lessonNumber);
                }
                else if (_lessonNumber <= 12)
                {
                    var pool = new List<Question>
                    {
                        new Question("Как переводится «cat»?",
                            new[] { "Собака", "Кошка", "Мышь", "Птица" }, 1),
                        new Question("Как переводится «dog»?",
                            new[] { "Собака", "Кошка", "Лиса", "Волк" }, 0),
                        new Question("Как переводится «bird»?",
                            new[] { "Рыба", "Мышь", "Птица", "Кот" }, 2),
                        new Question("Как переводится «fish»?",
                            new[] { "Рыба", "Птица", "Собака", "Корова" }, 0),
                        new Question("Как переводится «horse»?",
                            new[] { "Корова", "Свинья", "Лошадь", "Овца" }, 2),
                        new Question("Как переводится «cow»?",
                            new[] { "Корова", "Коза", "Свинья", "Утка" }, 0)
                    };
                    _questions = PickFive(pool, _lessonNumber - 6);
                }
                else
                {
                    var pool = new List<Question>
                    {
                        new Question("Как будет «один» по-английски?",
                            new[] { "one", "two", "three", "four" }, 0),
                        new Question("Как будет «два» по-английски?",
                            new[] { "one", "two", "three", "five" }, 1),
                        new Question("Как будет «три» по-английски?",
                            new[] { "two", "four", "three", "six" }, 2),
                        new Question("Как будет «пять» по-английски?",
                            new[] { "four", "five", "six", "seven" }, 1),
                        new Question("Как будет «десять» по-английски?",
                            new[] { "nine", "eight", "ten", "seven" }, 2),
                        new Question("Как будет «семь» по-английски?",
                            new[] { "six", "seven", "eight", "nine" }, 1)
                    };
                    _questions = PickFive(pool, _lessonNumber - 12);
                }
                return;
            }

            // МАТЕМАТИКА
            if (subject == "Математика")
            {
                if (_lessonNumber <= 6)
                {
                    var pool = new List<Question>
                    {
                        new Question("Сколько будет 2 + 3?",
                            new[] { "4", "5", "6", "7" }, 1),
                        new Question("Сколько будет 1 + 4?",
                            new[] { "4", "5", "6", "3" }, 1),
                        new Question("Сколько будет 7 − 4?",
                            new[] { "2", "3", "4", "5" }, 1),
                        new Question("Сколько будет 5 + 5?",
                            new[] { "9", "10", "11", "12" }, 1),
                        new Question("Сколько будет 9 − 6?",
                            new[] { "1", "2", "3", "4" }, 2),
                        new Question("Сколько будет 4 + 4?",
                            new[] { "6", "7", "8", "9" }, 2)
                    };
                    _questions = PickFive(pool, _lessonNumber);
                }
                else if (_lessonNumber <= 12)
                {
                    var pool = new List<Question>
                    {
                        new Question("Сколько будет 12 + 8?",
                            new[] { "18", "19", "20", "21" }, 2),
                        new Question("Сколько будет 15 + 5?",
                            new[] { "19", "20", "21", "22" }, 1),
                        new Question("Сколько будет 14 + 6?",
                            new[] { "19", "20", "21", "22" }, 1),
                        new Question("Сколько будет 11 + 9?",
                            new[] { "19", "20", "21", "22" }, 1),
                        new Question("Сколько будет 13 + 7?",
                            new[] { "19", "20", "21", "22" }, 1),
                        new Question("Сколько будет 16 + 4?",
                            new[] { "19", "20", "21", "22" }, 1)
                    };
                    _questions = PickFive(pool, _lessonNumber - 6);
                }
                else
                {
                    var pool = new List<Question>
                    {
                        new Question("Сколько будет 25 − 7?",
                            new[] { "16", "17", "18", "19" }, 2),
                        new Question("Сколько будет 20 − 5?",
                            new[] { "14", "15", "16", "17" }, 1),
                        new Question("Сколько будет 18 − 9?",
                            new[] { "8", "9", "10", "11" }, 1),
                        new Question("Сколько будет 17 − 8?",
                            new[] { "8", "9", "10", "11" }, 1),
                        new Question("Сколько будет 16 − 7?",
                            new[] { "8", "9", "10", "11" }, 1),
                        new Question("Сколько будет 14 − 6?",
                            new[] { "7", "8", "9", "10" }, 1)
                    };
                    _questions = PickFive(pool, _lessonNumber - 12);
                }
                return;
            }

            // РУССКИЙ ЯЗЫК
            if (subject == "Русский язык")
            {
                if (_lessonNumber <= 6)
                {
                    var pool = new List<Question>
                    {
                        new Question("Сколько букв в русском алфавите?",
                            new[] { "30", "31", "32", "33" }, 3),
                        new Question("Какая буква идёт после «А»?",
                            new[] { "Б", "В", "Г", "Д" }, 0),
                        new Question("Какая буква идёт после «Д»?",
                            new[] { "Е", "Ё", "Ж", "З" }, 0),
                        new Question("Сколько гласных букв в русском алфавите?",
                            new[] { "8", "9", "10", "11" }, 2),
                        new Question("Сколько согласных букв в русском алфавите?",
                            new[] { "19", "20", "21", "22" }, 2),
                        new Question("Какая буква не обозначает звук?",
                            new[] { "А", "Ь", "К", "О" }, 1)
                    };
                    _questions = PickFive(pool, _lessonNumber);
                }
                else if (_lessonNumber <= 12)
                {
                    var pool = new List<Question>
                    {
                        new Question("Сколько слогов в слове «молоко»?",
                            new[] { "2", "3", "4", "5" }, 1),
                        new Question("Сколько слогов в слове «мама»?",
                            new[] { "1", "2", "3", "4" }, 1),
                        new Question("Сколько слогов в слове «кот»?",
                            new[] { "1", "2", "3", "4" }, 0),
                        new Question("Сколько слогов в слове «собака»?",
                            new[] { "2", "3", "4", "5" }, 1),
                        new Question("Сколько слогов в слове «яблоко»?",
                            new[] { "2", "3", "4", "5" }, 1),
                        new Question("Сколько слогов в слове «ёжик»?",
                            new[] { "1", "2", "3", "4" }, 1)
                    };
                    _questions = PickFive(pool, _lessonNumber - 6);
                }
                else
                {
                    var pool = new List<Question>
                    {
                        new Question("С какой буквы пишется начало предложения?",
                            new[] { "со строчной", "с большой", "с цифры", "с пробела" }, 1),
                        new Question("Что ставится в конце повествовательного предложения?",
                            new[] { "точка", "запятая", "тире", "двоеточие" }, 0),
                        new Question("Что ставится в конце вопросительного предложения?",
                            new[] { "точка", "запятая", "вопросительный знак", "тире" }, 2),
                        new Question("Как пишутся имена людей?",
                            new[] { "со строчной", "с большой", "через дефис", "с цифры" }, 1),
                        new Question("Сколько слов в предложении «Мама мыла раму»?",
                            new[] { "2", "3", "4", "5" }, 1),
                        new Question("Какое слово — имя собственное?",
                            new[] { "город", "река", "Москва", "гора" }, 2)
                    };
                    _questions = PickFive(pool, _lessonNumber - 12);
                }
                return;
            }

            // ЧТЕНИЕ
            if (subject == "Чтение")
            {
                if (_lessonNumber <= 6)
                {
                    var pool = new List<Question>
                    {
                        new Question("Кто написал «Сказку о рыбаке и рыбке»?",
                            new[] { "Толстой", "Пушкин", "Чуковский", "Маршак" }, 1),
                        new Question("Кто написал «Сказку о царе Салтане»?",
                            new[] { "Пушкин", "Чуковский", "Барто", "Маршак" }, 0),
                        new Question("Кто съел Колобка?",
                            new[] { "Заяц", "Волк", "Медведь", "Лиса" }, 3),
                        new Question("Кто жил в теремке?",
                            new[] { "Мышка-норушка", "Колобок", "Репка", "Лиса" }, 0),
                        new Question("Что тянули дед, бабка и внучка?",
                            new[] { "Репку", "Морковку", "Капусту", "Свёклу" }, 0),
                        new Question("Кто помог Золушке попасть на бал?",
                            new[] { "Фея", "Король", "Принц", "Кот" }, 0)
                    };
                    _questions = PickFive(pool, _lessonNumber);
                }
                else if (_lessonNumber <= 12)
                {
                    var pool = new List<Question>
                    {
                        new Question("Какое время года идёт после зимы?",
                            new[] { "осень", "весна", "лето", "зима" }, 1),
                        new Question("Какое время года самое жаркое?",
                            new[] { "зима", "весна", "лето", "осень" }, 2),
                        new Question("Сколько месяцев в году?",
                            new[] { "10", "11", "12", "13" }, 2),
                        new Question("Что появляется на деревьях весной?",
                            new[] { "листья", "снег", "яблоки", "сосульки" }, 0),
                        new Question("Какого цвета листья осенью?",
                            new[] { "синие", "жёлтые и красные", "чёрные", "белые" }, 1),
                        new Question("Кто просыпается весной после зимней спячки?",
                            new[] { "медведь", "волк", "лиса", "заяц" }, 0)
                    };
                    _questions = PickFive(pool, _lessonNumber - 6);
                }
                else
                {
                    var pool = new List<Question>
                    {
                        new Question("Кто написал «Игрушки»?",
                            new[] { "Маршак", "Чуковский", "Барто", "Толстой" }, 2),
                        new Question("Кто написал «Муху-Цокотуху»?",
                            new[] { "Чуковский", "Барто", "Михалков", "Пушкин" }, 0),
                        new Question("Кто написал «Дядя Стёпа»?",
                            new[] { "Михалков", "Барто", "Пушкин", "Чуковский" }, 0),
                        new Question("Кто написал «Мойдодыр»?",
                            new[] { "Пушкин", "Чуковский", "Маршак", "Барто" }, 1),
                        new Question("Кто написал «Вот какой рассеянный»?",
                            new[] { "Маршак", "Чуковский", "Барто", "Михалков" }, 0),
                        new Question("Как называется стихотворение про девочку, которая уронила мишку?",
                            new[] { "Мишка", "Зайка", "Слон", "Кот" }, 0)
                    };
                    _questions = PickFive(pool, _lessonNumber - 12);
                }
                return;
            }

            // ПРОГРАММИРОВАНИЕ
            if (subject == "Программирование")
            {
                if (_lessonNumber <= 6)
                {
                    var pool = new List<Question>
                    {
                        new Question("Что такое алгоритм?",
                            new[] { "Рисунок", "Последовательность действий", "Игра", "Число" }, 1),
                        new Question("Что такое команда?",
                            new[] { "Указание для исполнителя", "Рисунок", "Число", "Файл" }, 0),
                        new Question("Кто такой исполнитель?",
                            new[] { "Тот, кто выполняет команды", "Тот, кто пишет текст", "Тот, кто рисует", "Тот, кто читает" }, 0),
                        new Question("Что такое «цикл»?",
                            new[] { "Повторение действий", "Остановка", "Удаление", "Ошибка" }, 0),
                        new Question("Что такое «условие»?",
                            new[] { "Проверка «если — то»", "Прыжок", "Цикл", "Рисунок" }, 0),
                        new Question("Что такое «переменная»?",
                            new[] { "Ячейка для хранения данных", "Команда", "Ошибка", "Файл" }, 0)
                    };
                    _questions = PickFive(pool, _lessonNumber);
                }
                else if (_lessonNumber <= 12)
                {
                    var pool = new List<Question>
                    {
                        new Question("Какой алгоритм называется линейным?",
                            new[] { "Все команды по порядку", "С повторением", "С условием", "С ошибкой" }, 0),
                        new Question("Что произойдёт, если в цикле не будет условия выхода?",
                            new[] { "Программа остановится", "Зациклится", "Ускорится", "Ничего" }, 1),
                        new Question("Сколько раз выполнится цикл «повтори 5 раз»?",
                            new[] { "4", "5", "6", "10" }, 1),
                        new Question("Что делает команда «если … иначе …»?",
                            new[] { "Выбирает один из двух вариантов", "Повторяет", "Удаляет", "Рисует" }, 0),
                        new Question("Что такое блок-схема?",
                            new[] { "Рисунок алгоритма", "Команда", "Ошибка", "Файл" }, 0),
                        new Question("Что означает знак ромба в блок-схеме?",
                            new[] { "Начало", "Условие", "Действие", "Конец" }, 1)
                    };
                    _questions = PickFive(pool, _lessonNumber - 6);
                }
                else
                {
                    var pool = new List<Question>
                    {
                        new Question("Что делает команда «вывести на экран»?",
                            new[] { "Стирает", "Показывает текст", "Удаляет", "Сохраняет" }, 1),
                        new Question("Что такое «программа»?",
                            new[] { "Набор команд для компьютера", "Рисунок", "Игра", "Фильм" }, 0),
                        new Question("Что такое «ошибка» в программе?",
                            new[] { "Неправильная команда", "Рисунок", "Число", "Файл" }, 0),
                        new Question("Где хранятся переменные?",
                            new[] { "В памяти компьютера", "В корзине", "На столе", "В блокноте" }, 0),
                        new Question("Что делает команда «ввод»?",
                            new[] { "Получает данные от пользователя", "Стирает", "Рисует", "Удаляет" }, 0),
                        new Question("Что такое «отладка»?",
                            new[] { "Поиск ошибок в программе", "Удаление файлов", "Рисование", "Запуск" }, 0)
                    };
                    _questions = PickFive(pool, _lessonNumber - 12);
                }
                return;
            }

            // ШАХМАТЫ
            if (subject == "Шахматы")
            {
                if (_lessonNumber <= 6)
                {
                    var pool = new List<Question>
                    {
                        new Question("Сколько клеток на шахматной доске?",
                            new[] { "36", "49", "64", "81" }, 2),
                        new Question("Сколько фигур у каждого игрока?",
                            new[] { "12", "14", "16", "18" }, 2),
                        new Question("Какого цвета клетки на доске?",
                            new[] { "белые и чёрные", "красные и синие", "зелёные и жёлтые", "серые и белые" }, 0),
                        new Question("Сколько пешек у одного игрока?",
                            new[] { "6", "7", "8", "9" }, 2),
                        new Question("Какая фигура самая главная?",
                            new[] { "король", "ферзь", "ладья", "пешка" }, 0),
                        new Question("Какая фигура самая сильная?",
                            new[] { "король", "ферзь", "ладья", "слон" }, 1)
                    };
                    _questions = PickFive(pool, _lessonNumber);
                }
                else if (_lessonNumber <= 12)
                {
                    var pool = new List<Question>
                    {
                        new Question("Как ходит ладья?",
                            new[] { "По диагонали", "По прямой", "Буквой Г", "Как угодно" }, 1),
                        new Question("Как ходит слон?",
                            new[] { "По диагонали", "По прямой", "Буквой Г", "Как угодно" }, 0),
                        new Question("Как ходит конь?",
                            new[] { "По диагонали", "По прямой", "Буквой Г", "Как угодно" }, 2),
                        new Question("Как ходит ферзь?",
                            new[] { "Только по диагонали", "По прямой и по диагонали", "Буквой Г", "Только прямо" }, 1),
                        new Question("На сколько клеток ходит пешка вперёд?",
                            new[] { "на 1 или на 2", "на 3", "на 4", "как угодно" }, 0),
                        new Question("Как ходит король?",
                            new[] { "На одну клетку в любую сторону", "По всей доске", "Буквой Г", "По диагонали" }, 0)
                    };
                    _questions = PickFive(pool, _lessonNumber - 6);
                }
                else
                {
                    var pool = new List<Question>
                    {
                        new Question("С какого хода обычно начинают игру?",
                            new[] { "с пешки", "с ферзя", "с короля", "с ладьи" }, 0),
                        new Question("Что такое «шах»?",
                            new[] { "Угроза королю", "Победа", "Ничья", "Начало" }, 0),
                        new Question("Что такое «мат»?",
                            new[] { "Шах, от которого нет защиты", "Начало игры", "Ничья", "Ошибка" }, 0),
                        new Question("Что такое «рокировка»?",
                            new[] { "Ход королём и ладьёй", "Ход пешкой", "Ход конём", "Ход ферзём" }, 0),
                        new Question("Что такое «пат»?",
                            new[] { "Ничья", "Победа", "Шах", "Мат" }, 0),
                        new Question("Сколько ходов может сделать пешка с начальной позиции?",
                            new[] { "1 или 2", "3", "4", "5" }, 0)
                    };
                    _questions = PickFive(pool, _lessonNumber - 12);
                }
                return;
            }

            // МОЁ ТЕЛО (детская анатомия)
            if (subject == "Моё тело")
            {
                if (_lessonNumber <= 6)
                {
                    // Модуль 1 · Части тела
                    var pool = new List<Question>
                    {
                        new Question("Сколько у человека рук?",
                            new[] { "1", "2", "3", "4" }, 1),
                        new Question("Сколько у человека ног?",
                            new[] { "1", "2", "3", "4" }, 1),
                        new Question("Сколько пальцев на одной руке?",
                            new[] { "3", "4", "5", "6" }, 2),
                        new Question("Чем мы видим?",
                            new[] { "Ушами", "Глазами", "Носом", "Ртом" }, 1),
                        new Question("Чем мы слышим?",
                            new[] { "Глазами", "Ушами", "Носом", "Ртом" }, 1),
                        new Question("Чем мы чувствуем запахи?",
                            new[] { "Глазами", "Ушами", "Носом", "Ртом" }, 2)
                    };
                    _questions = PickFive(pool, _lessonNumber);
                }
                else if (_lessonNumber <= 12)
                {
                    // Модуль 2 · Органы чувств
                    var pool = new List<Question>
                    {
                        new Question("Сколько органов чувств у человека?",
                            new[] { "3", "4", "5", "6" }, 2),
                        new Question("Какой орган отвечает за зрение?",
                            new[] { "Глаза", "Уши", "Нос", "Язык" }, 0),
                        new Question("Какой орган отвечает за слух?",
                            new[] { "Глаза", "Уши", "Нос", "Кожа" }, 1),
                        new Question("Каким органом мы чувствуем вкус?",
                            new[] { "Носом", "Ушами", "Языком", "Глазами" }, 2),
                        new Question("Чем мы чувствуем прикосновения?",
                            new[] { "Кожей", "Носом", "Ушами", "Языком" }, 0),
                        new Question("Что помогает нам держать равновесие?",
                            new[] { "Уши", "Глаза", "Нос", "Рот" }, 0)
                    };
                    _questions = PickFive(pool, _lessonNumber - 6);
                }
                else
                {
                    // Модуль 3 · Как мы устроены внутри
                    var pool = new List<Question>
                    {
                        new Question("Какой орган качает кровь?",
                            new[] { "Сердце", "Мозг", "Желудок", "Лёгкие" }, 0),
                        new Question("Чем мы думаем?",
                            new[] { "Сердцем", "Мозгом", "Желудком", "Лёгкими" }, 1),
                        new Question("Куда попадает еда после того, как мы её проглотили?",
                            new[] { "В сердце", "В мозг", "В желудок", "В лёгкие" }, 2),
                        new Question("Чем мы дышим?",
                            new[] { "Сердцем", "Лёгкими", "Желудком", "Мозгом" }, 1),
                        new Question("Что защищает наши внутренние органы?",
                            new[] { "Кожа и кости", "Волосы", "Ногти", "Одежда" }, 0),
                        new Question("Что нужно делать, чтобы быть здоровым?",
                            new[] { "Много есть", "Заниматься спортом", "Мало спать", "Часто болеть" }, 1)
                    };
                    _questions = PickFive(pool, _lessonNumber - 12);
                }
                return;
            }

            // КОСМОС
            if (subject == "Космос")
            {
                if (_lessonNumber <= 6)
                {
                    // Модуль 1 · Солнечная система
                    var pool = new List<Question>
                    {
                        new Question("Как называется наша планета?",
                            new[] { "Марс", "Земля", "Луна", "Солнце" }, 1),
                        new Question("Сколько планет в Солнечной системе?",
                            new[] { "7", "8", "9", "10" }, 1),
                        new Question("Какая планета ближе всех к Солнцу?",
                            new[] { "Земля", "Меркурий", "Венера", "Марс" }, 1),
                        new Question("Что вращается вокруг Земли?",
                            new[] { "Солнце", "Луна", "Марс", "Юпитер" }, 1),
                        new Question("Какая планета самая большая?",
                            new[] { "Земля", "Юпитер", "Марс", "Венера" }, 1),
                        new Question("Что такое Солнце?",
                            new[] { "Планета", "Звезда", "Луна", "Комета" }, 1)
                    };
                    _questions = PickFive(pool, _lessonNumber);
                }
                else if (_lessonNumber <= 12)
                {
                    // Модуль 2 · Звёзды и галактики
                    var pool = new List<Question>
                    {
                        new Question("Что такое звёзды?",
                            new[] { "Большие раскалённые шары", "Планеты", "Луны", "Камни" }, 0),
                        new Question("Сколько звёзд на небе?",
                            new[] { "10", "100", "1000", "Очень много" }, 3),
                        new Question("Как называется наша галактика?",
                            new[] { "Андромеда", "Млечный Путь", "Большая Медведица", "Туманность" }, 1),
                        new Question("Что такое комета?",
                            new[] { "Звезда", "Планета", "Небесное тело с хвостом", "Луна" }, 2),
                        new Question("Что такое созвездие?",
                            new[] { "Группа звёзд", "Планета", "Луна", "Комета" }, 0),
                        new Question("Какое созвездие похоже на ковш?",
                            new[] { "Лев", "Большая Медведица", "Орион", "Рыбы" }, 1)
                    };
                    _questions = PickFive(pool, _lessonNumber - 6);
                }
                else
                {
                    // Модуль 3 · Космонавты
                    var pool = new List<Question>
                    {
                        new Question("Кто первым полетел в космос?",
                            new[] { "Гагарин", "Титов", "Леонов", "Армстронг" }, 0),
                        new Question("В каком году человек впервые полетел в космос?",
                            new[] { "1957", "1961", "1969", "1975" }, 1),
                        new Question("Как называется костюм космонавта?",
                            new[] { "Скафандр", "Костюм", "Комбинезон", "Пальто" }, 0),
                        new Question("Как называется транспорт для полёта в космос?",
                            new[] { "Самолёт", "Ракета", "Поезд", "Корабль" }, 1),
                        new Question("Кто первым вышел в открытый космос?",
                            new[] { "Гагарин", "Титов", "Леонов", "Армстронг" }, 2),
                        new Question("Как называется дом космонавтов на орбите?",
                            new[] { "Космическая станция", "Ракета", "Луна", "Спутник" }, 0)
                    };
                    _questions = PickFive(pool, _lessonNumber - 12);
                }
                return;
            }

            _questions = GetDefaultQuestions();
        }

        private List<Question> GetBonusQuestions(string subject)
        {
            if (subject == "Английский язык")
            {
                return new List<Question>
                {
                    new Question("Как переводится «orange»?",
                        new[] { "Апельсин", "Огурец", "Арбуз", "Яблоко" }, 0),
                    new Question("Как переводится «purple»?",
                        new[] { "Розовый", "Фиолетовый", "Серый", "Коричневый" }, 1),
                    new Question("Как переводится «brown»?",
                        new[] { "Синий", "Зелёный", "Коричневый", "Красный" }, 2),
                    new Question("Как переводится «pink»?",
                        new[] { "Розовый", "Жёлтый", "Белый", "Чёрный" }, 0),
                    new Question("Как переводится «grey»?",
                        new[] { "Золотой", "Серебряный", "Серый", "Голубой" }, 2)
                };
            }
            if (subject == "Математика")
            {
                return new List<Question>
                {
                    new Question("Сколько будет 12 + 8?",
                        new[] { "18", "19", "20", "21" }, 2),
                    new Question("Сколько будет 25 − 7?",
                        new[] { "16", "17", "18", "19" }, 2),
                    new Question("Сколько будет 6 × 3?",
                        new[] { "15", "16", "17", "18" }, 3),
                    new Question("Сколько будет 20 ÷ 4?",
                        new[] { "4", "5", "6", "7" }, 1),
                    new Question("Сколько будет 9 + 9?",
                        new[] { "16", "17", "18", "19" }, 2)
                };
            }
            if (subject == "Русский язык")
            {
                return new List<Question>
                {
                    new Question("Сколько букв в русском алфавите?",
                        new[] { "30", "31", "32", "33" }, 3),
                    new Question("Какая буква идёт после «Д»?",
                        new[] { "Е", "Ё", "Ж", "З" }, 0),
                    new Question("Сколько слогов в слове «молоко»?",
                        new[] { "2", "3", "4", "5" }, 1),
                    new Question("Какое слово пишется с большой буквы?",
                        new[] { "стол", "Москва", "кошка", "дерево" }, 1),
                    new Question("Какое слово — имя собственное?",
                        new[] { "город", "река", "Анна", "гора" }, 2)
                };
            }
            if (subject == "Чтение")
            {
                return new List<Question>
                {
                    new Question("Кто написал «Сказку о рыбаке и рыбке»?",
                        new[] { "Толстой", "Пушкин", "Чуковский", "Маршак" }, 1),
                    new Question("Кто автор «Мухи-Цокотухи»?",
                        new[] { "Чуковский", "Барто", "Михалков", "Пушкин" }, 0),
                    new Question("Кто написал «Игрушки»?",
                        new[] { "Маршак", "Чуковский", "Барто", "Толстой" }, 2),
                    new Question("Кто написал «Дядя Стёпа»?",
                        new[] { "Михалков", "Барто", "Пушкин", "Чуковский" }, 0),
                    new Question("Кто написал «Теремок»?",
                        new[] { "Пушкин", "народ", "Барто", "Маршак" }, 1)
                };
            }
            if (subject == "Программирование")
            {
                return new List<Question>
                {
                    new Question("Что такое алгоритм?",
                        new[] { "Рисунок", "Последовательность действий", "Игра", "Число" }, 1),
                    new Question("Что означает «цикл»?",
                        new[] { "Повторение", "Остановка", "Удаление", "Рисование" }, 0),
                    new Question("Что такое «переменная»?",
                        new[] { "Ячейка для хранения данных", "Команда", "Ошибка", "Файл" }, 0),
                    new Question("Что делает команда «вывести на экран»?",
                        new[] { "Стирает", "Показывает текст", "Удаляет", "Сохраняет" }, 1),
                    new Question("Что такое «условие»?",
                        new[] { "Проверка «если — то»", "Прыжок", "Цикл", "Рисунок" }, 0)
                };
            }
            if (subject == "Шахматы")
            {
                return new List<Question>
                {
                    new Question("Сколько клеток на шахматной доске?",
                        new[] { "36", "49", "64", "81" }, 2),
                    new Question("Сколько фигур у каждого игрока?",
                        new[] { "12", "14", "16", "18" }, 2),
                    new Question("Как ходит ладья?",
                        new[] { "По диагонали", "По прямой", "Буквой Г", "Как угодно" }, 1),
                    new Question("Как ходит слон?",
                        new[] { "По диагонали", "По прямой", "Буквой Г", "Как угодно" }, 0),
                    new Question("Как ходит конь?",
                        new[] { "По диагонали", "По прямой", "Буквой Г", "Как угодно" }, 2)
                };
            }
            if (subject == "Моё тело")
            {
                return new List<Question>
                {
                    new Question("Какой орган качает кровь?",
                        new[] { "Сердце", "Мозг", "Желудок", "Лёгкие" }, 0),
                    new Question("Чем мы думаем?",
                        new[] { "Сердцем", "Мозгом", "Желудком", "Лёгкими" }, 1),
                    new Question("Чем мы дышим?",
                        new[] { "Сердцем", "Лёгкими", "Желудком", "Мозгом" }, 1),
                    new Question("Сколько органов чувств у человека?",
                        new[] { "3", "4", "5", "6" }, 2),
                    new Question("Что нужно делать, чтобы быть здоровым?",
                        new[] { "Много есть", "Заниматься спортом", "Мало спать", "Часто болеть" }, 1)
                };
            }
            if (subject == "Космос")
            {
                return new List<Question>
                {
                    new Question("Кто первым полетел в космос?",
                        new[] { "Гагарин", "Титов", "Леонов", "Армстронг" }, 0),
                    new Question("Сколько планет в Солнечной системе?",
                        new[] { "7", "8", "9", "10" }, 1),
                    new Question("Как называется наша галактика?",
                        new[] { "Андромеда", "Млечный Путь", "Большая Медведица", "Туманность" }, 1),
                    new Question("Как называется костюм космонавта?",
                        new[] { "Скафандр", "Костюм", "Комбинезон", "Пальто" }, 0),
                    new Question("Что такое Солнце?",
                        new[] { "Планета", "Звезда", "Луна", "Комета" }, 1)
                };
            }
            return GetDefaultQuestions();
        }

        private List<Question> PickFive(List<Question> pool, int offset)
        {
            var result = new List<Question>();
            int start = ((offset - 1) % pool.Count + pool.Count) % pool.Count;

            for (int i = 0; i < 5 && i < pool.Count; i++)
            {
                result.Add(pool[(start + i) % pool.Count]);
            }
            return result;
        }

        private List<Question> GetDefaultQuestions()
        {
            return new List<Question>
            {
                new Question("Пробный вопрос по предмету.",
                    new[] { "Ответ 1", "Ответ 2", "Ответ 3", "Ответ 4" }, 0)
            };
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
            if (_timer != null) _timer.Stop();
            this.Close();
        }

        // ─────────────────────────────────────────────
        //  Логика урока
        // ─────────────────────────────────────────────

        private void ShowQuestion()
        {
            _answered = false;
            answersPanel.Children.Clear();
            txtFeedback.Text = "";
            btnNext.Visibility = Visibility.Collapsed;

            var q = _questions[_currentIndex];

            txtQuestion.Text = q.Text;
            txtProgress.Text = $"Вопрос {_currentIndex + 1} из {_questions.Count}";

            double totalWidth = 620;
            progressFill.Width = totalWidth * ((_currentIndex + 1) / (double)_questions.Count);

            for (int i = 0; i < q.Answers.Length; i++)
            {
                int idx = i;
                var btn = new Button
                {
                    Content = q.Answers[i],
                    Height = 50,
                    Margin = new Thickness(0, 6, 0, 6),
                    Background = new SolidColorBrush(Color.FromRgb(0xF5, 0xF7, 0xFA)),
                    Foreground = new SolidColorBrush(Color.FromRgb(0x2D, 0x3E, 0x50)),
                    FontSize = 16,
                    BorderThickness = new Thickness(0),
                    Cursor = Cursors.Hand,
                    HorizontalContentAlignment = HorizontalAlignment.Left,
                    Padding = new Thickness(20, 0, 0, 0)
                };
                btn.Resources.Add(typeof(Border), new Style(typeof(Border))
                {
                    Setters = { new Setter(Border.CornerRadiusProperty, new CornerRadius(10)) }
                });

                btn.Click += (s, e) => CheckAnswer(idx);
                answersPanel.Children.Add(btn);
            }

            if (_isBonus)
                RestartTimer();
        }

        private void CheckAnswer(int index)
        {
            if (_answered) return;
            _answered = true;

            if (_isBonus && _timer != null)
                _timer.Stop();

            var q = _questions[_currentIndex];
            bool isCorrect = index == q.CorrectIndex;

            for (int i = 0; i < answersPanel.Children.Count; i++)
            {
                if (answersPanel.Children[i] is Button b)
                {
                    if (i == q.CorrectIndex)
                    {
                        b.Background = new SolidColorBrush(Color.FromRgb(0xE8, 0xF5, 0xE9));
                        b.Foreground = new SolidColorBrush(Color.FromRgb(0x2E, 0x7D, 0x32));
                        b.BorderBrush = new SolidColorBrush(Color.FromRgb(0xA5, 0xD6, 0xA7));
                        b.BorderThickness = new Thickness(2);
                    }
                    else if (i == index && !isCorrect)
                    {
                        b.Background = new SolidColorBrush(Color.FromRgb(0xFD, 0xEC, 0xEA));
                        b.Foreground = new SolidColorBrush(Color.FromRgb(0xC6, 0x28, 0x28));
                        b.BorderBrush = new SolidColorBrush(Color.FromRgb(0xEF, 0x9A, 0x9A));
                        b.BorderThickness = new Thickness(2);
                    }
                    else
                    {
                        b.Background = new SolidColorBrush(Color.FromRgb(0xF5, 0xF7, 0xFA));
                        b.Foreground = new SolidColorBrush(Color.FromRgb(0xB0, 0xBE, 0xC5));
                        b.Opacity = 0.6;
                    }
                }
            }

            if (isCorrect)
            {
                txtFeedback.Text = "✅ Верно!";
                txtFeedback.Foreground = new SolidColorBrush(Color.FromRgb(0x2E, 0x7D, 0x32));
            }
            else
            {
                txtFeedback.Text = "❌ Неправильно";
                txtFeedback.Foreground = new SolidColorBrush(Color.FromRgb(0xC6, 0x28, 0x28));
            }

            btnNext.Visibility = Visibility.Visible;

            if (_currentIndex == _questions.Count - 1)
                btnNext.Content = "Завершить";
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            if (_currentIndex < _questions.Count - 1)
            {
                _currentIndex++;
                ShowQuestion();
            }
            else
            {
                if (_timer != null) _timer.Stop();

                try
                {
                    _auth.MarkLessonCompleted(_userId, _subject, _lessonNumber);
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show("Не удалось сохранить прогресс: " + ex.Message);
                }

                MessageBox.Show("🎉 Урок пройден! Молодец!",
                                "Поздравляем",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
                this.Close();
            }
        }
    }
}