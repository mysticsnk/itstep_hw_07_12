namespace Task2.CoolArray;
using Task2.IOutput2;

public interface IOutput
{
    void Show();
    void Show(string info);

}

public class CoolArray : IOutput, IOutput2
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

    public void ShowEven()
    {
        var evenArr = new CoolArray(arr.Where(x => x % 2 == 0).ToArray());
        evenArr.Show("Even numbers: ");
    }
    
    public void ShowOdd()
    {
        var oddArr = new CoolArray(arr.Where(x => x % 2 == 1).ToArray());
        oddArr.Show("Odd numbers: ");
    }
}