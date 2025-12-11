using Task5.Email;
using Task5.Password;
using Task5.User;

try
{
    Console.WriteLine("Testing valid user...");
    var user1 = new User
    {
        Name = "Alice",
        Age = "19",
        Email = new Email { CurrentEmail = "alice123@gmail.com" },
        Password = new Password("Pa555word!")
    };
    Console.WriteLine("User1 created successfully:");
    user1.Print();
}
catch (Exception ex)
{
    Console.WriteLine("User1 failed: " + ex.Message);
}

Console.WriteLine();
try
{
    Console.WriteLine("Testing invalid email...");
    var email = new Email();
    email.Validate("wrong-email@@gmail..com");
}
catch (Exception ex)
{
    Console.WriteLine("Invalid email test passed: " + ex.Message);
}

Console.WriteLine();
try
{
    Console.WriteLine("Testing invalid password...");
    var password = new Password("abc1234");
}
catch (Exception ex)
{
    Console.WriteLine("Invalid password test passed: " + ex.Message);
}

Console.WriteLine();
try
{
    Console.WriteLine("Testing password missing special symbols...");
    var password2 = new Password("abc123456");
}
catch (Exception ex)
{
    Console.WriteLine("Special-symbol test passed: " + ex.Message);
}

Console.WriteLine();
try
{
    Console.WriteLine("Testing password missing digits...");
    var password3 = new Password("!!!!!!!!!");
}
catch (Exception ex)
{
    Console.WriteLine("Digit test passed: " + ex.Message);
}