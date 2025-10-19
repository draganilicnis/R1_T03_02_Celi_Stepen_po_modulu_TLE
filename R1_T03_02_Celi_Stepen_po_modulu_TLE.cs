// https://www.petlja.org/sr-Latn-RS/biblioteka/r/Zbirka3/stepen_po_modulu

using System;

class R1_T03_02_Celi_Stepen_po_modulu_TLE
{
    static void Main()                                  // Spor> O(N)
    {
        uint a = uint.Parse(Console.ReadLine());        // a = 2
        uint n = uint.Parse(Console.ReadLine());        // n = 10
        uint m = uint.Parse(Console.ReadLine());        // m - po modulu m

        a = a % m;

        uint p = 1;
        //for (uint i = 0; i < n; i++)                    // Sporo> O(N)
        //    p = (uint)(((ulong)p * (ulong)a) % m);

        while (n > 0)
        {
            if (n % 2 == 0)                             // n = 10, 5,  2, 1
            {                                           // a =  4, 4, 16, 256 
                a = (uint)(((ulong)a * (ulong)a) % m);  // Ako je N paran broj tada se vrednost a kvadrira, a 
                n = n / 2;      // n = n >> 1;          // N se se deli sa 2
            }
            else
            {                                           // p =  1, 4, 4, 1024
                p = (uint)(((ulong)p * (ulong)a) % m);  // Ako je N neparan broj tada se vrednost p mnozi sa a, a
                n--;                                    // N se smanjuje za 1
            }
        }
        Console.WriteLine(p);
    }
}
