using System;
using System.Collections.Generic;
using System.Data.Entity;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using VeterinaryClinic.Connect;
using System.Data.SqlClient;
using VeterinaryClinic.Windows;
using VeterinaryClinic.Properties;

namespace VeterinaryClinic
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Свойства для привязки прав доступа
        public bool CanManageClients { get; set; }
        public bool CanManageAnimals { get; set; }
        public bool CanManageAppointments { get; set; }
        public bool CanManageServices { get; set; }
        public bool CanManagePayments { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
            DataContext = this;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            SetupUserPermissions();
            LoadData();
            UpdateStats();
            UpdateDashboard();
            UpdateUserInfo();
        }

        private void SetupUserPermissions()
        {
            // Устанавливаем права доступа на основе роли пользователя
            CanManageClients = SecurityManager.CanManageClients();
            CanManageAnimals = SecurityManager.CanManageAnimals();
            CanManageAppointments = SecurityManager.CanManageAppointments();
            CanManageServices = SecurityManager.CanManageServices();
            CanManagePayments = SecurityManager.CanManagePayments();

            // Обновляем привязки
            DataContext = null;
            DataContext = this;
        }

        private void UpdateUserInfo()
        {
            if (SecurityManager.CurrentUser != null)
            {
                string roleDisplayName = SecurityManager.GetUserRoleDisplayName(SecurityManager.CurrentUser.Role);
                txtWelcome.Text = $"Добро пожаловать, {SecurityManager.CurrentUser.FullName}!";
                txtUserInfo.Text = $"Пользователь: {SecurityManager.CurrentUser.Username} | Роль: {roleDisplayName}";
            }
        }

        private void LoadData()
        {
            try
            {
                dgClients.ItemsSource = Connection.entities.Clients.ToList();
                dgAnimals.ItemsSource = Connection.entities.Animals.Include(a => a.Clients).ToList();
                dgAppointments.ItemsSource = Connection.entities.Appointments
                    .Include(a => a.Animals)
                    .Include(a => a.Services)
                    .ToList();
                dgServices.ItemsSource = Connection.entities.Services.ToList();
                dgPayments.ItemsSource = Connection.entities.Payments.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateStats()
        {
            try
            {
                int clientsCount = Connection.entities.Clients.Count();
                int animalsCount = Connection.entities.Animals.Count();
                int appointmentsCount = Connection.entities.Appointments.Count();
                int todayAppointments = Connection.entities.Appointments
                    .Count(a => DbFunctions.TruncateTime(a.AppointmentDate) == DbFunctions.TruncateTime(DateTime.Today));

                txtStats.Text = $"Клиентов: {clientsCount} | Животных: {animalsCount} | Записей: {appointmentsCount} | Сегодня: {todayAppointments}";
            }
            catch (Exception ex)
            {
                txtStats.Text = "Ошибка загрузки статистики";
            }
        }

        private void UpdateDashboard()
        {
            try
            {
                // Обновляем счетчики
                txtClientsCount.Text = Connection.entities.Clients.Count().ToString();
                txtAnimalsCount.Text = Connection.entities.Animals.Count().ToString();
                txtTotalAppointments.Text = Connection.entities.Appointments.Count().ToString();
                txtTodayAppointments.Text = Connection.entities.Appointments
                    .Count(a => DbFunctions.TruncateTime(a.AppointmentDate) == DbFunctions.TruncateTime(DateTime.Today))
                    .ToString();

                // Ближайшие записи
                var recentAppointments = Connection.entities.Appointments
                    .Include(a => a.Animals)
                    .Include(a => a.Services)
                    .Where(a => a.AppointmentDate >= DateTime.Now)
                    .OrderBy(a => a.AppointmentDate)
                    .Take(10)
                    .ToList();

                dgRecentAppointments.ItemsSource = recentAppointments;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления дашборда: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Clients Management
        private void BtnAddClient_Click(object sender, RoutedEventArgs e)
        {
            if (!SecurityManager.CanManageClients())
            {
                MessageBox.Show("У вас нет прав для добавления клиентов!", "Доступ запрещен",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            AddEditClientWindow window = new AddEditClientWindow();
            if (window.ShowDialog() == true)
            {
                LoadData();
                UpdateStats();
                UpdateDashboard();
            }
        }

        private void BtnEditClient_Click(object sender, RoutedEventArgs e)
        {
            if (!SecurityManager.CanManageClients())
            {
                MessageBox.Show("У вас нет прав для редактирования клиентов!", "Доступ запрещен",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (dgClients.SelectedItem is Clients selectedClient)
            {
                AddEditClientWindow window = new AddEditClientWindow(selectedClient);
                if (window.ShowDialog() == true)
                {
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Выберите клиента для редактирования!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDeleteClient_Click(object sender, RoutedEventArgs e)
        {
            if (!SecurityManager.CanManageClients())
            {
                MessageBox.Show("У вас нет прав для удаления клиентов!", "Доступ запрещен",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (dgClients.SelectedItem is Clients selectedClient)
            {
                var result = MessageBox.Show($"Удалить клиента {selectedClient.FirstName}? Это действие нельзя отменить.",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        Connection.entities.Clients.Remove(selectedClient);
                        Connection.entities.SaveChanges();
                        LoadData();
                        UpdateStats();
                        UpdateDashboard();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите клиента для удаления!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void TxtClientSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = txtClientSearch.Text.ToLower();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                dgClients.ItemsSource = Connection.entities.Clients.ToList();
            }
            else
            {
                dgClients.ItemsSource = Connection.entities.Clients
                    .Where(c => c.FirstName.ToLower().Contains(searchText) ||
                               c.LastName.ToLower().Contains(searchText) ||
                               (c.Phone != null && c.Phone.Contains(searchText)) ||
                               (c.Email != null && c.Email.ToLower().Contains(searchText)))
                    .ToList();
            }
        }

        private void BtnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            txtClientSearch.Text = "";
            txtClientSearch.Focus();
        }

        // Animals Management
        private void BtnAddAnimal_Click(object sender, RoutedEventArgs e)
        {
            if (!SecurityManager.CanManageAnimals())
            {
                MessageBox.Show("У вас нет прав для добавления животных!", "Доступ запрещен",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            AddEditAnimalWindow window = new AddEditAnimalWindow();
            if (window.ShowDialog() == true)
            {
                LoadData();
                UpdateStats();
                UpdateDashboard();
            }
        }

        private void BtnEditAnimal_Click(object sender, RoutedEventArgs e)
        {
            if (!SecurityManager.CanManageAnimals())
            {
                MessageBox.Show("У вас нет прав для редактирования животных!", "Доступ запрещен",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (dgAnimals.SelectedItem is Animals selectedAnimal)
            {
                AddEditAnimalWindow window = new AddEditAnimalWindow(selectedAnimal);
                if (window.ShowDialog() == true)
                {
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Выберите животное для редактирования!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDeleteAnimal_Click(object sender, RoutedEventArgs e)
        {
            if (!SecurityManager.CanManageAnimals())
            {
                MessageBox.Show("У вас нет прав для удаления животных!", "Доступ запрещен",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (dgAnimals.SelectedItem is Animals selectedAnimal)
            {
                var result = MessageBox.Show($"Удалить животное {selectedAnimal.Name}? Это действие нельзя отменить.",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        Connection.entities.Animals.Remove(selectedAnimal);
                        Connection.entities.SaveChanges();
                        LoadData();
                        UpdateStats();
                        UpdateDashboard();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите животное для удаления!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Appointments Management
        private void BtnAddAppointment_Click(object sender, RoutedEventArgs e)
        {
            if (!SecurityManager.CanManageAppointments())
            {
                MessageBox.Show("У вас нет прав для создания записей!", "Доступ запрещен",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            AddEditAppointmentWindow window = new AddEditAppointmentWindow();
            if (window.ShowDialog() == true)
            {
                LoadData();
                UpdateStats();
                UpdateDashboard();
            }
        }

        private void BtnEditAppointment_Click(object sender, RoutedEventArgs e)
        {
            if (!SecurityManager.CanManageAppointments())
            {
                MessageBox.Show("У вас нет прав для редактирования записей!", "Доступ запрещен",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (dgAppointments.SelectedItem is Appointments selectedAppointment)
            {
                AddEditAppointmentWindow window = new AddEditAppointmentWindow(selectedAppointment);
                if (window.ShowDialog() == true)
                {
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Выберите запись для редактирования!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDeleteAppointment_Click(object sender, RoutedEventArgs e)
        {
            if (!SecurityManager.CanManageAppointments())
            {
                MessageBox.Show("У вас нет прав для удаления записей!", "Доступ запрещен",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (dgAppointments.SelectedItem is Appointments selectedAppointment)
            {
                var result = MessageBox.Show("Удалить выбранную запись? Это действие нельзя отменить.",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        Connection.entities.Appointments.Remove(selectedAppointment);
                        Connection.entities.SaveChanges();
                        LoadData();
                        UpdateStats();
                        UpdateDashboard();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите запись для удаления!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnCompleteAppointment_Click(object sender, RoutedEventArgs e)
        {
            if (!SecurityManager.CanManageAppointments())
            {
                MessageBox.Show("У вас нет прав для завершения записей!", "Доступ запрещен",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (dgAppointments.SelectedItem is Appointments selectedAppointment)
            {
                var result = MessageBox.Show("Завершить выбранную запись?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        selectedAppointment.Status = "Completed";
                        Connection.entities.SaveChanges();
                        LoadData();
                        UpdateDashboard();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите запись для завершения!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnPayment_Click(object sender, RoutedEventArgs e)
        {
            if (!SecurityManager.CanManagePayments())
            {
                MessageBox.Show("У вас нет прав для обработки платежей!", "Доступ запрещен",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            PaymentWindow paymentWindow = new PaymentWindow();
            paymentWindow.Show();
            this.Close();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
            UpdateStats();
            UpdateDashboard();
            MessageBox.Show("Данные обновлены!", "Обновление",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти?", "Подтверждение выхода",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                SecurityManager.CurrentUser = null;
                LoginWindow loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите закрыть приложение?", "Подтверждение закрытия",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
