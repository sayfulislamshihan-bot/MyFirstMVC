using System.ComponentModel.DataAnnotations;

namespace MyMVC.Models
{
    public class Products
    {
        [Key]
        public int Id { get; set; }
        public string ProductName { get; set; } = null!;
        public string ProductDescription { get; set; } = null!;
        public decimal ProductPrice { get; set; } = 0.00m;
    }
}
