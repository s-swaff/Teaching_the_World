using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using Teaching_the_World.Views.Services;

namespace Teaching_the_World.Views
{
    public partial class ProfileWindow : Window
    {
        private int _userId;
        private readonly AuthService _auth = new AuthService();
        private string _selectedAvatarPath = null;

        public ProfileWindow(int userId)
        {
            InitializeComponent();
            _userId = userId;
            LoadProfile();
        }

        // ─────────────────────────────────────────────
        //  Загрузка данных
        // ─────────────────────────────────────────────

        private void LoadProfile()
        {
            var p = _auth.GetProfile(_userId);
            if (p == null) return;

            txtDisplayName.Text = p.DisplayName;
            txtPhone.Text = p.Phone;
            txtEmail.Text = p.Email;
            _selectedAvatarPath = p.AvatarPath;

            ShowAvatar(p.AvatarPath);
        }

        private void ShowAvatar(string path)
        {
            if (!string.IsNullOrWhiteSpace(path) && System.IO.File.Exists(path))
            {
                try
                {
                    var bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.UriSource = new System.Uri(path);
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.EndInit();
                    avatarImage.Source = bmp;
                    avatarHint.Visibility = Visibility.Collapsed;
                }
                catch { }
            }
        }

        // ─────────────────────────────────────────────
        //  Управление окном
        // ─────────────────────────────────────────────

        private void DragArea_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is System.Windows.Controls.Button) return;
            if (e.ButtonState == MouseButtonState.Pressed)
                this.DragMove();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // ─────────────────────────────────────────────
        //  Аватарка
        // ─────────────────────────────────────────────

        private void Avatar_Click(object sender, MouseButtonEventArgs e)
        {
            var dlg = new OpenFileDialog();
            dlg.Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp";

            if (dlg.ShowDialog() == true)
            {
                _selectedAvatarPath = dlg.FileName;
                ShowAvatar(_selectedAvatarPath);
            }
        }

        // ─────────────────────────────────────────────
        //  Сохранение профиля
        // ─────────────────────────────────────────────

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _auth.UpdateProfile(
                    _userId,
                    txtDisplayName.Text.Trim(),
                    txtPhone.Text.Trim(),
                    txtEmail.Text.Trim(),
                    _selectedAvatarPath);

                MessageBox.Show("Профиль сохранён!",
                                "Готово",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Не удалось сохранить: " + ex.Message);
            }
        }

        // ─────────────────────────────────────────────
        //  Смена пароля
        // ─────────────────────────────────────────────

        private void BtnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            string oldPass = txtOldPassword.Password;
            string newPass = txtNewPassword.Password;
            string confirm = txtConfirmPassword.Password;

            if (string.IsNullOrWhiteSpace(oldPass) ||
                string.IsNullOrWhiteSpace(newPass) ||
                string.IsNullOrWhiteSpace(confirm))
            {
                txtPasswordHint.Text = "Заполните все поля пароля";
                return;
            }

            if (newPass != confirm)
            {
                txtPasswordHint.Text = "Новые пароли не совпадают";
                return;
            }

            if (newPass.Length < 4)
            {
                txtPasswordHint.Text = "Новый пароль слишком короткий (мин. 4 символа)";
                return;
            }

            try
            {
                bool ok = _auth.ChangePassword(_userId, oldPass, newPass);

                if (ok)
                {
                    txtPasswordHint.Text = "";
                    MessageBox.Show("Пароль успешно изменён!",
                                    "Готово",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Information);

                    txtOldPassword.Clear();
                    txtNewPassword.Clear();
                    txtConfirmPassword.Clear();
                }
                else
                {
                    txtPasswordHint.Text = "Текущий пароль указан неверно";
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}