using OnlineShop.Business.Dtos.Transaction;
using OnlineShop.Business.Services.WalletService;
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

    /// <summary>
    /// ساخت تراکنش واریز به کیف پول
    /// </summary>
    public Transactions Deposit(UserWallet wallet, double Amount)
    {
        Transactions transaction = new Transactions()
        {
            UserId = wallet.UserId,
            UserWalletId = wallet.Id,
            Amount = Amount,
            CreateDate = DateTime.Now,
            UpdateDate = DateTime.Now,
            Types = TransactionTypes.Deposit,
            PaymentMethods = PaymentMethods.Wallet,
            Status = TransactionStatus.Ok
        };
        return transaction;
    }
    /// <summary>
    /// ساخت تراکنش برداشت از کیف پول
    /// </summary>
    public Transactions Withdrawal(UserWallet wallet, double Amount)
    {
        WalletBusiness walletBusiness = new WalletBusiness();
        Transactions transaction = new Transactions()
        {
            UserId = wallet.UserId,
            UserWalletId = wallet.Id,
            Amount = Amount,
            CreateDate = DateTime.Now,
            UpdateDate = DateTime.Now,
            Types = TransactionTypes.Withdrawal,
            PaymentMethods = PaymentMethods.Wallet,
        };

        if (walletBusiness.IsValid(wallet, Amount))
        {
            transaction.Status = TransactionStatus.Ok;
        }

        return transaction;
    }

}