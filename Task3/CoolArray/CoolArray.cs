namespace Task3.CoolArray;
using Task3.ICalc2;

public class CoolArray : ICalc2
{
    private int[] arr;

    public CoolArray(int[] arr)
    {
        this.arr = arr;
    }

    public int this[int i]
    {
        get
        {
            if (i > arr.Length) throw new IndexOutOfRangeException();
            return arr[i];
        }

        set
        {
            if (i > arr.Length) throw new IndexOutOfRangeException();
            arr[i] = value;
        }
    }

    public void Show()
    {
        foreach (int i in arr)
            Console.Write($"{i} ");
        
        Console.WriteLine();
    }

    public void Show(string info)
    {
        Console.WriteLine(info);
        foreach (int i in arr)
            Console.Write($"{i} ");
        
        Console.WriteLine();
    }

    public int CountUnique()
    {
        var uniqueElements = new List<int>();
        
        foreach (int num in arr)
            if (!uniqueElements.Contains(num))
                uniqueElements.Add(num);
        
        return uniqueElements.Count;
    }

    public int EqualToValue(int value)
    {
        int counter = 0;
        
        foreach (int num in arr)
            if (num == value)
                counter++;
        
        return counter;
    }
}