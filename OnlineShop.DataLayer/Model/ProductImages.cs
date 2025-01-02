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
    public class ProductImages
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string Id { get; set; }
        [ValidateNever]
        [ForeignKey("ProductVariantId")]
        public Product_Variant ProductVariant { get; set; }
        public string ProductVariantId { get; set; }
        public string ImageUrl { get; set; }
    }
}
