public class OrderService
{
    public decimal AveragePrice(List<decimal> prices)
    {
        return prices.Sum() / prices.Count;
    }
}
