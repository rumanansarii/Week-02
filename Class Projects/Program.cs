using System;
class EchoTrim
{
    static void Main()
    {
        Console.Write("Enter text: ");
        string? s = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(s)) { Console.WriteLine("No text entered."); return; }
        s = s.Trim();
        Console.WriteLine($"Trimmed: {s}");
        Console.WriteLine($"UPPER: {s.ToUpper()}");
        Console.WriteLine($"lower: {s.ToLower()}");
        Console.WriteLine($"Raw len: {s.Length}, Trim len: {s.Trim().Length}");
    }
}
using System;
class SafeAverage
{
    static void Main()
    {
        double[] v = new double[3];
        for (int i = 0; i < 3; i++)
        {
            while (true)
            {
                Console.Write($"Enter #{i + 1}: ");
                if (double.TryParse(Console.ReadLine(), out v[i])) break;
                Console.WriteLine("Invalid, try again.");
            }
        }
        Console.WriteLine($"Average = {v.Average():F2}");
    }
}
using System;
class MiniCalc
{
    static void Main()
    {
        Console.Write("1)+ 2)- 3)* 4)/ Q)uit: ");
        string? c = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(c) || c.Equals("Q", StringComparison.OrdinalIgnoreCase)) return;
        Console.Write("A: "); if (!double.TryParse(Console.ReadLine(), out double a)) return;
        Console.Write("B: "); if (!double.TryParse(Console.ReadLine(), out double b)) return;
        if (c == "4" && b == 0) { Console.WriteLine("Divide by zero."); return; }
        double r = c switch { "1" => a + b, "2" => a - b, "3" => a * b, "4" => a / b, _ => double.NaN };
        Console.WriteLine($"Result = {r:F2}");
    }
}
using System;
class CalcLoop
{
    static void Main()
    {
        while (true)
        {
            Console.Write("\n1)+ 2)- 3)* 4)/ Q)uit: ");
            string? c = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(c) || c.Equals("Q", StringComparison.OrdinalIgnoreCase)) break;
            Console.Write("A: "); if (!double.TryParse(Console.ReadLine(), out double a)) continue;
            Console.Write("B: "); if (!double.TryParse(Console.ReadLine(), out double b)) continue;
            if (c == "4" && b == 0) { Console.WriteLine("Divide by zero."); continue; }
            double r = c switch { "1" => a + b, "2" => a - b, "3" => a * b, "4" => a / b, _ => double.NaN };
            Console.WriteLine($"Result = {r:F2}");
        }
    }
}
using System;
class Grades
{
    static void Main()
    {
        int n; while (true) { Console.Write("How many marks: "); if (int.TryParse(Console.ReadLine(), out n) && n > 0) break; }
        int[] m = new int[n]; int min = 100, max = 0, sum = 0;
        for (int i = 0; i < n; i++)
        {
            while (true)
            {
                Console.Write($"Mark #{i + 1}: ");
                if (int.TryParse(Console.ReadLine(), out m[i]) && m[i] >= 0 && m[i] <= 100) { sum += m[i]; if (m[i] < min) min = m[i]; if (m[i] > max) max = m[i]; break; }
                Console.WriteLine("Invalid.");
            }
        }
        double avg = sum / (double)n;
        Console.WriteLine($"\nMin:{min} Max:{max} Avg:{avg:F2}");
        Console.WriteLine("Chart (* = 1 above min):");
        for (int i = 0; i < n; i++) { Console.Write($"M{i + 1} ({m[i]}): "); for (int k = 0; k < m[i] - min; k++) Console.Write("*"); Console.WriteLine(); }
    }
}
using System;
class StringReporter
{
    static void Main()
    {
        Console.Write("Full name: "); string? name = Console.ReadLine();
        Console.Write("City: "); string? city = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(city)) { Console.WriteLine("Name & city required."); return; }
        name = name.Trim(); city = city.Trim();
        var p = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        char f = char.ToUpper(p[0][0]), l = p.Length > 1 ? char.ToUpper(p[^1][0]) : '_';
        string id = $"{city.ToUpper()}_{f}{(l == '_' ? "" : l)}_{name.Length}";
        Console.WriteLine($"Hello, {name} ({f}.{(l == '_' ? "" : l + ".")}) from {city}");
        Console.WriteLine($"Name length: {name.Length}\nID: {id}");
    }
}

