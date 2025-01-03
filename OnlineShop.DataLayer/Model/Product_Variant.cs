using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace OnlineShop.DataLayer.Model
{
    public class Product_Variant
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string Id { get; set; }
        [ValidateNever]
        [ForeignKey("ProductId")]
        public Product Product { get; set; }
        public string ProductId { get; set; }
        [StringLength(150)]
        public string SKU { get; set; }
        public double ProductPercent { get; set; }
        [ValidateNever]
        [ForeignKey("StockId")]
        public Stock? Stock { get; set; }
        public string? StockId { get; set; }
        public List<ProductImages> ListImages { get; set; }
    }
}
