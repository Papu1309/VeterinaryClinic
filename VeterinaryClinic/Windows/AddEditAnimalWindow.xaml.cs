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
    /// Логика взаимодействия для AddEditAnimalWindow.xaml
    /// </summary>
    public partial class AddEditAnimalWindow : Window
    {
        public Animals CurrentAnimal { get; set; }
        public string WindowTitle { get; set; }
        private bool isEditMode = false;

        public AddEditAnimalWindow()
        {
            InitializeComponent();
            CurrentAnimal = new Animals();
            WindowTitle = "Добавление животного";
            LoadClients();
            DataContext = this;
        }

        public AddEditAnimalWindow(Animals animal) : this()
        {
            CurrentAnimal = animal;
            WindowTitle = "Редактирование животного";
            isEditMode = true;
            DataContext = this;
        }

        private void LoadClients()
        {
            var clients = Connection.entities.Clients.ToList()
                .Select(c => new {
                    c.ClientId,
                    FullName = $"{c.FirstName} {c.LastName}"
                }).ToList();
            cmbClients.ItemsSource = clients;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(CurrentAnimal.Name) || CurrentAnimal.ClientId == 0)
            {
                txtMessage.Text = "Заполните обязательные поля!";
                return;
            }

            try
            {
                if (!isEditMode)
                {
                    Connection.entities.Animals.Add(CurrentAnimal);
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
