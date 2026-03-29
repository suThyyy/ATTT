namespace WebApplication1.Services;

public class DataMaskingService
{
    public string MaskEmail(string email)
    {
        if (!email.Contains('@'))
            return "***@***";

        var parts = email.Split('@');
        var local = parts[0];
        var domain = parts[1];

        if (string.IsNullOrEmpty(local))
            return "***@" + domain;

        var maskedLocal = local[0] + "***";
        return maskedLocal + "@" + domain;
    }

    public string MaskPhone(string phone)
    {
        var digitsOnly = new string(phone.Where(c => char.IsDigit(c) || c == '+').ToArray());

        if (digitsOnly.Length < 4)
            return "****";

        string prefix = "";
        if (digitsOnly.StartsWith('+'))
        {
            prefix = "+";
            digitsOnly = digitsOnly.Substring(1);
        }

        var firstTwo = digitsOnly.Substring(0, Math.Min(2, digitsOnly.Length));
        var lastTwo = digitsOnly.Length >= 2 ? digitsOnly.Substring(digitsOnly.Length - 2) : "";

        return prefix + firstTwo + "****" + lastTwo;
    }

    public string MaskPassword(string password)
    {
        return "***";
    }
}