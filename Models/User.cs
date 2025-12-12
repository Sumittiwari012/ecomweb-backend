namespace WebApplication1.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }

        public List<Order> Orders { get; set; }
        public List<WishlistItem> Wishlist { get; set; }
    }

}
