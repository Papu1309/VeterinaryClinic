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
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Отключаем каскадное удаление для всех отношений
            modelBuilder.Conventions.Remove<System.Data.Entity.ModelConfiguration.Conventions.OneToManyCascadeDeleteConvention>();
        }

        public virtual DbSet<Users> Users { get; set; }
        public virtual DbSet<Clients> Clients { get; set; }
        public virtual DbSet<Animals> Animals { get; set; }
        public virtual DbSet<Services> Services { get; set; }
        public virtual DbSet<Appointments> Appointments { get; set; }
        public virtual DbSet<Payments> Payments { get; set; }
    
    }
}
