using System.Text.RegularExpressions;

Random rand = new Random();

Example1();
Example2();
Example3();
Example4();
Example5();
Example6();
Example7();

void Example1()
{
    Console.WriteLine("Task-1");

    int[] A = new int[5];
    double[,] B = new double[3, 4];

    for (int i = 0; i < A.Length; i++)
        A[i] = int.Parse(Console.ReadLine());

    for (int i = 0; i < B.GetLength(0); i++)
        for (int j = 0; j < B.GetLength(1); j++)
            B[i, j] = rand.NextDouble() * 100;

    Console.WriteLine(string.Join(" ", A));

    for (int i = 0; i < B.GetLength(0); i++)
    {
        for (int j = 0; j < B.GetLength(1); j++)
            Console.Write($"{B[i, j]:F2}\t");
        Console.WriteLine();
    }

    double max = A[0];
    double min = A[0];
    double sum = 0;
    double product = 1;

    foreach (var x in A)
    {
        if (x > max) max = x;
        if (x < min) min = x;
        sum += x;
        product *= x;
    }

    for (int i = 0; i < B.GetLength(0); i++)
        for (int j = 0; j < B.GetLength(1); j++)
        {
            double v = B[i, j];
            if (v > max) max = v;
            if (v < min) min = v;
            sum += v;
            product *= v;
        }

    int sumEvenA = 0;
    foreach (var x in A)
        if (x % 2 == 0)
            sumEvenA += x;

    double sumOddColsB = 0;
    for (int j = 1; j < B.GetLength(1); j += 2)
        for (int i = 0; i < B.GetLength(0); i++)
            sumOddColsB += B[i, j];

    Console.WriteLine($"Max: {max}");
    Console.WriteLine($"Min: {min}");
    Console.WriteLine($"Sum: {sum}");
    Console.WriteLine($"Product: {product}");
    Console.WriteLine($"Even A sum: {sumEvenA}");
    Console.WriteLine($"Odd columns B sum: {sumOddColsB}");
}

void Example2()
{
    Console.WriteLine("Task-2");

    int[,] arr = new int[5, 5];

    for (int i = 0; i < 5; i++)
        for (int j = 0; j < 5; j++)
            arr[i, j] = rand.Next(-100, 101);

    List<int> list = new List<int>();

    foreach (var x in arr)
        list.Add(x);

    int min = list.Min();
    int max = list.Max();

    int minIndex = list.IndexOf(min);
    int maxIndex = list.IndexOf(max);

    int start = Math.Min(minIndex, maxIndex);
    int end = Math.Max(minIndex, maxIndex);

    int sum = 0;
    for (int i = start + 1; i < end; i++)
        sum += list[i];

    Console.WriteLine($"Sum between min and max: {sum}");
}

void Example3()
{
    Console.WriteLine("Task-3");

    string Caesar(string text, int shift)
    {
        string result = "";

        foreach (char c in text)
        {
            if (char.IsLetter(c))
            {
                char offset = char.IsUpper(c) ? 'A' : 'a';
                char newChar = (char)((c - offset + shift + 26) % 26 + offset);
                result += newChar;
            }
            else result += c;
        }

        return result;
    }

    string input = Console.ReadLine();

    string encrypted = Caesar(input, 3);
    string decrypted = Caesar(encrypted, -3);

    Console.WriteLine($"Encrypted: {encrypted}");
    Console.WriteLine($"Decrypted: {decrypted}");
}

void Example4()
{
    Console.WriteLine("Task-4");

    int[,] M1 = { { 1, 2 }, { 3, 4 } };
    int[,] M2 = { { 5, 6 }, { 7, 8 } };

    int k = 2;

    int[,] mult = new int[2, 2];
    int[,] sum = new int[2, 2];
    int[,] prod = new int[2, 2];

    for (int i = 0; i < 2; i++)
        for (int j = 0; j < 2; j++)
        {
            mult[i, j] = M1[i, j] * k;
            sum[i, j] = M1[i, j] + M2[i, j];

            for (int t = 0; t < 2; t++)
                prod[i, j] += M1[i, t] * M2[t, j];
        }

    Console.WriteLine("Multiply:");
    Print(mult);

    Console.WriteLine("Sum:");
    Print(sum);

    Console.WriteLine("Product:");
    Print(prod);
}

void Print(int[,] m)
{
    for (int i = 0; i < m.GetLength(0); i++)
    {
        for (int j = 0; j < m.GetLength(1); j++)
            Console.Write(m[i, j] + " ");
        Console.WriteLine();
    }
}

void Example5()
{
    Console.WriteLine("Task-5");

    string expr = Console.ReadLine().Replace(" ", "");

    int result = 0;
    int number = 0;
    char sign = '+';

    foreach (char c in expr + "+")
    {
        if (char.IsDigit(c))
            number = number * 10 + (c - '0');
        else if (c == '+' || c == '-')
        {
            result += sign == '+' ? number : -number;
            sign = c;
            number = 0;
        }
    }

    Console.WriteLine($"Result: {result}");
}

void Example6()
{
    Console.WriteLine("Task-6");

    string text = Console.ReadLine();

    char[] chars = text.ToCharArray();
    bool upper = true;

    for (int i = 0; i < chars.Length; i++)
    {
        if (upper && char.IsLetter(chars[i]))
        {
            chars[i] = char.ToUpper(chars[i]);
            upper = false;
        }
        if (chars[i] == '.')
            upper = true;
    }

    Console.WriteLine(new string(chars));
}

void Example7()
{
    Console.WriteLine("Task-7");

    string text = Console.ReadLine();
    string bad = Console.ReadLine();

    int count = 0;

    string result = Regex.Replace(
        text,
        $@"\b{bad}\b",
        m =>
        {
            count++;
            return new string('*', m.Value.Length);
        },
        RegexOptions.IgnoreCase
    );

    Console.WriteLine(result);
    Console.WriteLine($"Replacements: {count}");
}