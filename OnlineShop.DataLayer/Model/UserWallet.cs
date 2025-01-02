using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace OnlineShop.DataLayer.Model
{
    public class UserWallet
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string Id { get; set; }
        [ValidateNever]
        [ForeignKey("UserId")]
        public IdentityUser User { get; set; }
        public string UserId { get; set; }
        public double UserCredit { get; set; }
        public int TransactionsCount { get; set; }
    }
}
