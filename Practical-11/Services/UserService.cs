using Practical_11.Repositories;
using Practical_11.Models;
using System;
using System.Collections.Generic;

namespace Practical_11.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService()
        {
            _repo = new UserRepository(); 
        }

        public List<User> GetAll()
        {
            return _repo.GetAll();
        }
        public User Get(Guid id)
        {
            return _repo.GetById(id);
        }

        public void Create(User user)
        {
            _repo.Add(user);
        }

        public void Update(User user)
        {
            _repo.Update(user);
        }

        public void Delete(Guid id)
        {
            _repo.Delete(id);
        }
    }
}