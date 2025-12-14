using QLySV.BackEnd.URepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLySV.BackEnd.Data
{
    internal class AuthService
    {
        public string Login(string username, string password)
        {
            UserRepo u = new UserRepo();
            return u.validateLogin(username, password);
        }
    }
}
