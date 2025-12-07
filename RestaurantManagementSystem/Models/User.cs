using System;

namespace RestaurantManagementSystem.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }   // will map to Users.Username
        public string PasswordHash { get; set; }  // we will store plain text for now
        public string FullName { get; set; }
        public string Role { get; set; }
    }
}
