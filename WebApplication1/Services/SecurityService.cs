namespace WebApplication1.Services;

public class SecurityService
{
    public int SimpleHash(string data)
    {
        int result = 0;
        foreach (char c in data)
        {
            result = (result * 31 + (int)c) % 256;
        }
        return result;
    }

    public byte[] Encrypt(string data, int key)
    {
        byte[] encrypted = new byte[data.Length];
        for (int i = 0; i < data.Length; i++)
        {
            encrypted[i] = (byte)((int)data[i] ^ key);
        }
        return encrypted;
    }

    public string Decrypt(byte[] encryptedData, int key)
    {
        char[] decrypted = new char[encryptedData.Length];
        for (int i = 0; i < encryptedData.Length; i++)
        {
            decrypted[i] = (char)(encryptedData[i] ^ key);
        }
        return new string(decrypted);
    }
}