using System;

namespace Shop;

public class ReceiptService
{
    public void Send(string orderId)
    {
        try
        {
            Print(orderId);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw ex;
        }
    }

    public void Archive()
    {
        try
        {
            Print("all");
        }
        catch (Exception)
        {
        }
    }

    private void Print(string orderId) { }
}
