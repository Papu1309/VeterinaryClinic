using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using System.Runtime.Remoting.Contexts;
using VeterinaryClinic.Connect;

namespace VeterinaryClinic.Connect
{
    

    public class Connection
    {
        public static VeterinaryClinicEntities2 entities = new VeterinaryClinicEntities2();
    }

    //public partial class VeterinaryClinicEntities : DbContext
    //{
    //    public VeterinaryClinicEntities()
    //        : base("name=VeterinaryClinicEntities")
    //    {
    //    }

    //    protected override void OnModelCreating(DbModelBuilder modelBuilder)
    //    {
    //        // Отключаем каскадное удаление для всех отношений
    //        modelBuilder.Conventions.Remove<System.Data.Entity.ModelConfiguration.Conventions.OneToManyCascadeDeleteConvention>();
    //    }

    //    public virtual DbSet<User> Users { get; set; }
    //    public virtual DbSet<Client> Clients { get; set; }
    //    public virtual DbSet<Animal> Animals { get; set; }
    //    public virtual DbSet<Service> Services { get; set; }
    //    public virtual DbSet<Appointment> Appointments { get; set; }
    //    public virtual DbSet<Payment> Payments { get; set; }
    //}
}
