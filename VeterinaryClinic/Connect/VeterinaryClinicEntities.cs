using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VeterinaryClinic.Connect;
using VeterinaryClinic.Windows;
using VeterinaryClinic.Properties;

namespace VeterinaryClinic.Connect
{
    public partial class VeterinaryClinicEntities : DbContext
    {

        public VeterinaryClinicEntities()
            : base("name=VeterinaryClinicEntities")
        {
            // Отключаем ленивую загрузку
            this.Configuration.LazyLoadingEnabled = false;
            // Включаем отслеживание изменений
            this.Configuration.ProxyCreationEnabled = false;
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Базовая конфигурация
        }

        public virtual DbSet<Users> Users { get; set; }
        public virtual DbSet<Clients> Clients { get; set; }
        public virtual DbSet<Animals> Animals { get; set; }
        public virtual DbSet<Services> Services { get; set; }
        public virtual DbSet<Appointments> Appointments { get; set; }
        public virtual DbSet<Payments> Payments { get; set; }
    }

}

