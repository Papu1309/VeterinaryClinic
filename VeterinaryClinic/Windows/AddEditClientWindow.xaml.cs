using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для AddEditClientWindow.xaml
    /// </summary>
    public partial class AddEditClientWindow : Window
    {
        public Clients CurrentClient { get; set; }
        public string WindowTitle { get; set; }
        private bool isEditMode = false;

        public AddEditClientWindow()
        {
            InitializeComponent();
            CurrentClient = new Clients();
            WindowTitle = "Добавление клиента";
            DataContext = this;
            txtFirstName.Focus();
        }

        public AddEditClientWindow(Clients client) : this()
        {
            CurrentClient = client;
            WindowTitle = "Редактирование клиента";
            isEditMode = true;
            DataContext = this;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(CurrentClient.FirstName))
            {
                txtMessage.Text = "Введите имя клиента!";
                txtFirstName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(CurrentClient.LastName))
            {
                txtMessage.Text = "Введите фамилию клиента!";
                txtLastName.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(CurrentClient.Email) && !IsValidEmail(CurrentClient.Email))
            {
                txtMessage.Text = "Введите корректный email адрес!";
                txtEmail.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(CurrentClient.Phone) && !IsValidPhone(CurrentClient.Phone))
            {
                txtMessage.Text = "Введите корректный номер телефона!";
                txtPhone.Focus();
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        private bool IsValidPhone(string phone)
        {
            try
            {
                var regex = new Regex(@"^[\+]?[0-9\-\s\(\)]{10,15}$");
                return regex.IsMatch(phone);
            }
            catch
            {
                return false;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                if (!isEditMode)
                {
                    CurrentClient.CreatedDate = System.DateTime.Now;
                    Connection.entities.Clients.Add(CurrentClient);
                }

                Connection.entities.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (System.Exception ex)
            {
                txtMessage.Text = $"Ошибка сохранения: {ex.Message}";
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void TextBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                BtnSave_Click(sender, e);
            }
        }
    }
}
