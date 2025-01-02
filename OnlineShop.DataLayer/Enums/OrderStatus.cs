namespace OnlineShop.DataLayer.Enums;

public enum OrderStatus
{
    /// <summary>
    /// سفارش جدید و در انتظار پردازش
    /// </summary>
    Pending,
    /// <summary>
    /// سفارش در حال پردازش
    /// </summary>
    Processing
    ,
    /// <summary>
    /// سفارش تایید شده و آماده برای ارسال
    /// </summary>
    Confirmed,

    /// <summary>
    /// سفارش در حال ارسال به مقصد
    /// </summary>
    Shipped,

    /// <summary>
    /// سفارش به مقصد رسیده و تحویل داده شده
    /// </summary>
    Delivered,

    /// <summary>
    /// سفارش لغو شده
    /// </summary>
    Cancelled,
    /// <summary>
    /// خطای مغایرت محصول
    /// </summary>
    Conflict,
    /// <summary>
    /// سفارش بازگشت داده شده
    /// </summary>
    Returned
}

