namespace OnlineShop.DataLayer.Enums;

public enum TransactionTypes
{
    /// <summary>
    /// واریز پول به حساب
    /// </summary>
    Deposit,
    /// <summary>
    /// برداشت پول از حساب
    /// </summary>
    Withdrawal,
    /// <summary>
    /// پرداخت به صورت مستقیم
    /// </summary>
    DirectPayment,
    /// <summary>
    /// استرداد یا بازگرداندن مبلغ پرداختی
    /// </summary>
    Refund
}