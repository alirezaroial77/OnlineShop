using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Newtonsoft.Json;
using OnlineShop.DataLayer.Enums;

namespace OnlineShop.DataLayer.Model
{
    public class Order
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString();
        [ValidateNever]
        [ForeignKey("UserId")]
        public IdentityUser User { get; set; }
        public string UserId { get; set; }
        [ValidateNever]
        [ForeignKey("TransactionId")]
        public Transactions Transaction { get; set; }
        public string TransactionId { get; set; }
        [ValidateNever]
        [ForeignKey("AddressId")]
        public Address Address { get; set; }
        public string AddressId { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime LastUpdate { get; set; }
        public double TotalPrice { get; set; }

        public List<Order_Items> OrderItems { get; set; }
    }
}
