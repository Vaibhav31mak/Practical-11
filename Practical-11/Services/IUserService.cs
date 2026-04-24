using Practical_11.Models;
using System;
using System.Collections.Generic;

namespace Practical_11.Services
{
    // Used Service for Business Logic.
    public interface IUserService
    {
        List<User> GetAll();
        User Get(Guid id);
        void Create(User user);
        void Update(User user);
        void Delete(Guid id);
    }
}