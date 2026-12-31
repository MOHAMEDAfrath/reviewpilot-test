public class PriceReader
{
    public decimal Read(string text)
    {
        try
        {
            return decimal.Parse(text);
        }
        catch (FormatException ex)
        {
            Console.WriteLine("Invalid price");
            throw ex;
        }
    }
}
