using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using VeterinaryClinic.Windows;

namespace VeterinaryClinic
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Обработка необработанных исключений
            this.DispatcherUnhandledException += (s, ex) =>
            {
                MessageBox.Show($"Произошла непредвиденная ошибка:\n{ex.Exception.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                ex.Handled = true;
            };
        }
    }
}

