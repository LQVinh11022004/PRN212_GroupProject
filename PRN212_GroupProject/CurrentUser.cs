using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository.Entities;

namespace PRN212_GroupProject
{
    public class CurrentUser
    {
        private static User _instance;

        public static User Instance
        {
            get => _instance;
            set => _instance = value;
        }

        public static bool IsLoggedIn => _instance != null;

        public static bool IsAdmin => _instance != null && _instance.Role == "Admin";

        public static bool IsMember => _instance != null && _instance.Role == "Member";
    }
}
