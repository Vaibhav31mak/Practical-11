using Practical_11.Models;
using System;
using System.Collections.Generic;

namespace Practical_11.Repositories
{
    // Used Repository for data access to follow Repository pattern.
    public interface IUserRepository
    {
        List<User> GetAll();
        User GetById(Guid id);
        void Add(User user);
        void Update(User user);
        void Delete(Guid id);
    }
}