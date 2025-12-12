using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public double Rating { get; set; }
        public int Category { get; set; }

        [ForeignKey("Category")]
        public Categories Categories { get; set; }
        public string Image { get; set; }
    }

}
