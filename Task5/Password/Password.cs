namespace Task5.Password;
using Task5.IValidate;

public class Password : IValidate
{
    
    private string _currentPassword;
    public string CurrentPassword
    {
        get  => _currentPassword;
        set
        {
            Validate(value);
            _currentPassword = value;
        }
    }

    public Password(string password)
    {
        CurrentPassword = password;
    }
    
    public void Validate(string password)
    {
        if (password.Length < 8)
            throw new FormatException("Password length must be bigger or equal 8");
        

        int digitCount = 0;
        int specialCount = 0;
        foreach (char c in password)
        {
            if (char.IsDigit(c))
                digitCount++;
            else if (!char.IsLetterOrDigit(c))
                specialCount++;
        }

        if (digitCount < 3)
            throw new FormatException("Password must include at least 3 digits");
        
        if (specialCount == 0)
            throw new FormatException("Password must include at least 1 special symbol");
    }
}