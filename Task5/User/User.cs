namespace Task5.User;
using Task5.Email;
using Task5.Password;

public class User
{
    public string Name { get; set; } = "";
    public string Age { get; set; } = "";
    public Password Password { get; set; }
    public Email Email { get; set; }

    public void Print()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Age: {Age}");
        Console.WriteLine($"Password: {Password.CurrentPassword}");
        Console.WriteLine($"Email: {Email.CurrentEmail}");
    }
}