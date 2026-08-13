using System;
class Program
{
    static void Main()
    {
        int a = 2;
        int[] v = new int[6];

        while (a < 6)
        {
            v[a] = 10 * a;
            Console.WriteLine(v[a]); // imprime a cada iteração: 20, 30, 40, 50
            a = a + 1;
        }
    }
}