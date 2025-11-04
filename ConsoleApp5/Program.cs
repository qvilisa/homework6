namespace Program
{
    public class Program
    {
        public static void Main(string[] args)
        {
            int[] m = { 10, 20, 30, 40, 50 };
            int n = m.Length;

            Console.Write("Исходный массив: ");
            for (int i = 0; i < n; i++)
            {
                Console.Write(m[i] + " ");
            }

            Console.WriteLine();

            int[] m2 = new int[n];

            for (int i = 0; i < n; i++)
            {
                m2[i] = m[n - 1 - i];
            }

            Console.Write("Перевернутый массив: ");
            for (int i = 0; i < n; i++)
            {
                Console.Write(m2[i] + " ");
            }

            Console.WriteLine();
            Console.ReadLine();
        }
    }
}