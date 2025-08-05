using System;
using System.Collections.Generic;

namespace _2_EMall_Project.Models
{
    public partial class User
    {
        public User()
        {
            Carts = new HashSet<Cart>();
        }

        public int UserId { get; set; }
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public bool IsLoggedIn { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Name { get; set; }
        public string? VisaNumber { get; set; }
        public double? Balance { get; set; }
        public string? Cvv2 { get; set; }
        public DateTime? Date { get; set; }
        public bool? IsAdmin { get; set; }

        public virtual ICollection<Cart> Carts { get; set; }
    }
}
