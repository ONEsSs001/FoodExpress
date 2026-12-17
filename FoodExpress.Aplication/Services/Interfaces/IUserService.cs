using FoodExpress.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Aplication.Services.Interfaces
{
    public interface IUserService
    {
        void Registration(User user);
        void LogIn(string email, string password);
        void UpdateUser(User user);
        User FindUserByEmail(string email);
    }
}
