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
    public class Cart_items
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string Id { get; set; }
        [ValidateNever]
        [ForeignKey("CartId")]
        public Carts Carts { get; set; }
        public string CartId { get; set; }
        [ValidateNever]
        [ForeignKey("VariantId")]
        public Product_Variant ProductVariant { get; set; }
        public string VariantId { get; set; }
        public int Quantity { get; set; }

    }
}
