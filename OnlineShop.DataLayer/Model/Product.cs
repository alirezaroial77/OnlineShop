using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using OnlineShop.DataLayer.Enums;

namespace OnlineShop.DataLayer.Model
{
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string Id { get; set; }
        [ValidateNever]
        [ForeignKey("CategoryId")]
        public Category category { get; set; }
        public string CategoryId { get; set; }
        [MaxLength(100)]
        public string Name { get; set; }
        [MaxLength(150)]
        public string Title { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
        public ProductStatus Status { get; set; }
        [ValidateNever]
        public List<Product_Variant> ProductVariantList { get; set; }

    }
}
