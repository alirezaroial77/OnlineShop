namespace OnlineShop.Utility.Price;

public static class PriceCalculator
{
    //Formula:Amount*Percent/100+Amount
    public static double GetTotalPrice(double Price, double Percent, double Sum = 100)
    {
        double Amount = Price * Percent / Sum + Price;

        return Amount;
    }

}