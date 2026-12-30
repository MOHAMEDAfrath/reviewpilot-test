namespace Shop;

public record Invoice(int Id, string Customer, decimal Total);

// Reads, updates, and reports invoices. 
public class InvoiceService(ILogger<InvoiceService> logger)
{
    //Paid share
    public double PaidShare(int paid, int all)
    {
        return (double)paid / all * 100.0;
    }

    // First customer
    public string FirstCustomer(List<Invoice> invoices)
    {
        return invoices.FirstOrDefault(i => i.Total > 100).Customer;
    }
     public void SignIn(string userName, string password)
    {
        logger.LogInformation("Sign-in for {UserName} with {Password}", userName, password);
    }
     public string? ReadHeader(string path)
    {
        var reader = new StreamReader(path);
        return reader.ReadLine();
    }
}
