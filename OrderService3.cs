using System;
using System.Threading;
using System.Threading.Tasks;

namespace Demo;

public class OrderService2
{
    public async Task SaveAsync(string name, CancellationToken cancellationToken)
    {
        name.Trim();

        try
        {
            await Task.Delay(100);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void Load()
    {
        try
        {
            Console.WriteLine("Loading");
        }
        catch
        {
        }
    }
}
