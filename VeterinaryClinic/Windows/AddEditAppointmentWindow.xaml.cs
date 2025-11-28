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
        public string AppointmentTime { get; set; }
        private bool isEditMode = false;

        public AddEditAppointmentWindow()
        {
            InitializeComponent();
            CurrentAppointment = new Appointments { AppointmentDate = DateTime.Now.AddDays(1) };
            WindowTitle = "Новая запись";
            LoadAnimals();
            LoadServices();
            DataContext = this;
        }

        public AddEditAppointmentWindow(Appointments appointment) : this()
        {
            CurrentAppointment = appointment;
            WindowTitle = "Редактирование записи";
            isEditMode = true;
            DataContext = this;
        }

        private void LoadAnimals()
        {
            var animals = Connection.entities.Animals.ToList()
                .Select(a => new
                {
                    a.AnimalId,
                    AnimalInfo = $"{a.Name} ({a.Species}) - {a.Clients.FirstName} {a.Clients.LastName}"
                }).ToList();
            cmbAnimals.ItemsSource = animals;
        }

        private void LoadServices()
        {
            cmbServices.ItemsSource = Connection.entities.Services.ToList();
        }

        private void CmbAnimals_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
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

        private void CmbServices_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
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

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentAppointment.AnimalId == 0 || CurrentAppointment.ServiceId == 0)
            {
                txtMessage.Text = "Выберите животное и услугу!";
                return;
            }

            try
            {
                // Комбинируем дату и время
                if (!string.IsNullOrEmpty(AppointmentTime) && dpDate.SelectedDate.HasValue)
                {
                    TimeSpan time = TimeSpan.Parse(AppointmentTime);
                    CurrentAppointment.AppointmentDate = dpDate.SelectedDate.Value.Date + time;
                }

                if (!isEditMode)
                {
                    CurrentAppointment.Status = "Scheduled";
                    Connection.entities.Appointments.Add(CurrentAppointment);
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
    }
}
