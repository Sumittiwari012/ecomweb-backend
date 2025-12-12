using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } 
        public int UserId { get; set; }

        

        public string Address { get; set; }

        

        [ForeignKey("UserId")]
        public User User { get; set; }

        public List<OrderItem> Items { get; set; }
    }

}
