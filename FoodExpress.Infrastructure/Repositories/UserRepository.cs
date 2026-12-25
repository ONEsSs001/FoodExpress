using FoodExpress.Core.Interfaces;
using FoodExpress.Core.Models;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using static FoodExpress.Core.Models.Enum.Enums;

namespace FoodExpress.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _path = @"C:\Users\Home\source\repos\FoodExpress.UI\FoodExpress.Infrastructure\Data\User.txt";


        public List<User> GetAll()
        {
            List<User> users = [];

            foreach (var line in File.ReadAllLines(_path))
            {
                var p = line.Split('|');
                var role = Enum.Parse<UserRole>(p[7]);

                User newUser = role switch
                {
                    UserRole.Admin => new Admin(),
                    UserRole.Customer => new Customer(),
                  
                };

                newUser.Id = int.Parse(p[0]);
                newUser.Username = p[1];
                newUser.Email = p[2];
                newUser.Password = p[3];
                newUser.IsActive = bool.Parse(p[4]);
                newUser.VerificationCode = p[5];
                newUser.IsVerified = bool.Parse(p[6]);
                newUser.Role = role;
                if (newUser is Customer customer && p.Length >= 10)
                {
                    customer.Gender = Enum.Parse<Gender>(p[8]);
                    customer.ProfilePicture = Enum.Parse<AvatarType>(p[9]);
                }
                users.Add(newUser);
            }

            return users;
        }

        public User FindUserByEmail(string email)
        {
            var user = GetAll().FirstOrDefault(item => item.Email == email);
            return user;
        }
         public User FindUserById(int id)
        {
            var user = GetAll().FirstOrDefault(item => item.Id == id);
            return user;
        }
        public void Register(User user)

        {
            var users = GetAll();
            

           

            if (users.Any())
                user.Id = users.Max(item => item.Id) + 1;
            else
                user.Id = 1;
           

            File.AppendAllLines(_path, [user.ToString()]);
        }

        public void UpdateUser(User user)
        {
            var users = GetAll();                                
            var userToUpdate = users.FirstOrDefault(item => item.Id == user.Id);

            userToUpdate.Username = user.Username;
            userToUpdate.Email = user.Email;
            userToUpdate.Password = user.Password;
            userToUpdate.IsActive = user.IsActive;
            userToUpdate.VerificationCode = user.VerificationCode;
            userToUpdate.IsVerified = user.IsVerified;
            userToUpdate.Role = user.Role;
            if (userToUpdate is Customer customer)
            {
               
               
            }
            File.WriteAllLines(_path, users.Select(item => item.ToString()));   
        }
        public void DeleteUser(int id)
        {
            var users = GetAll();
            var userToDelete =FindUserById(id);
            users.Remove(userToDelete);
            File.WriteAllLines(_path, users.Select(u => u.ToString()));
        }
    }
}
