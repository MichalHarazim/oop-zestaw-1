using System;
using System.Globalization;

class Program
{
    static double Liczba(string pytanie)
    {
        Console.Write(pytanie);
        return double.Parse(Console.ReadLine().Replace(',', '.'), CultureInfo.InvariantCulture);
    }

    static void Kalkulator()
    {
        double a = Liczba("Pierwsza liczba: ");
        double b = Liczba("Druga liczba: ");
        Console.Write("Działanie (+, -, *, /): ");
        double wynik;
        switch (Console.ReadLine().Trim())
        {
            case "+": wynik = a + b; break;
            case "-": wynik = a - b; break;
            case "*": wynik = a * b; break;
            case "/":
                if (b == 0) { Console.WriteLine("Nie można dzielić przez zero."); return; }
                wynik = a / b;
                break;
            default: Console.WriteLine("Nieznane działanie."); return;
        }
        Console.WriteLine("Wynik: {0}", wynik);
    }

    static void Temperatura()
    {
        Console.Write("Skala wejściowa (C/F): ");
        string skala = Console.ReadLine().Trim().ToUpperInvariant();
        double t = Liczba("Temperatura: ");
        if (skala == "C")
            Console.WriteLine("{0} °C = {1} °F", t, t * 1.8 + 32);
        else if (skala == "F")
            Console.WriteLine("{0} °F = {1} °C", t, (t - 32) / 1.8);
        else
            Console.WriteLine("Wybierz C lub F.");
    }

    static void Oceny()
    {
        Console.Write("Ile ocen? ");
        int ile = int.Parse(Console.ReadLine());
        if (ile < 1) { Console.WriteLine("Podaj co najmniej jedną ocenę."); return; }
        double suma = 0;
        for (int i = 1; i <= ile; i++)
        {
            Console.Write("Ocena {0}: ", i);
            int ocena = int.Parse(Console.ReadLine());
            if (ocena < 1 || ocena > 6) { Console.WriteLine("Ocena musi być od 1 do 6."); return; }
            suma += ocena;
        }
        double srednia = suma / ile;
        Console.WriteLine("Średnia: {0:F2}", srednia);
        Console.WriteLine(srednia >= 3 ? "Uczeń zdał." : "Uczeń nie zdał.");
    }

    static void Main()
    {
        Console.WriteLine("1. Kalkulator\n2. Temperatura\n3. Średnia ocen");
        try
        {
            switch (Console.ReadLine())
            {
                case "1": Kalkulator(); break;
                case "2": Temperatura(); break;
                case "3": Oceny(); break;
                default: Console.WriteLine("Wybierz numer od 1 do 3."); break;
            }
        }
        catch (FormatException) { Console.WriteLine("Podaj poprawną liczbę."); }
        catch (OverflowException) { Console.WriteLine("Liczba poza zakresem."); }
    }
}
