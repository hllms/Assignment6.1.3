namespace Assignment6._1._3
{
    internal class Program
    {
        static void OrderChangeArray(int[] arr)
        {
            int count = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] != 0)
                    arr[count++] = arr[i];
            }

            while (count < arr.Length)
                arr[count++] = 0;

            string output = string.Join(",", arr);
            Console.WriteLine(output);
        }
        static void Main(string[] args)
        {
            OrderChangeArray(new int[] { 0, 0, 3, 0, 5, 6, 7 });
        }
    }
}
