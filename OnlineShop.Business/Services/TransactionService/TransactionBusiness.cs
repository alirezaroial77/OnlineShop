using OnlineShop.Business.Dtos.Transaction;
using OnlineShop.DataLayer.Enums;
using OnlineShop.DataLayer.Model;

namespace OnlineShop.Business.Services.TransactionService;

public class TransactionBusiness
//TODO:CreateDirectTransaction,CreateWalletTransaction,CreateWalletRechargeTransaction,ChangeStatusTransaction
{
    /// <summary>
    /// ساخت تراکنش خرید مستقیم
    /// </summary>
    public Transactions CreateTransaction(TransactionRequest request)
    {
        return new Transactions()
        {
            Id =Guid.NewGuid().ToString(),
            UserId = request.UserId,
            Authority = request.Authority,
            RefId = request.RefId,
            Amount = request.Amount,
            CreateDate = DateTime.Now,
            Types = TransactionTypes.DirectPayment,
            PaymentMethods = PaymentMethods.Direct
        };
    }

    /// <summary>
    ///تغییر وضعیت تراکنش 
    /// </summary>
    public Transactions ChangeStatus(Transactions transaction, TransactionStatus status)
    {
        transaction.Status = status;

        return transaction;
    }


}