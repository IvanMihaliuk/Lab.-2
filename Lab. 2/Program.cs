using System;

class Program
{
    static void Main()
    {
        //Pare();
        //Semne();
        //SumaProdus();
        //Pozitie();
        //EgalePoz();
        //Crescatoare();
        //MinMax();
        //Fib();
        //Monotona();
        //MaxEgale();
        //SumaInv();
        //Grupuri();
        //CrescRot();
        //MonoRot();
        //Bitonica();
        Paranteze();
    }

    static void Pare()
    {
        int n = int.Parse(Console.ReadLine()), c = 0;
        for (int i = 0; i < n; i++) if (int.Parse(Console.ReadLine()) % 2 == 0) c++;
        Console.WriteLine(c);
    }

    static void Semne()
    {
        int n = int.Parse(Console.ReadLine()), neg = 0, zero = 0, poz = 0, x;
        for (int i = 0; i < n; i++)
        {
            x = int.Parse(Console.ReadLine());
            if (x < 0) neg++; else if (x == 0) zero++; else poz++;
        }
        Console.WriteLine($"{neg} {zero} {poz}");
    }

    static void SumaProdus()
    {
        int n = int.Parse(Console.ReadLine());
        long s = 0, p = 1;
        for (int i = 1; i <= n; i++) { s += i; p *= i; }
        Console.WriteLine($"{s} {p}");
    }

    static void Pozitie()
    {
        int n = int.Parse(Console.ReadLine());
        int a = int.Parse(Console.ReadLine()), poz = -1, x;
        for (int i = 0; i < n; i++)
        {
            x = int.Parse(Console.ReadLine());
            if (x == a && poz == -1) poz = i;
        }
        Console.WriteLine(poz);
    }

    static void EgalePoz()
    {
        int n = int.Parse(Console.ReadLine()), c = 0;
        for (int i = 0; i < n; i++)
            if (int.Parse(Console.ReadLine()) == i) c++;
        Console.WriteLine(c);
    }

    static void Crescatoare()
    {
        int n = int.Parse(Console.ReadLine());
        int prev = int.Parse(Console.ReadLine());
        bool ok = true;
        for (int i = 1; i < n; i++)
        {
            int x = int.Parse(Console.ReadLine());
            if (x < prev) ok = false;
            prev = x;
        }
        Console.WriteLine(ok ? "DA" : "NU");
    }

    static void MinMax()
    {
        int n = int.Parse(Console.ReadLine());
        int x = int.Parse(Console.ReadLine()), min = x, max = x;
        for (int i = 1; i < n; i++)
        {
            x = int.Parse(Console.ReadLine());
            if (x < min) min = x;
            if (x > max) max = x;
        }
        Console.WriteLine($"{min} {max}");
    }

    static void Fib()
    {
        int n = int.Parse(Console.ReadLine());
        long a = 0, b = 1, c;
        if (n == 1) { Console.WriteLine(a); return; }
        if (n == 2) { Console.WriteLine(b); return; }
        for (int i = 3; i <= n; i++) { c = a + b; a = b; b = c; }
        Console.WriteLine(b);
    }

    static void Monotona()
    {
        int n = int.Parse(Console.ReadLine());
        int prev = int.Parse(Console.ReadLine());
        bool up = true, down = true;
        for (int i = 1; i < n; i++)
        {
            int x = int.Parse(Console.ReadLine());
            if (x < prev) up = false;
            if (x > prev) down = false;
            prev = x;
        }
        Console.WriteLine(up || down ? "DA" : "NU");
    }

    static void MaxEgale()
    {
        int n = int.Parse(Console.ReadLine());
        int prev = int.Parse(Console.ReadLine()), cur = 1, max = 1;
        for (int i = 1; i < n; i++)
        {
            int x = int.Parse(Console.ReadLine());
            if (x == prev) { cur++; if (cur > max) max = cur; }
            else cur = 1;
            prev = x;
        }
        Console.WriteLine(max);
    }

    static void SumaInv()
    {
        int n = int.Parse(Console.ReadLine());
        double s = 0, x;
        for (int i = 0; i < n; i++)
        {
            x = double.Parse(Console.ReadLine());
            if (x != 0) s += 1 / x;
        }
        Console.WriteLine(s);
    }

    static void Grupuri()
    {
        int n = int.Parse(Console.ReadLine()), g = 0, x;
        bool ing = false;
        for (int i = 0; i < n; i++)
        {
            x = int.Parse(Console.ReadLine());
            if (x != 0 && !ing) { g++; ing = true; }
            if (x == 0) ing = false;
        }
        Console.WriteLine(g);
    }

    static void CrescRot()
    {
        int n = int.Parse(Console.ReadLine());
        int first = int.Parse(Console.ReadLine()), prev = first, sc = 0;
        for (int i = 1; i < n; i++)
        {
            int x = int.Parse(Console.ReadLine());
            if (x < prev) sc++;
            prev = x;
        }
        if (first < prev) sc++;
        Console.WriteLine(sc <= 1 ? "DA" : "NU");
    }

    static void MonoRot()
    {
        int n = int.Parse(Console.ReadLine());
        int first = int.Parse(Console.ReadLine()), prev = first, up = 0, down = 0;
        for (int i = 1; i < n; i++)
        {
            int x = int.Parse(Console.ReadLine());
            if (x > prev) up++;
            if (x < prev) down++;
            prev = x;
        }
        if (first > prev) up++;
        if (first < prev) down++;
        Console.WriteLine(up <= 1 || down <= 1 ? "DA" : "NU");
    }

    static void Bitonica()
    {
        int n = int.Parse(Console.ReadLine());
        int prev = int.Parse(Console.ReadLine());
        bool desc = false, ok = true;
        for (int i = 1; i < n; i++)
        {
            int x = int.Parse(Console.ReadLine());
            if (!desc && x < prev) desc = true;
            else if (desc && x > prev) ok = false;
            prev = x;
        }
        Console.WriteLine(ok && desc ? "DA" : "NU");
    }

    static void Paranteze()
    {
        int n = int.Parse(Console.ReadLine());
        int lvl = 0, max = 0; bool ok = true;
        for (int i = 0; i < n; i++)
        {
            int x = int.Parse(Console.ReadLine());
            if (x == 0) { lvl++; if (lvl > max) max = lvl; }
            else { lvl--; if (lvl < 0) ok = false; }
        }
        if (lvl != 0) ok = false;
        Console.WriteLine(ok ? $"Corecta {max}" : "Incorecta");
    }
}
