
public class NullTest{
 public string FirstCustomer(List<Invoice> invoices)
    {
        return invoices.FirstOrDefault(i => i.Total > 100).Customer;
        }
}
