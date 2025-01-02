using Microsoft.AspNetCore.Identity;
using OnlineShop.DataLayer.Enums;
using OnlineShop.DataLayer.Model;

namespace OnlineShop.Business.Dtos.Transaction;

public class TransactionRequest
{
    public double Amount { get; set; }
    public string? Authority { get; set; }
    public string? RefId { get; set; }
    public string UserId { get; set; }
    public DateTime TransactionDate { get; set; }
}