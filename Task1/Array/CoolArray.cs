namespace Task1.CoolArray;
using Task1.ICalc;

public interface IOutput
{
    void Show();
    void Show(string info);

}

public class CoolArray : IOutput, ICalc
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
    
    public int Less(int valueToCompare)
    {
        int counter = 0;
        foreach (int num in arr)
            if (num < valueToCompare)
                counter++;
        
        return counter;
    }
    
    public int Greater(int valueToCompare)
    {
        int counter = 0;
        foreach (int num in arr)
            if (num > valueToCompare)
                counter++;
        
        return counter;
    }
}
