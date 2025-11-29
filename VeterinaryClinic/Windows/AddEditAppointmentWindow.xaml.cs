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
    /// Логика взаимодействия для AddEditAppointmentWindow.xaml
    /// </summary>
    public partial class AddEditAppointmentWindow : Window
    {
        public Appointments CurrentAppointment { get; set; }
        public string WindowTitle { get; set; }
        private bool isEditMode = false;
        private string _selectedTime;

        public AddEditAppointmentWindow()
        {
            InitializeComponent();
            CurrentAppointment = new Appointments
            {
                AppointmentDate = DateTime.Now.AddDays(1),
                Status = "Scheduled"
            };
            WindowTitle = "Новая запись";
            LoadAnimals();
            LoadServices();
            DataContext = this;

            // Устанавливаем время по умолчанию
            _selectedTime = "09:00";
            cmbTime.SelectedIndex = 1; // 09:00
        }

        public AddEditAppointmentWindow(Appointments appointment) : this()
        {
            CurrentAppointment = appointment;
            WindowTitle = "Редактирование записи";
            isEditMode = true;

            // Устанавливаем время из существующей записи
            if (appointment.AppointmentDate != null)
            {
                _selectedTime = appointment.AppointmentDate.ToString("HH:mm");

                // Находим и выбираем соответствующий элемент в комбобоксе
                foreach (ComboBoxItem item in cmbTime.Items)
                {
                    if (item.Content.ToString() == _selectedTime)
                    {
                        cmbTime.SelectedItem = item;
                        break;
                    }
                }

                dpDate.SelectedDate = appointment.AppointmentDate;
            }

            DataContext = this;
        }

        private void LoadAnimals()
        {
            try
            {
                var animals = Connection.entities.Animals.ToList()
                    .Select(a => new
                    {
                        a.AnimalId,
                        AnimalInfo = $"{a.Name} ({a.Species}) - {a.Clients.FirstName} {a.Clients.LastName}"
                    }).ToList();
                cmbAnimals.ItemsSource = animals;

                if (isEditMode && CurrentAppointment.AnimalId > 0)
                {
                    cmbAnimals.SelectedValue = CurrentAppointment.AnimalId;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки животных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadServices()
        {
            try
            {
                cmbServices.ItemsSource = Connection.entities.Services.ToList();

                if (isEditMode && CurrentAppointment.ServiceId > 0)
                {
                    cmbServices.SelectedValue = CurrentAppointment.ServiceId;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки услуг: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CmbAnimals_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbAnimals.SelectedItem != null)
            {
                dynamic selectedAnimal = cmbAnimals.SelectedItem;
                int animalId = selectedAnimal.AnimalId;
                var animal = Connection.entities.Animals.Find(animalId);
                if (animal != null)
                {
                    txtOwnerInfo.Text = $"{animal.Clients.FirstName} {animal.Clients.LastName} ({animal.Clients.Phone})";
                }
            }
        }

        private void CmbServices_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbServices.SelectedItem != null)
            {
                var service = cmbServices.SelectedItem as Services;
                if (service != null)
                {
                    txtPrice.Text = $"{service.Price} руб.";
                }
            }
        }

        private void CmbTime_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbTime.SelectedItem != null)
            {
                var selectedItem = cmbTime.SelectedItem as ComboBoxItem;
                if (selectedItem != null)
                {
                    _selectedTime = selectedItem.Content.ToString();
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentAppointment.AnimalId == 0 || CurrentAppointment.ServiceId == 0)
            {
                txtMessage.Text = "Выберите животное и услугу!";
                return;
            }

            if (dpDate.SelectedDate == null)
            {
                txtMessage.Text = "Выберите дату записи!";
                return;
            }

            try
            {
                // Исправленное преобразование времени
                DateTime appointmentDate = dpDate.SelectedDate.Value;

                if (!string.IsNullOrEmpty(_selectedTime))
                {
                    // Разбираем время вручную для надежности
                    string[] timeParts = _selectedTime.Split(':');
                    if (timeParts.Length == 2 &&
                        int.TryParse(timeParts[0], out int hours) &&
                        int.TryParse(timeParts[1], out int minutes))
                    {
                        if (hours >= 0 && hours <= 23 && minutes >= 0 && minutes <= 59)
                        {
                            appointmentDate = new DateTime(
                                appointmentDate.Year,
                                appointmentDate.Month,
                                appointmentDate.Day,
                                hours, minutes, 0);
                        }
                        else
                        {
                            txtMessage.Text = "Неверный формат времени! Используйте ЧЧ:ММ (например, 09:00)";
                            return;
                        }
                    }
                    else
                    {
                        txtMessage.Text = "Неверный формат времени! Используйте ЧЧ:ММ (например, 09:00)";
                        return;
                    }
                }
                else
                {
                    // Устанавливаем время по умолчанию, если не выбрано
                    appointmentDate = new DateTime(
                        appointmentDate.Year,
                        appointmentDate.Month,
                        appointmentDate.Day,
                        9, 0, 0);
                }

                CurrentAppointment.AppointmentDate = appointmentDate;

                if (!isEditMode)
                {
                    CurrentAppointment.Status = "Scheduled";
                    CurrentAppointment.CreatedDate = DateTime.Now;
                    Connection.entities.Appointments.Add(CurrentAppointment);
                }

                Connection.entities.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                txtMessage.Text = $"Ошибка сохранения: {ex.Message}";

                // Детальная информация об ошибке для отладки
                if (ex.InnerException != null)
                {
                    txtMessage.Text += $"\nДетали: {ex.InnerException.Message}";
                }
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
