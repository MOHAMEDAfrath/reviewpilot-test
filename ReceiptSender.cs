using System.Data.Common;
using System.Threading.Tasks;

public class ReceiptSender
{
    public async void Send(string email)
    {
        await Task.Delay(100);
    }

    public void Find(DbCommand command, string name)
    {
        command.CommandText = "SELECT * FROM Receipts WHERE Name = '" + name + "'";
    }
}using System.Data.Common;
using System.Threading.Tasks;

public class ReceiptSender
{
    public async void Send(string email)
    {
        await Task.Delay(100);
    }

    public void Find(DbCommand command, string name)
    {
        command.CommandText = "SELECT * FROM Receipts WHERE Name = '" + name + "'";
    }
}
