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
using VeterinaryClinic.Properties;
using VeterinaryClinic.Windows;

namespace VeterinaryClinic.Windows
{
    /// <summary>
    /// Логика взаимодействия для PaymentWindow.xaml
    /// </summary>
    public partial class PaymentWindow : Window
    {
        public PaymentWindow()
        {
            InitializeComponent();
            LoadAppointments();
        }

        private void LoadAppointments()
        {
            var appointments = Connection.entities.Appointments
                .Where(a => a.Status == "Completed")
                .ToList()
                .Select(a => new
                {
                    a.AppointmentId,
                    AnimalName = a.Animals.Name,
                    ServiceName = a.Services.ServiceName,
                    Price = a.Services.Price,
                    AppointmentInfo = $"{a.Animals.Name} - {a.Services.ServiceName} - {a.AppointmentDate:dd.MM.yyyy} - {a.Services.Price} руб."
                }).ToList();

            cmbAppointments.ItemsSource = appointments;
        }

        private void CmbAppointments_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cmbAppointments.SelectedItem != null)
            {
                dynamic selectedAppointment = cmbAppointments.SelectedItem;
                txtAmount.Text = selectedAppointment.Price.ToString("F2");
            }
        }

        private void BtnProcessPayment_Click(object sender, RoutedEventArgs e)
        {
            if (cmbAppointments.SelectedItem == null)
            {
                txtMessage.Text = "Выберите запись для оплаты!";
                return;
            }

            if (string.IsNullOrEmpty(txtAmount.Text) || !decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                txtMessage.Text = "Введите корректную сумму!";
                return;
            }

            try
            {
                dynamic selectedAppointment = cmbAppointments.SelectedItem;
                int appointmentId = selectedAppointment.AppointmentId;

                string paymentMethod = rbCash.IsChecked == true ? "Наличные" : "Карта";

                // Проверяем, не оплачена ли уже эта запись
                var existingPayment = Connection.entities.Payments
                    .FirstOrDefault(p => p.AppointmentId == appointmentId && p.IsCompleted == true);

                if (existingPayment != null)
                {
                    txtMessage.Text = "Эта запись уже оплачена!";
                    return;
                }

                Payments payment = new Payments
                {
                    AppointmentId = appointmentId,
                    Amount = amount,
                    PaymentMethod = paymentMethod,
                    PaymentDate = DateTime.Now,
                    IsCompleted = true
                };

                Connection.entities.Payments.Add(payment);
                Connection.entities.SaveChanges();

                MessageBox.Show($"Оплата прошла успешно!\nСпособ оплаты: {paymentMethod}\nСумма: {amount} руб.\nЗапись ID: {appointmentId}");

                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                txtMessage.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
