namespace Task1.CoolArray;

    public interface IOutput
    {
        void Show();
        void Show(string info);

    }

    public class CoolArray : IOutput
    {
        public int[] arr;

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
        }

        public void Show(string info)
        {
            Console.WriteLine(info);
            foreach (int i in arr)
                Console.Write($"{i} ");
        }
    }
}
