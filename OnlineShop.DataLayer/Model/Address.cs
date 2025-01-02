using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using OnlineShop.DataLayer.Enums;

namespace OnlineShop.DataLayer.Model
{
    public class Address
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string Id { get; set; }
        [ValidateNever]
        [ForeignKey("UserId")]
        public IdentityUser User { get; set; }
        public string UserId { get; set; }
        [StringLength(100)]
        public string Country { get; set; }
        [StringLength(100)]
        public string City { get; set; }
        [StringLength(200)]
        public string Street { get; set; }
        [StringLength(20)]
        public string PostalCode { get; set; }
        public AddressStatus Status { get; set; }
    }
}
