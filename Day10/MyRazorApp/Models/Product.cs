using System.ComponentModel.DataAnnotations.Schema;

namespace MyRazorApp.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        
        public int Price { get; set; }
        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        
        public Category? Category { get; set; }
    }
}
