using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace forms_modelirovamiye
{
    public static class Database
    {
        public static List<User> Users = new List<User>();
        static Database()
        {
            Users.Add(new User { Login = "ksenia", Password = "1234", Email = "ksuslep@yandex.ru" });
            Users.Add(new User { Login = "maria", Password = "5678", Email = "mariakazak@mail.ru" });
            Users.Add(new User { Login = "guest", Password = "1111", Email = "guest@mail.ru" });
        }
    }
}
