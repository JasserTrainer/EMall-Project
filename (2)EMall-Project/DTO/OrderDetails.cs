using _2_EMall_Project.Models;

namespace _2_EMall_Project.DTO
{
    public class OrderDetails
    {
        public User User { get; set; }
        public Cart Cart { get; set; }
        public Order Order { get; set; }
    }
}
