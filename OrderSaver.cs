public class OrderSaver
{
    public void Save(string path)
    {
        try
        {
            File.WriteAllText(path, "order");
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
}
