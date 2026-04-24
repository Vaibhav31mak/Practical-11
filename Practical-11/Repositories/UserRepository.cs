using Practical_11.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Practical_11.Repositories
{
    public class UserRepository : IUserRepository
    {
        private static readonly List<User> users = new List<User>();

        // Used lambda function for readability
        public List<User> GetAll() => users;

        public User GetById(Guid id)
        {
            return users.FirstOrDefault(u => u.Id == id);
        }

        public void Add(User user)
        {
            users.Add(user);
        }

        public void Update(User updatedUser)
        {
            var user = GetById(updatedUser.Id);
            if (user == null) return;
            user.Name = updatedUser.Name;
            user.DateOfBirth = updatedUser.DateOfBirth;
            user.Address = updatedUser.Address;
            user.Email = updatedUser.Email;
            user.PhoneNumber = updatedUser.PhoneNumber;
        }

        public void Delete(Guid id)
        {
            var user = GetById(id);
            if (user != null)
                users.Remove(user);
        }
    }
}