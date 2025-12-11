using Task3.CoolArray;

var coolArr = new CoolArray([1, 1, 2, 2, 3, 3, 4, 4, 5, 5]);
coolArr.Show();

int value = 5;
Console.WriteLine($"There are {coolArr.CountUnique()} unique elements");
Console.WriteLine($"There are {coolArr.EqualToValue(value)} elements which = {value}");