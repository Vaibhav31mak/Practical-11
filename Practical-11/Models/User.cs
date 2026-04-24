using System;

namespace Practical_11.Models
{
    public class User
    {
        // Added Guid for global Uniqueness
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }
}