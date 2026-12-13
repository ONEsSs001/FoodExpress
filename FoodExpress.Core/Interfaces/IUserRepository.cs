using FoodExpress.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Core.Interfaces
{
    public interface IUserRepository
    {
        List<User> GetAll();

        User FindUserByEmail(string email);

        User FindUserById(int id);

        void Register(User user);

        void UpdateUser(User user);

        void DeleteUser(int id);

    }
}
