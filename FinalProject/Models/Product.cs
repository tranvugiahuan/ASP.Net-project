using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema; // Thêm dòng này nếu cần dùng annotation

namespace FinalProject.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
        public ICollection<OrderProduct>? OrderProducts { get; set; }
        public double? Price { get; set; }
        public String? ImageUrl { get; set; }


        public DateTime CreatedDate { get; set; } = DateTime.Now;


        public DateTime CreatedAt { get; set; }
    }
}