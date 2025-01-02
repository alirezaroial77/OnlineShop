using Microsoft.AspNetCore.Identity;
using OnlineShop.DataLayer.Enums;
using OnlineShop.DataLayer.Model;

namespace OnlineShop.Business.Services.WalletService
{
    public class WalletBusiness
    {
        //TODO:SyncCredit,IsValid
        public UserWallet SyncUserWallet(IdentityUser user,List<Transactions> Listtransaction)
        {
            var transactions = Listtransaction
                .Where(c => c.UserId == user.Id)
                .Where(c=>c.UserWalletId!=null)
                .Where(c=>c.Status==TransactionStatus.Ok)
                .ToList();

            double UserCredit = transactions.Sum(c=>c.Amount);
            int TransactionCount = transactions.Count;

            UserWallet wallet = new UserWallet()
            {
                UserId = user.Id,
                User = user,
                UserCredit = UserCredit,
                TransactionsCount = TransactionCount
            };

            return wallet;
        }

        internal bool IsValid(UserWallet wallet,double Amount)
        {
            if (wallet.UserCredit - Amount < 0)
            {
                return false;
            }

            return true;
        } 
    }
}
