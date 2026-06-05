using System.Collections.Generic;

namespace FinalProject.Models
{
    public class ProductHomeViewModel
    {
        public List<Product> NewProducts { get; set; } = new List<Product>();
        public List<Product> AllProducts { get; set; } = new List<Product>();
    }
}
