using Task1.CoolArray;

int[] notCoolArr = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

var coolArr = new CoolArray(notCoolArr);
coolArr.Show();

int num = 5;

int greaterElements = coolArr.Greater(num);
Console.WriteLine($"Elements greater than {num}: {greaterElements}");
int lesserElements = coolArr.Less(num);
Console.WriteLine($"Elements less than {num}: {lesserElements}");