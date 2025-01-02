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
    public class Category
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string Id { get; set; }
        [StringLength(150)]
        public string CategoryName { get; set; }
        [ValidateNever]
        [ForeignKey("Parent_Id")]
        public Category Parent { get; set; }
        public string? Parent_Id { get; set; }
    }
}
