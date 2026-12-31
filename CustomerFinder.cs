public class CustomerFinder
{
    public string FirstCustomer(List<Invoice> invoices)
    {
        return invoices.FirstOrDefault(i => i.Total > 100).Customer;
    }

    public void Connect(string password)
    {
        try
        {
            Console.WriteLine("Connecting");
        }
        catch (Exception)
        {
        }
    }
}
