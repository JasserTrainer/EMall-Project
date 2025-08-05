using _2_EMall_Project.Models;

namespace _2_EMall_Project.DTO
{
    public class CartItems
    {
        public User users { get; set; }
        public Cart cart { get; set; }
        public CartItem items { get; set; }
        public Product Products { get; set; }
        public Store Store { get; set; }
    }
}
