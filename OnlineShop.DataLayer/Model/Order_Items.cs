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
    public class Order_Items
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string Id { get; set; }
        public double UnitPrice { get; set; }
        [ValidateNever]
        [ForeignKey("OrderId")]
        public Order Order { get; set; }
        public string OrderId { get; set; }
        [ValidateNever]
        [ForeignKey("VariantId")]
        public Product_Variant ProductVariant { get; set; }
        public string VarientId { get; set; } 
        public OrderItemStatus Status { get; set; }
        public int Quantity { get; set; }

    }
}
