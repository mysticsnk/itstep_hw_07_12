using System.Text.RegularExpressions;

namespace Task5.Email;
using Task5.IValidate;

public class Email : IValidate
{
    public string CurrentEmail { get; set; }

    public void Validate(string email)
    {
        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            throw new FormatException("Invalid email format");
        }
    }
}