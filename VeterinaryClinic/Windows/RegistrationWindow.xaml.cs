using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;
using VeterinaryClinic.Connect;

namespace VeterinaryClinic.Windows
{
    /// <summary>
    /// Логика взаимодействия для RegistrationWindow.xaml
    /// </summary>
    public partial class RegistrationWindow : Window
    {
        public RegistrationWindow()
        {
            InitializeComponent();
            txtFullName.Focus();
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;
            string confirmPassword = txtConfirmPassword.Password;
            string role = (cmbRole.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Tag.ToString();

            // Валидация
            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
            {
                txtMessage.Text = "Заполните все поля!";
                return;
            }

            if (password != confirmPassword)
            {
                txtMessage.Text = "Пароли не совпадают!";
                return;
            }

            if (password.Length < 4)
            {
                txtMessage.Text = "Пароль должен содержать минимум 4 символа!";
                return;
            }

            try
            {
                // Проверка существующего пользователя
                if (Connection.entities.Users.Any(u => u.Username == username))
                {
                    txtMessage.Text = "Пользователь с таким логином уже существует!";
                    return;
                }

                // Создание нового пользователя
                Users newUser = new Users
                {
                    FullName = fullName,
                    Username = username,
                    Password = password,
                    Role = role,
                    CreatedDate = System.DateTime.Now
                };

                Connection.entities.Users.Add(newUser);
                Connection.entities.SaveChanges();

                MessageBox.Show("Регистрация успешно завершена! Теперь вы можете войти в систему.",
                    "Успешная регистрация", MessageBoxButton.OK, MessageBoxImage.Information);

                LoginWindow loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
            catch (System.Exception ex)
            {
                txtMessage.Text = $"Ошибка регистрации: {ex.Message}";
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private void TextBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                BtnRegister_Click(sender, e);
            }
        }
    }
}
