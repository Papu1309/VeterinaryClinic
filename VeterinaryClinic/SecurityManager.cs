using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VeterinaryClinic.Connect;

namespace VeterinaryClinic
{
    public static class SecurityManager
    {
        public static Users CurrentUser { get; set; }

        public static bool CanViewClients()
        {
            return CurrentUser != null;
        }

        public static bool CanManageClients()
        {
            return CurrentUser != null && (CurrentUser.Role == "Admin" || CurrentUser.Role == "Veterinarian");
        }

        public static bool CanManageAnimals()
        {
            return CurrentUser != null && (CurrentUser.Role == "Admin" || CurrentUser.Role == "Veterinarian");
        }

        public static bool CanManageAppointments()
        {
            return CurrentUser != null && (CurrentUser.Role == "Admin" || CurrentUser.Role == "Veterinarian");
        }

        public static bool CanManageServices()
        {
            return CurrentUser != null && CurrentUser.Role == "Admin";
        }

        public static bool CanManagePayments()
        {
            return CurrentUser != null && (CurrentUser.Role == "Admin" || CurrentUser.Role == "Veterinarian");
        }

        public static bool CanViewReports()
        {
            return CurrentUser != null;
        }

        public static string GetUserRoleDisplayName(string role)
        {
            switch (role)
            {
                case "Admin": return "Администратор";
                case "Veterinarian": return "Ветеринар";
                case "User": return "Пользователь";
                default: return role;
            }
        }
    }
}
