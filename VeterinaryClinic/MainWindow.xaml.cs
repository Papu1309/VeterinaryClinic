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
using System.Data.Entity.Core.Objects;

namespace VeterinaryClinic
{

    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Свойства для привязки прав доступа
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверяем подключение к базе
                if (!CheckDatabaseConnection())
                {
                    MessageBox.Show("Не удалось подключиться к базе данных. Приложение будет закрыто.",
                        "Ошибка подключения", MessageBoxButton.OK, MessageBoxImage.Error);
                    this.Close();
                    return;
                }

                SetupUserPermissions();
                LoadAllData();
                UpdateUserInfo();

                MessageBox.Show("Данные успешно загружены!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке приложения: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CheckDatabaseConnection()
        {
            try
            {
                // Простая проверка подключения
                var test = Connection.entities.Users.Count();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных:\n{ex.Message}\n\n" +
                    "Убедитесь, что:\n" +
                    "1. SQL Server запущен\n" +
                    "2. База данных VeterinaryClinic существует\n" +
                    "3. Connection string настроен правильно",
                    "Ошибка подключения", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private void SetupUserPermissions()
        {
            if (SecurityManager.CurrentUser == null) return;

            bool canEdit = SecurityManager.CanManageClients();

            // Устанавливаем видимость кнопок
            btnAddClient.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
            btnEditClient.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
            btnDeleteClient.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;

            btnAddAnimal.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
            btnEditAnimal.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
            btnDeleteAnimal.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;

            btnAddAppointment.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
            btnEditAppointment.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
            btnDeleteAppointment.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
            btnCompleteAppointment.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;

            btnPayment.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;

            // Вкладка услуг только для администраторов
            if (SecurityManager.CurrentUser.Role != "Admin")
            {
                // Находим вкладку услуг и скрываем ее
                foreach (TabItem item in tabControl.Items)
                {
                    if (item.Header.ToString().Contains("🩺"))
                    {
                        item.Visibility = Visibility.Collapsed;
                        break;
                    }
                }
            }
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

        private void LoadAllData()
        {
            try
            {
                // Очищаем текущие данные
                dgClients.ItemsSource = null;
                dgAnimals.ItemsSource = null;
                dgAppointments.ItemsSource = null;
                dgServices.ItemsSource = null;
                dgPayments.ItemsSource = null;
                dgRecentAppointments.ItemsSource = null;
                dgServiceStats.ItemsSource = null;

                // Загружаем данные последовательно
                LoadClients();
                LoadAnimals();
                LoadAppointments();
                LoadServices();
                LoadPayments();
                LoadStatistics();

                UpdateStatsText();

                // Принудительно обновляем отображение
                CommandManager.InvalidateRequerySuggested();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void RefreshDataGrids()
        {
            // Принудительно обновляем все DataGrid
            dgClients.Items.Refresh();
            dgAnimals.Items.Refresh();
            dgAppointments.Items.Refresh();
            dgServices.Items.Refresh();
            dgPayments.Items.Refresh();
            dgRecentAppointments.Items.Refresh();
            dgServiceStats.Items.Refresh();
        }

        private void LoadClients()
        {
            try
            {
                var clients = Connection.entities.Clients.ToList();
                dgClients.ItemsSource = clients;
                System.Diagnostics.Debug.WriteLine($"Загружено клиентов: {clients.Count}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки клиентов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadAnimals()
        {
            try
            {
                var animals = Connection.entities.Animals
                    .Include(a => a.Clients)  // Загружаем клиента
                    .ToList();
                dgAnimals.ItemsSource = animals;
                System.Diagnostics.Debug.WriteLine($"Загружено животных: {animals.Count}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки животных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadAppointments()
        {
            try
            {
                // Явно загружаем связанные данные
                var appointments = Connection.entities.Appointments
                    .Include(a => a.Animals)  // Загружаем животное
                    .Include(a => a.Services) // Загружаем услугу
                    .ToList();

                dgAppointments.ItemsSource = appointments;

                // Загружаем ближайшие записи для статистики
                var recentAppointments = appointments
                    .Where(a => a.AppointmentDate >= DateTime.Now)
                    .OrderBy(a => a.AppointmentDate)
                    .Take(10)
                    .ToList();
                dgRecentAppointments.ItemsSource = recentAppointments;

                System.Diagnostics.Debug.WriteLine($"Загружено записей: {appointments.Count}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки записей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadServices()
        {
            try
            {
                var services = Connection.entities.Services.ToList();
                dgServices.ItemsSource = services;
                System.Diagnostics.Debug.WriteLine($"Загружено услуг: {services.Count}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки услуг: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadPayments()
        {
            try
            {
                var payments = Connection.entities.Payments.ToList();
                dgPayments.ItemsSource = payments;
                System.Diagnostics.Debug.WriteLine($"Загружено платежей: {payments.Count}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки платежей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadStatistics()
        {
            try
            {
                // Простая статистика по услугам
                var serviceStats = Connection.entities.Services
                    .Select(s => new
                    {
                        Услуга = s.ServiceName,
                        Цена = s.Price,
                        Количество_назначений = s.Appointments.Count
                    })
                    .ToList();

                dgServiceStats.ItemsSource = serviceStats;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки статистики: {ex.Message}");
            }
        }

        private void UpdateStatsText()
        {
            try
            {
                int clientsCount = Connection.entities.Clients.Count();
                int animalsCount = Connection.entities.Animals.Count();
                int appointmentsCount = Connection.entities.Appointments.Count();
                int todayAppointments = Connection.entities.Appointments
                    .Count(a => a.AppointmentDate.Date == DateTime.Today);

                txtStats.Text = $"Клиентов: {clientsCount} | Животных: {animalsCount} | Записей: {appointmentsCount} | Сегодня: {todayAppointments}";

                // Обновляем счетчики на дашборде
                txtClientsCount.Text = clientsCount.ToString();
                txtAnimalsCount.Text = animalsCount.ToString();
                txtTotalAppointments.Text = appointmentsCount.ToString();
                txtTodayAppointments.Text = todayAppointments.ToString();
            }
            catch (Exception ex)
            {
                txtStats.Text = "Ошибка загрузки статистики";
            }
        }

        // Обработчики кнопок (упрощенные версии)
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
                LoadClients();
                UpdateStatsText();
                MessageBox.Show("Клиент успешно добавлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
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
                    LoadClients();
                    MessageBox.Show("Данные клиента обновлены!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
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
                var result = MessageBox.Show($"Удалить клиента {selectedClient.FirstName} {selectedClient.LastName}? Это действие нельзя отменить.",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        Connection.entities.Clients.Remove(selectedClient);
                        Connection.entities.SaveChanges();
                        LoadClients();
                        UpdateStatsText();
                        MessageBox.Show("Клиент успешно удален!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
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
                LoadAnimals();
                UpdateStatsText();
                MessageBox.Show("Животное успешно добавлено!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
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
                    LoadAnimals();
                    MessageBox.Show("Данные животного обновлены!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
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
                        LoadAnimals();
                        UpdateStatsText();
                        MessageBox.Show("Животное успешно удалено!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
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
                LoadAppointments();
                UpdateStatsText();
                MessageBox.Show("Запись успешно создана!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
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
                    LoadAppointments();
                    MessageBox.Show("Запись успешно обновлена!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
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
                        LoadAppointments();
                        UpdateStatsText();
                        MessageBox.Show("Запись успешно удалена!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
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
                        LoadAppointments();
                        UpdateStatsText();
                        MessageBox.Show("Запись успешно завершена!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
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
            try
            {
                // Обновляем контекст данных
                Connection.RefreshContext();

                // Перезагружаем все данные
                LoadAllData();

                // Обновляем интерфейс
                RefreshDataGrids();

                MessageBox.Show("Данные успешно обновлены!", "Обновление",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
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

        private void TxtClientSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Простой поиск клиентов
            var searchText = txtClientSearch.Text.ToLower();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                LoadClients();
            }
            else
            {
                var filteredClients = Connection.entities.Clients
                    .Where(c => c.FirstName.ToLower().Contains(searchText) ||
                               c.LastName.ToLower().Contains(searchText) ||
                               (c.Phone != null && c.Phone.Contains(searchText)) ||
                               (c.Email != null && c.Email.ToLower().Contains(searchText)))
                    .ToList();
                dgClients.ItemsSource = filteredClients;
            }
        }

        private void BtnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            txtClientSearch.Text = "";
            LoadClients();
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
