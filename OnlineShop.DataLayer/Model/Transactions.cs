using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using OnlineShop.DataLayer.Enums;

namespace OnlineShop.DataLayer.Model
{
    public class Transactions
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string Id { get; set; }
        public string? Authority { get; set; }
        public string? RefId { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public double Amount { get; set; }
        public PaymentMethods PaymentMethods { get; set; }
        public TransactionTypes Types { get; set; }
        public TransactionStatus Status { get; set; }
        public string? UserWalletId { get; set; }
        [ValidateNever]
        [ForeignKey("UserWalletId")]
        public UserWallet? UserWallet { get; set; }
        public string UserId { get; set; }
        [ValidateNever]
        [ForeignKey("UserId")]
        public IdentityUser user { get; set; }

    }
}
