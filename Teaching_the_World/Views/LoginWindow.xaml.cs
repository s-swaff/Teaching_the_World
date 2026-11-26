using System.Windows;
using System.Windows.Input;
using Teaching_the_World.Views.Services;

namespace Teaching_the_World.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void DragArea_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is System.Windows.Controls.Button) return;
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

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                txtHint.Text = "Заполните все поля";
                return;
            }

            try
            {
                var auth = new AuthService();
                var result = auth.Authenticate(login, password);

                if (result.Success)
                {
                    if (result.Role == "Student")
                    {
                        var student = new StudentWindow(result.UserID);
                        student.Show();
                        this.Close();
                    }
                    else if (result.Role == "Teacher")
                    {
                        var teacher = new TeacherWindow(result.UserID, result.DisplayName);
                        teacher.Show();
                        this.Close();
                    }
                }
                else
                {
                    txtHint.Text = "Неверный логин или пароль";
                }
            }
            catch (System.Exception ex)
            {
                txtHint.Text = "Ошибка подключения к БД";
                MessageBox.Show(ex.Message);
            }
        }
    }
}