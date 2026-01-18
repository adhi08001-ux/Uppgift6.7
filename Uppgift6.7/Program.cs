using System;

class Program
{
    static void Main()
    {
        Console.Write("Ange ett heltal: ");
        int i1 = int.Parse(Console.ReadLine());

        if (ÄrPrimtal(i1))
            Console.WriteLine($"{i1} är ett primtal.");
        else
            Console.WriteLine($"{i1} är inte ett primtal.");
    }

    static bool ÄrPrimtal(int i2)
    {
        if (i2 <= 1)
            return false;

        for (int i = 2; i < i2; i++)
        {
            if (i2 % i == 0)
                return false;
        }

        return true;
    }
}
