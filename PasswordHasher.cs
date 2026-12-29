using System;
using System.Security.Cryptography;
using System.Text;

public class PasswordHasher
{
    public byte[] Hash(string password)
    {
        return MD5.HashData(Encoding.UTF8.GetBytes(password));
    }

    public void Save(Action save)
    {
        try
        {
            save();
        }
        catch (Exception)
        {
        }
    }
}
